using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace SQLIndexManager {

  public sealed partial class DatabasesView : XtraUserControl {

    // How many databases the files are read of at once
    private const int BatchSize = 24;

    private readonly RecentHost _host;
    private readonly List<GridLayout> _layouts = new List<GridLayout>();
    private readonly IconEdits _iconEdits;

    private Job _job;
    private ProgressStatus _ps = new ProgressStatus();
    private string _caption = string.Empty;

    // It has begun or ended reading. On the UI thread
    public event Action<DatabasesView> StateChanged;

    public DatabasesView(RecentHost host) {
      InitializeComponent();

      _host = host.Clone();
      _host.Databases = new List<string>(); // Those chosen for the indexes are not of this tab
      _host.ConnectTimeout = _host.CommandTimeout = null; // Nor are the timeouts: they are those of the settings, also when changed later
      _ps.Duration.Reset();

      _iconEdits = new IconEdits(grid);
      foreach (DetailGridView part in new[] { view, viewFiles, viewObjects, viewColumns, viewObjectIndexes, viewPartitions, viewIndexes, viewBiggest }) {
        GridMethod.Apply(part);
        GridMethod.ApplyDisplayFormats(part);
        part.CustomColumnDisplayText += HideZeroSize;
        part.CustomColumnDisplayText += HideZeroUsage;
        part.CustomColumnDisplayText += ShowSampled;
        part.CustomDrawCell += ColorCell;
        part.IsWaiting = IsWaiting;
        part.CustomRowCellEdit += ShowFlag;
        part.KeyDown += OnRowKeyDown;
      }
      GridFilter.Apply(viewObjects, typeof(DatabaseObject));
      GridFilter.Apply(viewIndexes, typeof(DatabaseIndex));
      new ChosenColumn(viewObjects, 31, StateOf, Choose);
      new ChosenColumn(viewIndexes, 31, StateOf, Choose);
      new ChosenColumn(viewObjectIndexes, 35, StateOf, Choose);
      new ChosenColumn(viewPartitions, 35, StateOf, Choose);
      Chosen.Changed += OnChosenChanged;
      BarColors.ApplyStorage(viewObjects);
      BarColors.ApplyStorage(viewIndexes);
      BarColors.ApplyStorage(viewObjectIndexes, true);
      _fade.Tick += OnFadeTick;
      _spin.Tick += OnSpinTick;
      _layouts.Add(new GridLayout(view, "grid.databases", Settings.Store));
      foreach ((DetailGridView part, string key) in new[] { (viewObjects, "objects"), (viewIndexes, "indexes"), (viewFiles, "files"), (viewObjectIndexes, "table.indexes"), (viewPartitions, "partitions"), (viewColumns, "columns") }) {
        part.PopupMenuShowing += OnRowMenu;
        part.OptionsMenu.ShowAutoFilterRowItem = false;
        _layouts.Add(new GridLayout(part, $"grid.databases.{key}", Settings.Store));
      }
    }

    private void Release() {
      Stop();
      _layouts.ForEach(_ => _.Flush());
      StateChanged = null;
      _fade.Dispose();
      _spin.Dispose();
      grid.DataSource = null;

      // As in ServerView: the controller must not lead back to this tab
      tips.HideHint();
      tips.GetActiveObjectInfo -= OnGetTip;
      grid.ToolTipController = null;
    }

    #region What the window shows

    public RecentHost Host => _host;

    // What the window's search box looks through
    public GridControl Grid => grid;

    public ProgressStatus Progress => _ps;

    // What is to be maintained, of all the databases
    internal ChosenIndexes Chosen { get; } = new ChosenIndexes();

    public string Caption => BlockedCaption ?? Jobs.LastOrDefault()?.Caption ?? _caption;

    // What is read waits for another session: that of who rebuilds an index offline and the like. Those of this tab wait one behind
    // another too, but not because of each other. Null: nothing waits
    private string BlockedCaption {
      get {
        List<(string Caption, short? Id, short? BlockedBy)> sessions = Jobs.Select(_ => (_.Caption, _.SessionId, _.Session?.BlockedBy)).ToList();
        (string caption, _, short? blockedBy) = sessions.Find(_ => _.BlockedBy != null && sessions.All(own => own.Id != _.BlockedBy));
        return blockedBy == null ? null : $"{caption} (blocked by session {blockedBy})";
      }
    }

    public bool IsReading => Jobs.Any();

    public bool CanStop => Jobs.Any(_ => !_.IsStopping);

    // That of the list, then those of the objects
    private IEnumerable<Job> Jobs => (_job == null ? new Job[0] : new[] { _job }).Concat(_detailJobs.Values);

    #endregion

    #region Read

    // Stops the reading; what was read stays in the grid
    public void Stop() {
      foreach (Job job in Jobs.Where(_ => !_.IsStopping).ToList())
        _ = job.Stop();
    }

    // database: the one its own connection is to
    private Job NewJob(string database = null) {
      RecentHost host = _host.Clone();
      if (database != null)
        host.Databases = new List<string> { database };
      return new Job(host, Settings.Options.Clone());
    }

    // All of it anew, then what the open rows show; the grid keeps the old figures until the new ones are here
    public async void Reload() {
      if (IsReading) return;

      Job job = _job = NewJob();
      ProgressStatus ps = _ps = new ProgressStatus();
      _spin.Start();
      StateChanged?.Invoke(this);

      // Everything the grid shows is changed on this thread, in the order it was read
      IProgress<Action> show = new Progress<Action>(change => {
        if (!IsDisposed && _ps == ps)
          change();
      });

      Exception error = null;
      try {
        await job.Run(_ => {
          Read(show);
          return true;
        });
      }
      catch (Exception ex) {
        error = ex;
      }

      _job = null;
      if (IsDisposed) return;

      bool isStopped = job.IsStopping; // Its error is only the way its command ended
      _caption = isStopped ? "Stopped" : error == null ? $"Databases: {ps.Databases}" : $"Failed. {error.Message}";
      Output.Log(_caption, null, _host.Server);
      if (error == null && !isStopped)
        ReadOpenRows();
      EndTime();
      StateChanged?.Invoke(this);
      if (error != null && !isStopped)
        Dialogs.ShowErrorFrom(error, "Read databases", _host.ServerInfo);
    }

    // The time on the status bar: of a refresh with all that is open, or of what was opened since
    private void BeginTime() {
      if (!_ps.Duration.IsRunning)
        _ps.Duration.Restart();
    }

    private void EndTime() {
      if (!IsReading)
        _ps.Duration.Stop();
    }

    // On a worker, as the job of this tab
    private void Read(IProgress<Action> show) {
      Output.Add("Read databases...");
      Stopwatch watch = Stopwatch.StartNew();

      using (SqlConnection connection = Open()) {
        List<DatabaseRow> rows = DatabaseReader.GetDatabases(connection, _host.ServerInfo);
        List<DatabaseRow> readable = rows.Where(_ => _.IsReadable).OrderByDescending(_ => _.TotalSize).ToList(); // The biggest first, as they are shown
        Output.Add($"Found {rows.Count} databases", null, watch.ElapsedMilliseconds);
        show.Report(() => ShowDatabases(rows));

        // Azure tells neither the files of other databases nor their backups
        if (_host.ServerInfo.IsAzure) return;

        Task backups = Task.Run(() => ReadBackups(show));
        try {
          ReadFiles(connection, readable, show);
        }
        finally {
          backups.Wait();
        }
      }
    }

    private SqlConnection Open(string database = null) {
      SqlConnection connection = Connection.Create(_host, database);
      try {
        EnsureOpen(connection);
        return connection;
      }
      catch {
        connection.Dispose();
        throw;
      }
    }

    // An error can break the connection. Open would wait for a silent server to its timeout, stopped or not
    private static void EnsureOpen(SqlConnection connection) {
      if (connection.State != ConnectionState.Open)
        connection.OpenAsync(Job.StopToken).GetAwaiter().GetResult();
    }

    // Without them the rest is still of use: an error is counted and told in the log
    private void ReadBackups(IProgress<Action> show) {
      Stopwatch watch = Stopwatch.StartNew();
      try {
        List<DatabaseBackup> backups;
        using (SqlConnection connection = Open())
          backups = DatabaseReader.GetBackups(connection, _host.ServerInfo);

        Output.Add($"Backups: {backups.Count}", null, watch.ElapsedMilliseconds);
        show.Report(() => ShowBackups(backups));
      }
      catch (Exception ex) {
        Fail("Read backups", ex, show);
      }
    }

    // By several databases at once. A batch that fails is read once more, one by one: a database that has just gone offline must
    // not take the others with it. Only a server that is gone ends it all
    private void ReadFiles(SqlConnection connection, List<DatabaseRow> rows, IProgress<Action> show) {
      for (int i = 0; i < rows.Count && !Job.IsStopRequested; i += BatchSize) {
        List<DatabaseRow> batch = rows.GetRange(i, Math.Min(BatchSize, rows.Count - i));
        Stopwatch watch = Stopwatch.StartNew();

        if (batch.Count == 1 || !TryReadFiles(connection, batch, show, "Read files, once more one by one", false)) {
          foreach (DatabaseRow row in batch.TakeWhile(_ => !Job.IsStopRequested))
            TryReadFiles(connection, new List<DatabaseRow> { row }, show, $"Read files: {row.DatabaseName}", true);
        }
        Output.Add($"Read files: {i + batch.Count} / {rows.Count}", null, watch.ElapsedMilliseconds);
      }
    }

    private bool TryReadFiles(SqlConnection connection, List<DatabaseRow> rows, IProgress<Action> show, string step, bool isLast) {
      EnsureOpen(connection);
      try {
        (List<DatabaseSize> sizes, ILookup<int, DatabaseFile> files) = DatabaseReader.GetFiles(connection, rows.Select(_ => _.DatabaseId));
        show.Report(() => ShowFiles(sizes, files));
        return true;
      }
      catch (Exception ex) {
        if (isLast)
          Fail(step, ex, show);
        else if (!Job.IsStopRequested)
          Output.Add($"Failed: {step}", ex.Message);
        return false;
      }
    }

    private void Fail(string step, Exception error, IProgress<Action> show) {
      if (Job.IsStopRequested) return;

      Output.Add($"Failed: {step}", error.Message);
      show.Report(() => _ps.Errors++);
    }

    #endregion

    #region The first reading

    // Paints the spinner while one is seen
    private readonly Timer _spin = new Timer { Interval = 40 };
    private bool _isSpinning;

    // Asked by a grid without rows when it is painted. There is nothing to show yet: not of a refresh, that leaves the old rows
    private bool IsWaiting(DetailGridView part) {
      bool isWaiting = part == view ? _job != null
                     : part.SourceRow is DatabaseRow row ? !row.HasObjects && _detailJobs.ContainsKey(row) && part.LevelName != nameof(DatabaseRow.Files)
                     : part.DataSource != null && _detailJobs.ContainsKey(part.DataSource);
      _isSpinning |= isWaiting;
      return isWaiting;
    }

    private void OnSpinTick(object sender, EventArgs e) {
      if (_isSpinning)
        grid.Invalidate();
      else if (!IsReading)
        _spin.Stop();
      _isSpinning = false;
    }

    #endregion

    #region What a row opens to

    // Of all that is read for the open rows, each by a connection of its own
    private const int MaxConnections = 4;
    private readonly SemaphoreSlim _connections = new SemaphoreSlim(MaxConnections);

    // By what they read for
    private readonly Dictionary<object, Job> _detailJobs = new Dictionary<object, Job>();

    // Reads once at a time for the same key. What was stopped or has failed is read again when it is opened again
    private async void ReadDetails<T>(object key, string what, string database, Func<SqlConnection, T> read, Func<T, string> show) where T : class {
      if (_detailJobs.ContainsKey(key)) return;

      BeginTime();
      _spin.Start();
      Job job = _detailJobs[key] = NewJob(database);
      job.Caption = $"Read {what}";
      ProgressStatus ps = _ps;
      StateChanged?.Invoke(this);

      T result = null;
      Exception error = null;
      try {
        result = await job.Run(connections => {
          _connections.Wait(Job.StopToken);
          try {
            Stopwatch watch = Stopwatch.StartNew();
            SessionMonitor.Begin(_host); // Who blocks it is told while it is read, and in the log after it
            using (SqlConnection connection = connections.Get(database) ?? Open(database)) { // Not given, Open tells the reason
              T done = read(connection);
              Output.Add($"Read {what}", null, watch.ElapsedMilliseconds);
              return done;
            }
          }
          finally {
            _connections.Release();
          }
        });
      }
      catch (Exception ex) {
        error = ex;
      }

      _detailJobs.Remove(key);
      if (IsDisposed) return;

      if (result != null) {
        _caption = show(result);
        StartFade();
      }
      else if (job.IsStopping) {
        _caption = "Stopped";
      }
      else {
        _caption = $"Failed: Read {what}. {error.Message}";
        ps.Errors++;
        Output.Log(_caption, null, _host.Server);
      }
      EndTime(); // Unless more is read of it
      StateChanged?.Invoke(this);
    }

    private void OnDatabaseExpanded(object sender, CustomMasterRowEventArgs e) {
      if (!(view.GetRow(e.RowHandle) is DatabaseRow row)) return;

      if (!row.HasObjects)
        ReadObjects(row);
      else if (row.TakeChosen(view.GetRelationName(e.RowHandle, e.RelationIndex)) is DatabaseStorage chosen && view.GetDetailView(e.RowHandle, e.RelationIndex) is DetailGridView open && ((IList)open.DataSource).Contains(chosen)) {
        if (!open.IsDataRow(open.HandleOf(chosen))) // Hidden by the filter
          open.ActiveFilter.Clear();
        open.FocusedRowHandle = open.HandleOf(chosen);
        open.MakeRowVisible(open.FocusedRowHandle);
      }
    }

    // One that cannot be read has no button and does not open: offline, of a single user, or the login has no access to it
    private void OnGetDatabaseTabs(object sender, MasterRowGetRelationCountEventArgs e) {
      if (view.GetRow(e.RowHandle) is DatabaseRow row && !row.IsReadable)
        e.RelationCount = 0;
    }

    // The whole sizes of the columnstore indexes may take long. Read for the first time, the rest is shown before them; else the old figures are here meanwhile
    private void ReadObjects(DatabaseRow row) {
      bool isFirst = !row.HasObjects;
      ReadDetails(row, $"objects: {row.DatabaseName}", row.DatabaseName, connection => {
        DatabaseObjects read = DatabaseReader.GetObjects(connection, _host.ServerInfo, row.Compatibility);
        if (read.HasColumnstore && !isFirst)
          read.SetSizes(ReadColumnstore(connection));
        return read;
      }, read => {
        ChangeObjects(row, () => row.SetObjects(read.Objects, read.Indexes));
        Chosen.Retain(row.DatabaseName, row.Indexes);

        string limit = read.Total > read.Objects.Count ? $"the {read.Objects.Count:n0} biggest of " : null;
        string caption = $"{row.DatabaseName}: {limit}{read.Total:n0} objects, {read.Indexes.Count:n0} indexes";
        if (read.HasColumnstore && isFirst)
          ReadColumnstore(row, read, caption);
        return caption;
      });
    }

    private void ReadColumnstore(DatabaseRow row, DatabaseObjects read, string caption) {
      ReadDetails(row, $"sizes of columnstore: {row.DatabaseName}", row.DatabaseName, ReadColumnstore, sizes => {
        if (row.HasObjects && row.Objects.Any(_ => ReferenceEquals(_, read.Objects[0]))) { // Else they were read again
          read.SetSizes(sizes);
          ChangeObjects(row, row.SortObjects);
        }
        return caption;
      });
    }

    // Without the right to see them the sizes are as they were
    private List<ColumnstoreSize> ReadColumnstore(SqlConnection connection) {
      try {
        return DatabaseReader.GetColumnstoreSizes(connection);
      }
      catch (SqlException ex) when (!Job.IsStopRequested) {
        Output.Log("Sizes of columnstore are not exact", ex.Message, _host.Server);
        return new List<ColumnstoreSize>();
      }
    }

    private void ChangeObjects(DatabaseRow row, Action change) {
      if (view.GetVisibleDetailView(view.HandleOf(row)) is DetailGridView open)
        open.Renew(change);
      else
        change();
    }

    // After the list: the databases that are open, those closed when they are opened again
    private void ReadOpenRows() {
      foreach (DatabaseRow row in _rows.ToList()) {
        int handle = view.HandleOf(row);
        if (!view.IsDataRow(handle) || !view.GetMasterRowExpanded(handle))
          row.ForgetObjects();
        else
          ReadObjects(row);
      }
    }

    // The indexes of a table are here already, the rest is read when it is looked at
    private void OnObjectExpanded(object sender, CustomMasterRowEventArgs e) {
      GridView objects = (GridView)sender;
      if (!(objects.GetRow(e.RowHandle) is DatabaseObject row) || !(objects.SourceRow is DatabaseRow database)) return;

      DatabaseObject before = row.Previous as DatabaseObject;
      switch (objects.GetRelationName(e.RowHandle, e.RelationIndex)) {
        case nameof(DatabaseObject.Columns):
          ReadList(database, row, row.Columns, "columns", _ => DatabaseReader.GetColumns(_, row.ObjectId),
                   _ => ComparedRow.Compare(_, SeenOf(before?.Columns), column => column.ColumnId));
          break;

        case nameof(DatabaseObject.Partitions):
          ReadList(database, row, row.Partitions, "partitions", _ => DatabaseReader.GetPartitions(_, _host.ServerInfo, row.ObjectId),
                   _ => ComparedRow.Compare(_, SeenOf(before?.Partitions), partition => (partition.IndexName, partition.PartitionNumber)));
          break;
      }
    }

    // On the tab Indexes: to its own partitions
    private void OnIndexExpanded(object sender, CustomMasterRowEventArgs e) {
      GridView indexes = (GridView)sender;
      if (!(indexes.GetRow(e.RowHandle) is DatabaseIndex row) || !(indexes.SourceRow is DatabaseRow database)) return;

      ReadList(database, row, row.Partitions, "partitions", _ => DatabaseReader.GetPartitions(_, _host.ServerInfo, row.ObjectId).FindAll(partition => partition.IndexName == row.IndexName),
               _ => ComparedRow.Compare(_, SeenOf((row.Previous as DatabaseIndex)?.Partitions), partition => partition.PartitionNumber), row.IndexName);
    }

    // Only a partitioned one has the button and opens. Asked of no row too, whether there are details at all
    private void OnGetIndexTabs(object sender, MasterRowGetRelationCountEventArgs e) {
      if (((GridView)sender).GetRow(e.RowHandle) is DatabaseIndex row)
        e.RelationCount = row.IsPartitioned ? 1 : 0;
    }

    // There is always one at least: empty, they were not looked at before the refresh
    private static BindingList<T> SeenOf<T>(BindingList<T> before) => before?.Count > 0 ? before : null;

    private void ReadList<T>(DatabaseRow database, DatabaseStorage row, BindingList<T> list, string what, Func<SqlConnection, List<T>> read, Action<List<T>> compare, string index = null) {
      if (list.Count > 0) return;

      string name = $"{database.DatabaseName}.{row.SchemaName}.{row.ObjectName}{(index == null ? null : $".{index}")}";
      ReadDetails(list, $"{what}: {name}", database.DatabaseName, read, items => {
        compare(items);
        foreach (T item in items)
          list.Add(item);
        return $"{name}: {items.Count:n0} {what}";
      });
    }

    // The tabs of an open row are on its left, by their icons; the name is in the tip
    private static readonly Dictionary<string, SvgImage> TabIcons = new Dictionary<string, SvgImage> {
      [nameof(DatabaseRow.Objects)]       = Icons.Table,
      [nameof(DatabaseRow.Indexes)]       = Icons.Indexes,
      [nameof(DatabaseRow.Files)]         = Icons.Reads,
      [nameof(DatabaseRow.Biggest)]       = Icons.Flame,
      [nameof(DatabaseObject.Partitions)] = Icons.ThreeRows,
      [nameof(DatabaseObject.Columns)]    = Icons.ThreeColumns
    };

    private void OnTabStyle(object sender, DetailTabStyleEventArgs e) {
      e.Caption = string.Empty;
      e.ImageOptions.SvgImage = TabIcons[((GridView)sender).GetRelationName(e.RowHandle, e.RelationIndex)];
      e.ImageOptions.SvgImageSize = new Size(16, 16);
    }

    private void OnGetTip(object sender, ToolTipControllerGetActiveObjectInfoEventArgs e) {
      if (e.SelectedControl != grid || !(grid.GetViewAt(e.ControlMousePosition) is GridView part) || !(part.ParentView is GridView master)) return;

      GridHitInfo hit = part.CalcHitInfo(e.ControlMousePosition);
      if (hit.HitTest == GridHitTest.MasterTabPageHeader && hit.MasterTabRelationIndex >= 0)
        e.Info = new ToolTipControlInfo((part.SourceRow, hit.MasterTabRelationIndex), master.GetRelationName(part.SourceRowHandle, hit.MasterTabRelationIndex));
      else if (((DetailGridView)part).TileAt(e.ControlMousePosition) is BiggestTile tile)
        e.Info = new ToolTipControlInfo(tile, tile.Description, tile.FullName);
    }

    // Partitions, the second tab, is only of an object that has them: Columns takes its place
    private const int PartitionsTab = 1;

    private void OnGetObjectTabs(object sender, MasterRowGetRelationCountEventArgs e) {
      if (((GridView)sender).GetRow(e.RowHandle) is DatabaseObject row)
        e.RelationCount = row.IsPartitioned ? 3 : 2;
    }

    private void OnGetObjectTabName(object sender, MasterRowGetRelationNameEventArgs e) {
      if (e.RelationIndex == PartitionsTab && ((GridView)sender).GetRow(e.RowHandle) is DatabaseObject row && !row.IsPartitioned)
        e.RelationName = nameof(DatabaseObject.Columns);
    }

    private void OnGetObjectTabRows(object sender, MasterRowGetChildListEventArgs e) {
      if (e.RelationIndex == PartitionsTab && ((GridView)sender).GetRow(e.RowHandle) is DatabaseObject row && !row.IsPartitioned)
        e.ChildList = row.Columns;
    }

    // Chooses the row of the tile: the tab of its kind stands at it when it is opened
    private void OnTileClick(object sender, EventArgs e) {
      if (!(TileOf(sender, e, out DatabaseRow database) is BiggestTile tile)) return;

      database.Choose(tile.Row);
      grid.Invalidate();
    }

    // Goes to that tab. After the click: the map it was made on is hidden then
    private void OnTileDoubleClick(object sender, EventArgs e) {
      if (!(TileOf(sender, e, out DatabaseRow database) is BiggestTile tile)) return;

      database.Choose(tile.Row);
      BeginInvoke(new Action(() => GoTo(database, DatabaseRow.TabOf(tile.Row))));
    }

    // Null: there is none, or it is that of the others, or it was not the left button
    private static BiggestTile TileOf(object sender, EventArgs e, out DatabaseRow database) {
      DetailGridView map = (DetailGridView)sender;
      database = map.SourceRow as DatabaseRow;
      return database != null && e is MouseEventArgs mouse && mouse.Button == MouseButtons.Left && map.TileAt(mouse.Location) is BiggestTile tile && tile.Row != null ? tile : null;
    }

    private void GoTo(DatabaseRow database, string tab) {
      if (IsDisposed) return;

      int handle = view.HandleOf(database);
      if (!view.IsDataRow(handle)) return;

      view.SetMasterRowExpandedEx(handle, Enumerable.Range(0, view.GetRelationCount(handle)).First(_ => view.GetRelationName(handle, _) == tab), true);
      if (view.GetVisibleDetailView(handle) is DetailGridView open)
        grid.FocusedView = open;
    }

    // Of a cell. The filter only where the grid has one
    private void OnRowMenu(object sender, PopupMenuShowingEventArgs e) {
      GridView part = (GridView)sender;
      GridHitInfo hit = e.HitInfo;
      if (e.MenuType != GridMenuType.Row || !hit.InRowCell || !part.IsDataRow(hit.RowHandle) || hit.Column.FieldName == ChosenColumn.FieldName) return;

      e.Menu.Items.Add("Copy Value", Icons.TextBlock, () => Dialogs.Copy(FindForm(), part.GetRowCellDisplayText(hit.RowHandle, hit.Column).Trim()));
      if (part.OptionsCustomization.AllowFilter)
        e.Menu.Items.Add("Filter Value", Icons.Filter, () => GridFilter.ByValue(part, hit.Column, hit.RowHandle));
    }

    // A double click or Enter opens the row or closes it. The button of the row does so by itself
    private void OnRowDoubleClick(object sender, EventArgs e) {
      GridView clicked = (GridView)sender;
      GridHitInfo hit = clicked.CalcHitInfo(((MouseEventArgs)e).Location);
      if (hit.HitTest == GridHitTest.RowCell && clicked.IsDataRow(hit.RowHandle) && hit.Column.FieldName != ChosenColumn.FieldName)
        Toggle(clicked, hit.RowHandle);
    }

    private static void OnRowKeyDown(object sender, KeyEventArgs e) {
      GridView part = (GridView)sender;
      if (e.KeyData != Keys.Enter || !part.IsDataRow(part.FocusedRowHandle)) return;

      Toggle(part, part.FocusedRowHandle);
      e.Handled = true;
    }

    private static void Toggle(GridView part, int rowHandle) => part.SetMasterRowExpanded(rowHandle, !part.GetMasterRowExpanded(rowHandle));

    #endregion

    #region What is chosen

    private static DatabaseRow DatabaseOf(GridView part) => part.SourceRow as DatabaseRow ?? (part.ParentView as GridView)?.SourceRow as DatabaseRow;

    // The index a partition is of: the row it was opened from, or one of the table it was opened from
    private static DatabaseIndex IndexOf(GridView part, DatabasePartition partition) =>
      part.SourceRow as DatabaseIndex ?? (part.SourceRow as DatabaseObject)?.Indexes.Find(_ => _.IndexName == partition.IndexName);

    private CheckState? StateOf(GridView part, object row) {
      if (!(DatabaseOf(part)?.DatabaseName is string database)) return null;

      CheckState Of(bool? isChosen) => isChosen == null ? CheckState.Indeterminate : isChosen.Value ? CheckState.Checked : CheckState.Unchecked;
      switch (row) {
        case DatabaseIndex index: return index.CanBeMaintained ? Of(Chosen.StateOf(database, index)) : (CheckState?)null;
        case DatabaseObject table: return table.Indexes.Exists(_ => _.CanBeMaintained) ? Of(Chosen.StateOf(database, table)) : (CheckState?)null;
        case DatabasePartition partition: return partition.CanBeMaintained && IndexOf(part, partition) is DatabaseIndex of && of.CanBeMaintained ? Of(Chosen.StateOf(database, of, partition.PartitionNumber)) : (CheckState?)null;
        default: return null;
      }
    }

    private void Choose(GridView part, List<object> rows, bool isChosen) {
      string database = DatabaseOf(part).DatabaseName;
      if (rows[0] is DatabasePartition) {
        List<DatabasePartition> all = ((IEnumerable)part.DataSource).Cast<DatabasePartition>().ToList();
        foreach (IGrouping<DatabaseIndex, DatabasePartition> index in rows.Cast<DatabasePartition>().GroupBy(_ => IndexOf(part, _)))
          Chosen.Choose(database, index.Key, index.Select(_ => _.PartitionNumber), isChosen, all.Where(_ => IndexOf(part, _) == index.Key));
      }
      else
        Chosen.Choose(database, rows.SelectMany(_ => _ is DatabaseObject table ? table.Indexes : new List<DatabaseIndex> { (DatabaseIndex)_ }), isChosen);
    }

    // The same index may be seen in several grids
    private void OnChosenChanged() {
      foreach (DetailGridView part in grid.Views.OfType<DetailGridView>().Where(_ => _.SourceRow != null && !_.IsMap))
        part.LayoutChanged();
      StateChanged?.Invoke(this);
    }

    #endregion

    #region Show

    private BindingList<DatabaseRow> _rows = new BindingList<DatabaseRow>();

    // The rows that are here stay, and open: only what they show is new. Those gone take what they were open to with them
    private void ShowDatabases(List<DatabaseRow> read) {
      _ps.Databases = read.Count;

      if (_rows.Count == 0)
        grid.DataSource = _rows = new BindingList<DatabaseRow>(read);
      else {
        Dictionary<int, DatabaseRow> byId = read.ToDictionary(_ => _.DatabaseId);
        foreach (DatabaseRow row in _rows.ToList()) {
          if (byId.TryGetValue(row.DatabaseId, out DatabaseRow same) && row.IsSame(same)) {
            if (!same.IsReadable)
              view.SetMasterRowExpanded(view.HandleOf(row), false); // Nothing to open to any more
            row.Renew(same);
            byId.Remove(row.DatabaseId);
          }
          else {
            _rows.Remove(row);
            Chosen.Forget(row.DatabaseName);
          }
        }
        _isRefreshed = true;
        List<DatabaseRow> kept = _rows.ToList();
        foreach (DatabaseRow row in byId.Values) {
          row.MarkNew();
          _rows.Add(row);
        }
        RefreshRows(kept);
      }
      ShowBars();
    }

    // Row by row: RefreshData would close those that are open
    private void RefreshRows(IEnumerable<DatabaseRow> rows) {
      StartFade();
      view.BeginUpdate();
      try {
        foreach (DatabaseRow row in rows)
          _rows.ResetItem(_rows.IndexOf(row));
      }
      finally {
        view.EndUpdate();
      }
    }

    private void ShowFiles(List<DatabaseSize> sizes, ILookup<int, DatabaseFile> files) {
      Dictionary<int, DatabaseRow> byId = _rows.ToDictionary(_ => _.DatabaseId);
      List<DatabaseRow> changed = new List<DatabaseRow>();
      foreach (DatabaseSize size in sizes) {
        if (!byId.TryGetValue(size.DatabaseId, out DatabaseRow row)) continue;

        row.SetFiles(size, files[size.DatabaseId]);
        changed.Add(row);
      }
      ShowBars();
      RefreshRows(changed);
    }

    // msdb keeps names, not ids, by the case rules of the server: whether two names differ only by case tells them
    private void ShowBackups(List<DatabaseBackup> backups) {
      bool isCaseSensitive = _rows.Select(_ => _.DatabaseName).Distinct(StringComparer.OrdinalIgnoreCase).Count() < _rows.Count;
      ILookup<string, DatabaseBackup> byName = backups.ToLookup(_ => _.DatabaseName, isCaseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);
      foreach (DatabaseRow row in _rows)
        row.SetBackups(byName[row.DatabaseName]);
      RefreshRows(_rows.ToList());
    }

    #region What a refresh has changed

    private static readonly Dictionary<Change, Color> ChangeColors = new Dictionary<Change, Color> {
      [Change.More]  = Color.FromArgb(0xFF, 0xDF, 0xDC),
      [Change.Less]  = Color.FromArgb(0xDD, 0xF3, 0xD6),
      [Change.Other] = Color.FromArgb(0xFF, 0xF6, 0xCC)
    };

    // Paints the grid again while colours fade: ten times a second, the steps are too small to be seen
    private readonly Timer _fade = new Timer { Interval = 100 };
    private DateTime _fadedAt;
    private bool _isRefreshed; // Read the first time, nothing is changed

    private void StartFade() {
      if (!_isRefreshed) return;

      _fadedAt = DateTime.UtcNow + ComparedRow.FadeTime;
      _fade.Start();
    }

    private void OnFadeTick(object sender, EventArgs e) {
      if (DateTime.UtcNow > _fadedAt)
        _fade.Stop(); // Painted once more, without them
      grid.Invalidate();
    }

    // Not in RowCellStyle: the grid keeps what that has told and does not ask again while only painting
    private static void ColorCell(object sender, RowCellCustomDrawEventArgs e) {
      GridView part = (GridView)sender;
      if (!(part.GetRow(e.RowHandle) is ComparedRow row)) return;

      Color back = BackOf(part, e.RowHandle);
      if (ColorOf(row, e.Column.FieldName, e.CellValue, back) is Color color)
        e.Appearance.BackColor = color;
      else if (IsAllIndexes(part)) // Always told, for the row may have been of the current table until now
        e.Appearance.BackColor = back;
    }

    // As in the grid of the indexes: red for those that repeat each other, yellow for those that overlap; a table has the flag of
    // its indexes
    private void ShowFlag(object sender, CustomRowCellEditEventArgs e) {
      object row = ((GridView)sender).GetRow(e.RowHandle);
      WarningType? warning = row is DatabaseIndex index && e.Column.FieldName == nameof(DatabaseIndex.IndexName) ? index.Warning
                           : row is DatabaseObject table && e.Column.FieldName == nameof(DatabaseObject.ObjectName) ? table.Warning : null;
      if (warning != null)
        e.RepositoryItem = _iconEdits.Of(warning == WarningType.DUPLICATE ? Icons.FlagRed : Icons.FlagYellow);
    }

    // The other indexes of the current one's table, as in Execution Plan Viewer
    private static readonly Color SameObject = Color.FromArgb(0xEC, 0xF4, 0xFC);

    // The tab Indexes of a database: of all its tables, not of one
    private static bool IsAllIndexes(GridView part) => part.LevelName == nameof(DatabaseRow.Indexes) && part.SourceRow is DatabaseRow;

    // Of a row in which nothing has changed. Of a database with a single table nothing is told apart
    internal static Color BackOf(GridView part, int rowHandle) {
      if (rowHandle == part.FocusedRowHandle) return GridMethod.GridSelection;

      bool isSame = IsAllIndexes(part) && ((DatabaseRow)part.SourceRow).Objects.Count > 1
                 && part.GetRow(rowHandle) is DatabaseIndex index && part.GetFocusedRow() is DatabaseIndex current && index.ObjectId == current.ObjectId;
      return isSame ? SameObject : Color.White;
    }

    private void OnIndexChanged(object sender, FocusedRowChangedEventArgs e) => grid.Invalidate();

    // From the colour of the change to that of the cell, which is told too, for it was painted over. Null: nothing has changed. A new row
    // is green all over
    internal static Color? ColorOf(ComparedRow row, string field, object value, Color cell) {
      if (!ChangeColors.TryGetValue(row.IsNew ? Change.Less : row.ChangeOf(field, value), out Color color)) return null;

      double part = row.Freshness;
      int Mix(int from, int to) => (int)Math.Round(to + (from - to) * part);
      return Color.FromArgb(Mix(color.R, cell.R), Mix(color.G, cell.G), Mix(color.B, cell.B));
    }

    #endregion

    // Of the sizes a zero is only told where it says something: of the whole and of an index itself. In IndexSize of a table it
    // only means that there are no other indexes
    private static readonly HashSet<string> ZeroSizes = new HashSet<string> { nameof(DatabaseStorage.Size), nameof(DatabaseRow.TotalSize) };
    private static readonly string ZeroSize = 0L.FormatPages();

    private static void HideZeroSize(object sender, CustomColumnDisplayTextEventArgs e) {
      if (e.Value is long size && size == 0 && !ZeroSizes.Contains(e.Column.FieldName) && e.DisplayText.Trim() == ZeroSize)
        e.DisplayText = string.Empty;
    }

    // Never read or never written to: no date tells it, and a zero beside it would say nothing more
    private static void HideZeroUsage(object sender, CustomColumnDisplayTextEventArgs e) {
      if (!(e.Value is long times) || times != 0) return;

      bool isWrite = e.Column.FieldName == nameof(DatabaseStorage.TotalUpdates);
      bool isRead = e.Column.FieldName == nameof(DatabaseStorage.TotalSeeks) || e.Column.FieldName == nameof(DatabaseStorage.TotalScans) || e.Column.FieldName == nameof(DatabaseStorage.TotalLookups);
      if (!isWrite && !isRead) return;

      GridView part = (GridView)sender;
      if (part.GetRow(part.GetRowHandle(e.ListSourceRowIndex)) is DatabaseStorage row && (isWrite ? row.LastWriteAt : row.LastReadAt) == null)
        e.DisplayText = string.Empty;
    }

    // All of the rows is a plain 100; what is a little less is not rounded up to it
    private static void ShowSampled(object sender, CustomColumnDisplayTextEventArgs e) {
      if (e.Column.FieldName == nameof(DatabaseIndex.StatsSampled) && e.Value is double part)
        e.DisplayText = part >= 100 ? "100 %" : $"{Math.Min(part, 99.9):n1} %";
    }

    private void ShowBars() =>
      BarColors.Scale(view, _rows.Max(_ => _.TotalSize) ?? 0, _rows.Max(_ => _.DataSize) ?? 0, _rows.Max(_ => _.LogSize) ?? 0);

    #endregion

  }

}
