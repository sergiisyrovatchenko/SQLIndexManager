using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQLIndexManager {

  public enum ServerViewState {
    Idle,
    Scanning,
    Fixing,
    Paused,
    Done,
    Stopped,
    Failed
  }

  // A tab: one connection, its indexes and the work on them. MainBox and the Overview only show what it tells: State, Status,
  // Progress, Caption. Dispose asks work still running to stop: it ends alone and closes its connections (Job)
  public sealed partial class ServerView : XtraUserControl {

    private readonly GridLayout _layout;

    private readonly IconEdits _iconEdits;

    // The grid counts the least and greatest value of a column, which its bars are drawn by, only when told to, and is then painted
    // whole. So it is told soon after a row has changed, not with each: quick commands end hundreds of times a second
    private readonly Timer _barsTimer = new Timer { Interval = 200 };

    private readonly RecentHost _host;
    private Job _job;
    private ProgressStatus _ps;
    private string _caption = string.Empty;

    // The state, the figures or the buttons changed. On the UI thread
    public event Action<ServerView> StateChanged;

    // The indexes chosen are about to be shown alone: none of them may stay hidden by a search
    public event Action<ServerView> FixBegins;

    public ServerView(RecentHost host) {
      InitializeComponent();

      _host = host.Clone();
      Options = Settings.Options.Clone();
      Options.ConnectionTimeout = host.ConnectTimeout ?? Options.ConnectionTimeout;
      Options.CommandTimeout = host.CommandTimeout ?? Options.CommandTimeout;

      _ps = new ProgressStatus { Databases = host.Databases.Count };
      _ps.Duration.Reset();

      GridMethod.Apply(view);
      _iconEdits = new IconEdits(grid);
      view.DoubleClick += GridMethod.GridDoubleClick;
      view.CustomRowCellEdit += GridRowCellEdit;

      popupIndexOperation.DataSource = Enum.GetValues(typeof(IndexOp)).Cast<IndexOp>().ToList();

      GridMethod.ApplyDisplayFormats(view);
      GridFilter.ApplyRow(view, typeof(Index));
      new RowChecks(view, row => ((Index)row).IsSelected, Check, Tell);
      _barsTimer.Tick += (s, e) => {
        _barsTimer.Stop();
        view.UpdateSummary();
      };
      _layout = new GridLayout(view, "grid.indexes", Settings.Store,
                               new[] { "Progress", "Duration", "SavedSpace" });

      Log($"Server: {host.ServerInfo}");
    }

    private void Release() {
      _job?.Stop();
      _layout?.Flush();
      _barsTimer.Dispose();
      StateChanged = FixBegins = null;
      grid.DataSource = null;

      // The controller can stay subscribed to the window's events after its Dispose: it must not lead back to this tab
      gridToolTipController.HideHint();
      gridToolTipController.GetActiveObjectInfo -= GetActiveObjectInfo;
      grid.ToolTipController = null;
    }

    #region What the window shows

    public RecentHost Host => _host;

    // Its own: a copy of the last ones chosen when it was opened, with the timeouts of the connection
    public Options Options { get; private set; }

    public ServerViewState State { get; private set; }

    public bool IsWorking => _job != null;

    public bool IsStopping => _job?.IsStopping == true;

    // A fix that goes on where it was left
    public bool IsPaused => State == ServerViewState.Paused;

    // What closing the tab would leave undone
    public bool HasWork => IsWorking || IsPaused;

    private bool _isPausing; // What the work is stopped for

    // The figures of the work, or of the last one
    public ProgressStatus Progress => _ps;

    // What it does or how its work ended, in a few words
    public string Status {
      get {
        if (IsStopping) return _isPausing ? "Pausing..." : "Stopping...";

        switch (State) {
          case ServerViewState.Scanning: return _ps.Database == null ? "Scanning" : $"Scanning {_ps.Database}";
          case ServerViewState.Fixing when _job?.IsWaiting == true: return "Waiting";
          default: return State.ToString();
        }
      }
    }

    // Its icon, for the tab and the Overview; null: connected, nothing done yet
    public SvgImage StateIcon {
      get {
        if (IsStopping || _job?.IsWaiting == true) return Icons.Duration;
        if (IsWorking) return Icons.RunOutline;

        switch (State) {
          case ServerViewState.Paused:  return Icons.PauseOutline;
          case ServerViewState.Done:    return _ps.Errors > 0 ? Icons.StatusInvalidOutline : Icons.CheckmarkGreen;
          case ServerViewState.Stopped: return Icons.StopOutline;
          case ServerViewState.Failed:  return Icons.StatusInvalidOutline;
          default:                      return null;
        }
      }
    }

    // While it fixes, the grid scrolls to the index it is at
    public bool FollowsFix { get; set; } = true;

    // What the window's search box looks through
    public GridControl Grid => grid;

    // The last message: while it works, the index it is at, until it is told to stop
    public string Caption => IsStopping ? Status : _job?.Caption ?? _caption;

    // The index it is at; null: it is at none now
    public Index Current => IsStopping || _job?.IsWaiting == true ? null : _job?.Index;
    public TimeSpan? OperationTime => _job == null || _job.IsWaiting ? (TimeSpan?)null : _job.OperationTime;

    // Of a fix, also of a paused one; null: not known
    public TimeSpan? TimeLeft => State == ServerViewState.Fixing || IsPaused ? _ps.GetTimeLeft(Current?.PagesCount, OperationTime ?? TimeSpan.Zero) : null;

    // The session on the server while it works, and what the server says of it: who blocks it, whom it blocks
    public short? SessionId => _job?.SessionId;
    public SessionState Session => _job?.Session;

    // The same with the command it runs, known here before the server is asked; null: it runs none
    public SessionState DescribeSession() {
      if (Session != null || !(SessionId is short id)) return Session;

      string query = State == ServerViewState.Fixing && Current is Index index ? GetQuery(index) : _job.CommandText?.Trim();
      return query == null ? null : new SessionState { SessionId = id, Query = query };
    }

    // The grid shows what a fix did: chosen and fixed again only after a new scan
    private bool IsFixed => !view.OptionsBehavior.Editable;

    private void Log(string message) {
      Output.Add(message, null, null, _host.Server);
      _caption = message;
    }

    private void Change(ServerViewState state) {
      State = state;
      Tell();
    }

    private void Tell() => StateChanged?.Invoke(this);

    // What the window's buttons may do in this tab now
    public bool CanScan => !IsWorking && _host.Databases.Count > 0;
    public bool HasScript => !IsWorking && !IsFixed && Chosen.Any();
    public bool CanFix => IsPaused || HasScript;
    public bool CanPause => IsWorking && !IsStopping && State == ServerViewState.Fixing;
    public bool CanStop => HasWork && !IsStopping;

    // Those of them that begin, hold or end the work, for its row on the Overview and the menu of its tab
    public IEnumerable<(string Name, SvgImage Icon, Action Run)> Commands {
      get {
        if (CanFix) yield return (IsPaused ? "Continue" : "Fix", Icons.RunOutline, Fix);
        if (CanPause) yield return ("Pause", Icons.PauseOutline, () => _ = Pause());
        if (CanStop) yield return ("Stop", Icons.StopOutline, () => _ = Stop());
      }
    }

    private List<Index> Indexes => view.DataSource as List<Index>;

    // What a fix does and the script has
    private IEnumerable<Index> Chosen => (Indexes ?? new List<Index>()).Where(_ => _.IsSelected && _.FixType != IndexOp.SKIP);

    #endregion

    #region Commands

    // Choose the databases, then scan them
    public void SelectDatabases(bool isConnectionChanged = false) {
      if (IsWorking) return;

      using (DatabaseBox form = new DatabaseBox(_host, Options)) {
        if (form.ShowDialog(FindForm()) != DialogResult.OK) return;

        List<string> dbs = form.GetDatabases();
        bool isDatabaseSelectionEqual = _host.Databases.OrderBy(t => t).SequenceEqual(dbs.OrderBy(t => t));

        _host.Databases = dbs;
        _only = null; // Whole databases from now on
        Settings.SaveChoices(_host);

        if (Settings.ShowWhenConnectionChanged && (!isDatabaseSelectionEqual || isConnectionChanged))
          EditSettings();

        Scan();
      }
    }

    // The settings of this tab, at any time: a scan or a fix that runs goes on with those it began with
    // They are the last ones chosen too: the next tab opens with them
    public void EditSettings() {
      Options edited = SettingsBox.Edit(FindForm(), Options);
      if (edited == null) return;

      Options = edited;
      _host.ConnectTimeout = Options.ConnectionTimeout;
      _host.CommandTimeout = Options.CommandTimeout;
      Settings.SaveChoices(_host);
    }

    // How long the running command of a fix may still end by itself: it has mostly just been done, and is not done again
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(1);

    // As Stop, but Fix goes on with the first index not done
    public Task Pause() {
      if (!CanPause) return Task.CompletedTask;

      _isPausing = true;
      return Stop();
    }

    // Asks the work to stop and returns when it has. What was read or fixed until then stays in the grid
    public async Task Stop() {
      if (IsPaused) {
        LeaveRest();
        Log("Stopped");
        Change(ServerViewState.Stopped);
        return;
      }

      Job job = _job;
      if (job == null) return;

      if (!job.IsStopping)
        Log(_isPausing ? "Pausing..." : "Stopping...");
      Task stopped = job.Stop(State == ServerViewState.Fixing ? Patience : TimeSpan.Zero);
      Tell();
      await stopped;

      // The work's own ending on this thread (Scan, Fix) comes first
      while (_job == job && !IsDisposed)
        await Task.Delay(10);
    }

    public void CopyFixScript() => Dialogs.Copy(FindForm(), GetFixChanges());

    public void SaveFixScript() {
      using (SaveFileDialog dialog = new SaveFileDialog {
        Filter = @"SQL Files (*.sql)|*.sql|Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
        FilterIndex = 0,
        RestoreDirectory = true
      }) {
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
          SaveFixScript(dialog.FileName);
      }
    }

    // With the mark of UTF-8: without it sqlcmd reads the names by the code page of Windows
    internal void SaveFixScript(string fileName) => File.WriteAllText(fileName, GetFixChanges() + Environment.NewLine, Encoding.UTF8);

    #endregion

    #region Scan

    // Does the work of a scan or a fix as the job of this tab. Returns how it ended; an error of a stopped one is only the
    // way its command ended. The tab may be closed by then
    private async Task<(ServerViewState State, Exception Error)> Run(ServerViewState state, ProgressStatus ps, Options options, Action<Job, ConnectionList> work) {
      Job job = _job = new Job(_host, options);
      _isPausing = false;
      _ps = ps.Snapshot();
      Change(state);

      Exception error = null;
      try {
        await job.Run(connections => {
          work(job, connections);
          return true;
        });
      }
      catch (Exception ex) {
        error = ex;
      }

      ps.Duration.Stop();
      _ps = ps;
      _job = null;
      return job.IsStopping ? (ServerViewState.Stopped, null) : error == null ? (ServerViewState.Done, null) : (ServerViewState.Failed, error);
    }

    private void End(ServerViewState state, Exception error, string what) {
      Change(state);
      if (error != null)
        Dialogs.ShowErrorFrom(error, what, _host.ServerInfo);
    }

    // What the tab is of when it was opened with a choice, all of it again at every scan. Null: of whole databases
    private IReadOnlyList<ChosenIndex> _only;
    private readonly HashSet<(string, int, int, int)> _unchecked = new HashSet<(string, int, int, int)>(); // By the user, of these

    private static (string, int, int, int) KeyOf(Index index) => (index.DatabaseName, index.ObjectId, index.IndexId, index.PartitionNumber);

    // These alone, chosen on the tab of the databases: all are shown and checked, nothing is done with them yet
    internal void Scan(IReadOnlyList<ChosenIndex> only) {
      _only = only;
      Scan();
    }

    public async void Scan() {
      if (IsWorking || _host.Databases.Count == 0) return;

      IReadOnlyList<ChosenIndex> only = _only;
      foreach (Index index in only == null ? new List<Index>() : Indexes ?? new List<Index>()) {
        if (index.IsSelected)
          _unchecked.Remove(KeyOf(index));
        else
          _unchecked.Add(KeyOf(index));
      }
      grid.DataSource = null;

      RestoreSortRules();

      view.OptionsBehavior.Editable = true;
      view.OptionsSelection.MultiSelect = true;

      HideSystemColumns();

      ProgressStatus ps = new ProgressStatus { Databases = _host.Databases.Count };
      IProgress<ProgressStatus> progress = new Progress<ProgressStatus>(ShowProgress);
      List<Index> scanned = new List<Index>(), indexes = new List<Index>();

      (ServerViewState state, Exception error) = await Run(ServerViewState.Scanning, ps, Options, (job, connections) => {
        try {
          if (only == null)
            IndexScanner.Scan(job.Host, connections, scanned, ps, progress);
          else
            Options.Use(ChosenIndex.WithoutLimits(job.Options), () => IndexScanner.Scan(job.Host, connections, scanned, ps, progress, only.SelectMany(_ => _.Keys).ToList()));
        }
        finally {
          indexes = only == null ? IndexRules.FindFragmented(scanned) : ChosenIndex.Describe(scanned); // After an error too: the databases read before it are shown
        }
      });
      if (IsDisposed) return;

      _ps.Database = null;
      _ps.Indexes = _ps.IndexesTotal = indexes.Count;
      _ps.IndexesSize = indexes.Sum(_ => _.PagesCount);
      _ps.UnusedSpace = indexes.Sum(_ => _.UnusedPagesCount);

      if (only != null) {
        foreach (Index index in indexes)
          index.IsSelected = !_unchecked.Contains(KeyOf(index));
        List<ChosenIndex> gone = state != ServerViewState.Done ? new List<ChosenIndex>() : only.Where(_ => !indexes.Exists(index => index.DatabaseName == _.Database && _.Has(index))).ToList();
        if (gone.Count > 0)
          Output.Log($"Not found, dropped or empty: {gone.Count}", string.Join(Environment.NewLine, gone), _host.Server);
        Log($"Chosen: {only.Count}{(gone.Count == 0 ? null : $". Not found: {gone.Count}")}");
      }
      else
        Log($"Processed: {scanned.Count}. Fragmented: {_ps.Indexes}{(_ps.Indexes == 0 ? ". No indexes found. Try searching again or change settings..." : string.Empty)}");

      grid.DataSource = indexes;
      End(state, error, "Scan indexes");
    }

    // Reported by a job that is over (the messages of its last moments come after it): not shown
    private void ShowProgress(ProgressStatus snapshot) {
      if (IsDisposed || State != ServerViewState.Scanning || !IsWorking) return;

      _ps = snapshot;
      Tell();
    }

    #endregion

    #region Fix

    private Options _fixOptions; // A paused fix goes on by those it began with

    // Begins with the indexes chosen, or goes on after a pause
    public async void Fix() {
      if (!CanFix) return;

      bool isContinued = IsPaused;
      if (!isContinued)
        ShowFix(Options.Use(Options, () => IndexRules.OrderByPriority(Chosen)));

      List<Index> indexes = Indexes;
      ProgressStatus ps = _ps;
      ps.Duration.Start();
      Log(isContinued ? "Continue processing" : "Start processing");

      IProgress<FixProgress> progress = new Progress<FixProgress>(ShowProgress);
      (ServerViewState state, Exception error) = await Run(ServerViewState.Fixing, ps, _fixOptions, (job, connections) => IndexFixer.Fix(job.Host, connections, indexes, ps, progress));
      if (IsDisposed) return;

      if (state == ServerViewState.Stopped && ps.Fixed == indexes.Count)
        state = ServerViewState.Done; // The last one ended by itself
      else if ((state == ServerViewState.Stopped && _isPausing) || error != null) // Mostly the server is gone: gone on with later
        state = ServerViewState.Paused;

      if (state == ServerViewState.Paused)
        KeepRest();
      else
        LeaveRest();
      Log(state == ServerViewState.Done ? "Done!" : error == null ? state.ToString() : $"{state}. {error.Message}");
      End(state, error, "Fix indexes");
    }

    // The indexes to be fixed alone in the grid, in the order they are gone through
    private void ShowFix(List<Index> indexes) {
      _fixOptions = Options;
      _ps = new ProgressStatus {
        Databases = indexes.Select(_ => _.DatabaseName).Distinct().Count(),
        IndexesTotal = indexes.Count
      };

      foreach (Index row in indexes)
        row.Progress = FixStatus.Waiting;

      SaveSortRules();

      FixBegins?.Invoke(this);
      view.ClearColumnsFilter();
      view.ClearSelection();

      ShowColumn(nameof(Index.Duration), 0);
      ShowColumn(nameof(Index.Progress), 0);
      ShowColumn(nameof(Index.PagesCountBefore), view.Columns[nameof(Index.PagesCount)].VisibleIndex + 1);

      grid.DataSource = indexes;

      view.OptionsBehavior.Editable = false;
      view.OptionsSelection.MultiSelect = false;
    }

    // Paused: the one that was cut short waits again with those never begun
    private void KeepRest() {
      foreach (Index row in Indexes.Where(_ => _.Progress == FixStatus.Stopped || _.Progress == FixStatus.Running)) {
        row.Progress = FixStatus.Waiting;
        row.Error = null;
        row.Duration = null;
      }
      view.RefreshData();
    }

    private void LeaveRest() {
      foreach (Index row in Indexes.Where(_ => _.Progress == FixStatus.Waiting))
        row.Progress = FixStatus.None; // Never begun
      view.RefreshData();
    }

    private void ShowProgress(FixProgress p) {
      if (IsDisposed || State != ServerViewState.Fixing || !IsWorking) return;

      _ps = p.Status;
      Tell();

      int rowHandle = view.GetRowHandle(p.Position);
      if (rowHandle == GridControl.InvalidRowHandle)
        return;

      if (FollowsFix && view.IsRowVisible(rowHandle) == RowVisibleState.Hidden) {
        view.MoveNextPage();
        view.MakeRowVisible(rowHandle);
      }

      view.RefreshRow(rowHandle);
      _barsTimer.Start(); // Runs on when it does already
    }

    #endregion

    #region Grid Methods

    // Of the indexes chosen, by the options of this tab
    private string GetFixChanges() => Options.Use(Options, () => FixScript.Of(Chosen, _host.ServerInfo));

    private string GetFixScript(Index index) => Options.Use(Options, () => FixScript.Of(index, _host.ServerInfo));

    private string GetQuery(Index index) => Options.Use(Options, () => index.GetQuery(_host.ServerInfo));

    private void FixedOpPopupValueChanged(object sender, EventArgs e) {
      Index row = (Index)view.GetFocusedRow();
      if (row == null) return;

      int rowIndex = view.FindRow(row);

      view.PostEditor();
      view.SelectRow(rowIndex);
      view.UpdateCurrentRow();
    }

    private void FixedOpPopup(object sender, EventArgs e) {
      LookUpEdit obj = (LookUpEdit)sender;
      obj.Properties.DataSource = null;

      Index row = (Index)view.GetFocusedRow();
      if (row == null) return;

      List<IndexOp> ops = row.GetOperations(_host.ServerInfo);
      obj.Properties.DropDownRows = ops.Count;
      obj.Properties.DataSource = ops.Select(_ => new { Fix = _, Icon = _.Icon(), Name = _.Description() });
    }

    // The check boxes tell IsSelected, the index's own: a filter does not lose it. A fix leaves it as it is
    private void Check(object row, bool isSelected) {
      if (State != ServerViewState.Fixing)
        ((Index)row).IsSelected = isSelected;
    }

    // The flag of a warning before the name of the index
    private void GridRowCellEdit(object sender, CustomRowCellEditEventArgs e) {
      if (e.Column.FieldName == nameof(Index.IndexName) && (view.GetRow(e.RowHandle) as Index)?.Warning is WarningType warning)
        e.RepositoryItem = _iconEdits.Of(warning == WarningType.UNUSED ? Icons.FlagGreen : warning == WarningType.OVERLAP ? Icons.FlagYellow : Icons.FlagRed);
    }

    // The icon of Progress over an empty text cell: a picture editor, even in a hidden column, makes every row higher
    private void GridCustomDrawCell(object sender, RowCellCustomDrawEventArgs e) {
      if (e.Column.FieldName != nameof(Index.Progress)) return;

      e.DisplayText = string.Empty;
      e.DefaultDraw();
      if ((e.CellValue as FixStatus?)?.Icon() is SvgImage icon)
        GridMethod.DrawIcon(grid, e.Cache, icon, GridMethod.IconPlace(e.Bounds));
      e.Handled = true;
    }

    private void GridRowCellClick(object sender, RowCellClickEventArgs e) {
      if (e.Column?.FieldName != nameof(Index.FixType)) return;

      view.ShowEditor();
      (view.ActiveEditor as LookUpEdit)?.ShowPopup();
    }

    private void GridPopupMenuShowing(object sender, PopupMenuShowingEventArgs e) {
      GridColumn col = e.HitInfo.Column;
      if (col == null || col.Caption == GridMethod.Selection || col.FieldName == nameof(Index.Progress)) return;

      if (e.MenuType == GridMenuType.Column) {
        bool isFrozen = col.Fixed != FixedStyle.None;
        e.Menu.Items.Add(isFrozen ? "Unfreeze Column" : "Freeze Column", Icons.AutoHide, () => FreezeColumn(col, !isFrozen), true);
        AddFilterRowItem(e.Menu);
      }
      else if (e.HitInfo.RowHandle == GridControl.AutoFilterRowHandle) {
        AddFilterRowItem(e.Menu);
      }
      else if (e.MenuType == GridMenuType.Row) {
        if (view.OptionsBehavior.Editable)
          e.Menu.Items.Add(FixActions());

        e.Menu.Items.Add("Copy Fix Script", Icons.Script, CopyFocusedScript);
        e.Menu.Items.Add("Copy Value", Icons.TextBlock, () => CopyValue(col));
        e.Menu.Items.Add("Filter Value", Icons.Filter, () => FilterValue(col));

        if (view.OptionsBehavior.Editable && Excludable.ContainsKey(col.FieldName))
          e.Menu.Items.Add("Exclude Value", Icons.ClearFilter, () => ExcludeValue(col));
        AddFilterRowItem(e.Menu);
      }
    }

    // The row to filter by is there only when it is asked for
    private void AddFilterRowItem(DXPopupMenu menu) =>
      menu.Items.Add(view.OptionsView.ShowAutoFilterRow ? "Hide Filter Row" : "Show Filter Row", Icons.Filter, () => GridFilter.ToggleRow(view), true);

    // The operations this server can do, for all the indexes shown at once
    private DXSubMenuItem FixActions() {
      DXSubMenuItem menu = new DXSubMenuItem("Change Fix Action") { ImageOptions = { SvgImage = Icons.Swap } };
      ServerInfo server = _host.ServerInfo;

      Group(IndexOp.REBUILD, IndexOp.REORGANIZE);
      if (server.IsCompressionAvailable)
        Group(IndexOp.REBUILD_ROW, IndexOp.REBUILD_PAGE, IndexOp.REBUILD_NONE);
      if (server.IsOnlineRebuildAvailable)
        AddAction(IndexOp.REBUILD_ONLINE);
      if (server.IsColumnstoreAvailable) {
        Group(IndexOp.REBUILD_COLUMNSTORE, IndexOp.REBUILD_COLUMNSTORE_ARCHIVE);
        if (server.MajorVersion >= ServerVersion.Sql2016)
          AddAction(IndexOp.CREATE_COLUMNSTORE_INDEX);
      }
      Group(IndexOp.UPDATE_STATISTICS_FULL, IndexOp.UPDATE_STATISTICS_RESAMPLE, IndexOp.UPDATE_STATISTICS_SAMPLE);
      Group(IndexOp.TRUNCATE_TABLE, IndexOp.DISABLE_INDEX, IndexOp.DROP_TABLE);
      Group(IndexOp.SKIP);
      return menu;

      void AddAction(IndexOp op, bool beginGroup = false) => menu.Items.Add(op.Description(), op.Icon(), () => UpdateFixAction(op), beginGroup);

      void Group(params IndexOp[] ops) {
        foreach (IndexOp op in ops)
          AddAction(op, op == ops[0] && menu.Items.Count > 0);
      }
    }

    private void FreezeColumn(GridColumn col, bool freeze) {
      col.Fixed = freeze ? FixedStyle.Left : FixedStyle.None;
      _layout.Save();
    }

    private void CopyFocusedScript() {
      if (view.GetFocusedRow() is Index row)
        Dialogs.Copy(FindForm(), GetFixScript(row));
    }

    private void CopyValue(GridColumn col) => Dialogs.Copy(FindForm(), view.GetFocusedRowCellValue(col)?.ToString());

    private void FilterValue(GridColumn col) => GridFilter.ByValue(view, col, view.FocusedRowHandle);

    // The columns a value of which can be left out, with the way to it
    private static readonly Dictionary<string, Func<Index, string>> Excludable = new Dictionary<string, Func<Index, string>> {
      [nameof(Index.DatabaseName)] = _ => _.DatabaseName,
      [nameof(Index.SchemaName)]   = _ => _.SchemaName,
      [nameof(Index.ObjectName)]   = _ => _.ObjectName,
      [nameof(Index.IndexName)]    = _ => _.IndexName
    };

    private void ExcludeValue(GridColumn col) {
      Func<Index, string> valueOf = Excludable[col.FieldName];
      string value = (string)view.GetFocusedRowCellValue(col);
      grid.DataSource = Indexes.Where(_ => valueOf(_) != value).ToList();
    }

    private void UpdateFixAction(IndexOp op) {
      for (int i = 0; i < view.DataRowCount; i++) {
        if (!(view.GetRow(i) is Index index)) continue;

        if (op == IndexOp.REBUILD_NONE && index.DataCompression == DataCompression.NONE)
          index.FixType = IndexOp.REBUILD;
        else if (index.GetOperations(_host.ServerInfo).Contains(op))
          index.FixType = op;
      }

      view.RefreshData();
    }

    private void GetActiveObjectInfo(object sender, ToolTipControllerGetActiveObjectInfoEventArgs e) {
      if (e.Info == null || e.SelectedControl == grid) {
        GridHitInfo info = view.CalcHitInfo(e.ControlMousePosition);
        if (!info.InRowCell || !view.IsDataRow(info.RowHandle) || info.Column == null || !(view.GetRow(info.RowHandle) is Index index))
          return;

        bool progress = info.Column.FieldName == nameof(Index.Progress);
        bool fix = info.Column.FieldName == nameof(Index.FixType);
        string markup;
        if (progress)
          markup = SqlHighlighter.ToMarkup(GetQuery(index), index.Error);
        else if (fix)
          markup = string.IsNullOrEmpty(GetQuery(index)) ? null : SqlHighlighter.ToMarkup(GetFixScript(index));
        else if (info.Column.FieldName == nameof(Index.IndexName))
          markup = SqlHighlighter.ToMarkup(FixScript.CreateWithDuplicates(index));
        else
          return; // The grid tells the text of a cell that is cut
        if (markup == null)
          return;

        e.Info = GridMethod.Tip(grid, progress || fix ? $"{info.RowHandle} - {info.Column}" : $"{info.RowHandle}", markup);
      }
    }

    #endregion

    // The columns of a fix: hidden while there is none
    private void HideSystemColumns() {
      foreach (string field in new[] { nameof(Index.Progress), nameof(Index.Duration), nameof(Index.PagesCountBefore) })
        view.Columns[field].Visible = false;
    }

    private void ShowColumn(string field, int at) {
      view.Columns[field].Visible = true;
      view.Columns[field].VisibleIndex = at;
    }

    #region Save/Restore Sort

    // The user's sort, while a fix shows its indexes in the order it goes through them
    private GridColumnSortInfo[] _sort = new GridColumnSortInfo[0];

    private void SaveSortRules() {
      _sort = view.SortInfo.ToArray();
      view.ClearSorting();
    }

    // Unless sorted by hand since
    private void RestoreSortRules() {
      if (view.SortInfo.Count == 0)
        view.SortInfo.AddRange(_sort);
      _sort = new GridColumnSortInfo[0];
    }

    #endregion

  }

}
