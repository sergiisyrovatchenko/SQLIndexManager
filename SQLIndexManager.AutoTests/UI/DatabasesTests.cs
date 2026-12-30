using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils.Menu;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.UI {

  // The tab with the databases of a server: what it shows, how it is read, closed and stopped
  [TestClass]
  public class DatabasesTests {

    [TestInitialize]
    public void Reset() => Probe.ResetSettings();

    private static TabFormControl Strip(MainBox form) => Probe.Field<TabFormControl>(form, "tabs");
    private static string Titles(MainBox form) => string.Join("|", Strip(form).Pages.Cast<TabFormPage>().Select(_ => _.Text));
    private static bool Press(MainBox form, Keys keys) => (bool)Probe.Call(form, "ProcessCmdKey", new Message(), keys);
    private static BarItem Item(MainBox form, string name) => Probe.Field<BarItem>(form, name);

    private static DatabaseRow Row(int id, string name, long size = 128, string state = "ONLINE") => new DatabaseRow {
      DatabaseId = id, DatabaseName = name, State = state, UserAccess = "MULTI_USER", HasAccess = true, TotalSize = size, DataSize = size, LogSize = 0
    };

    private static DatabaseFile File(int database, string name) => new DatabaseFile { DatabaseId = database, FileName = name, FileSize = 256, UsedSize = 64 };

    private static DatabaseBackup Backup(string database, BackupType type, int day, long size = 1) =>
      new DatabaseBackup { DatabaseName = database, BackupType = type, FinishDate = new DateTime(2026, 1, day), BackupSize = size };

    private static DatabaseIndex WithKeys(DatabaseIndex index, string keys, string included = null) {
      IEnumerable<IndexColumn> Of(string columns, bool isKey) => (columns ?? string.Empty).Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries).Select(_ =>
        new IndexColumn { Name = _.Replace(" DESC", string.Empty).Trim('[', ']'), IsKey = isKey, IsDescending = _.EndsWith(" DESC") });
      index.SetColumns(Of(keys, true).Concat(Of(included, false)));
      return index;
    }

    private static void ShowFiles(DatabasesView tab, DatabaseRow row, long total, params string[] files) =>
      Probe.Call(tab, "ShowFiles",
                 new List<DatabaseSize> { new DatabaseSize { DatabaseId = row.DatabaseId, Total = total, Data = 256, DataUsed = 64, Log = 128, LogUsed = 32 } },
                 files.Select(_ => File(row.DatabaseId, _)).ToLookup(_ => _.DatabaseId));

    [TestMethod]
    public void TheTab_IsClosedAsAnyOther() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      ServerView indexes = form.Open(Probe.Server("A"));
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      Press(form, Keys.Control | Keys.Q);
      Assert.AreSame(tab, form.OpenDatabases(Probe.Server("a")), "one per server");
      Assert.AreSame(tab, Strip(form).SelectedPage.Tag, "it is shown");
      form.OpenDatabases(Probe.Server("B"));
      Strip(form).SelectedPage = Strip(form).Pages[2];
      Assert.AreEqual("Overview|A|A|B", Titles(form));
      Assert.AreSame(Icons.DatabaseAudit, Strip(form).SelectedPage.ImageOptions.SvgImage);
      Assert.AreEqual("A - SQL Index Manager", form.Title);
      Assert.AreEqual(tab.Host.ServerInfo.ToString(), Item(form, "labelServerInfo").Caption, "the version, as for the indexes");
      Assert.AreEqual("Refresh|True|False|False", $"{Item(form, "buttonRefreshIndex").Caption}|{Item(form, "buttonRefreshIndex").Enabled}|{Item(form, "buttonDatabases").Enabled}|{Item(form, "buttonFix").Enabled}");

      Press(form, Keys.Control | Keys.Q);
      OverviewPage overview = Probe.Field<OverviewPage>(form, "overview");
      Assert.AreEqual(3, ((GridView)overview.Grid.MainView).DataRowCount, "all of them are listed");

      Strip(form).SelectedPage = Strip(form).Pages[1];
      Assert.AreEqual("Refresh", Item(form, "buttonRefreshIndex").Caption);
      Strip(form).SelectedPage = Strip(form).Pages[3];
      Assert.IsTrue(Press(form, Keys.Control | Keys.W));
      Assert.AreEqual("Overview|A|A", Titles(form), "Ctrl+W");

      DXPopupMenu menu = new DXPopupMenu();
      Probe.Call(form, "AddTabItems", menu, Strip(form).Pages[2]);
      menu.Items.Cast<DXMenuItem>().Single(_ => _.Caption == "Close Tabs to Left").GenerateClickEvent();
      Assert.IsTrue(indexes.IsDisposed && !tab.IsDisposed);
      Strip(form).ClosePage(Strip(form).Pages[1]);
      Assert.IsTrue(tab.IsDisposed, "the cross");
      Assert.AreEqual("Overview", Titles(form));
    }));

    // On the Overview only the server and its version, with the icon of its kind; Enter shows the tab
    [TestMethod]
    public void OnTheOverview_ItIsOnlyItsServer() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      form.Open(Probe.Server("B"));
      Strip(form).SelectedPage = Strip(form).Pages[0];
      OverviewPage overview = Probe.Field<OverviewPage>(form, "overview");
      GridView rows = (GridView)overview.Grid.MainView;
      string Told(int at) => string.Join("|", rows.Columns.Where(_ => rows.GetRowCellDisplayText(at, _).Trim().Length > 0).Select(_ => $"{_.FieldName}: {rows.GetRowCellDisplayText(at, _).Trim()}"));
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { Row(5, "Sales"), Row(6, "HR") });
      Probe.Call(form, "RefreshAll");
      Assert.AreEqual($"Server: A|Version: {tab.Host.ServerInfo}", Told(0), "whatever is read");
      DevExpress.Utils.Svg.SvgImage IconOf(int at) => ((DevExpress.XtraEditors.Repository.RepositoryItemTextEdit)((GridViewInfo)rows.GetViewInfo()).GetGridCellInfo(at, rows.Columns["Server"]).Editor).ContextImageOptions.SvgImage;
      Assert.IsTrue(IconOf(0) == Icons.DatabaseAudit && IconOf(1) == Icons.Connect);
      StringAssert.StartsWith(Told(1), "Server: B|");

      rows.FocusedRowHandle = 0;
      Probe.Call(overview, "OnGridKeyDown", null, new KeyEventArgs(Keys.Enter));
      Assert.AreSame(tab, Strip(form).SelectedPage.Tag);
      Strip(form).ClosePage(Strip(form).SelectedPage);
      Strip(form).SelectedPage = Strip(form).Pages[0];
      Assert.AreEqual(1, rows.DataRowCount, "closed, it is listed no longer");
    }));

    // The timeouts are those of the settings at the moment, not those kept for the server: they stay there for its indexes
    [TestMethod]
    public void TheTimeouts_AreOfTheSettings() => Probe.OnStaThread(() => {
      Settings.Options = new Options { ConnectionTimeout = 11, CommandTimeout = 222 };
      RecentHost host = Probe.Server("A");
      (host.ConnectTimeout, host.CommandTimeout) = (300, 20);
      using (ConnectionBox box = new ConnectionBox(host, false, true)) {
        SpinEdit connect = Probe.Field<SpinEdit>(box, "_connectTimeout"), command = Probe.Field<SpinEdit>(box, "_timeout");
        Assert.AreEqual("11 222 False False", $"{connect.Value} {command.Value} {connect.Enabled} {command.Enabled}", "shown, not chosen here");
        RecentHost asked = (RecentHost)Probe.Call(box, "Current");
        Assert.IsTrue(asked.ConnectTimeout == null && asked.CommandTimeout == null);
        Settings.Hosts.Insert(0, host);
        Settings.AddRecentHost(asked);
        Assert.AreEqual("300 20", $"{Settings.Hosts[0].ConnectTimeout} {Settings.Hosts[0].CommandTimeout}");
      }
      using (ConnectionBox box = new ConnectionBox(host, false))
        Assert.AreEqual("300 True", $"{Probe.Field<SpinEdit>(box, "_connectTimeout").Value} {Probe.Field<SpinEdit>(box, "_connectTimeout").Enabled}");

      Probe.WithWindow(form => {
        DatabasesView tab = form.OpenDatabases(host);
        string Of() {
          Job job = (Job)Probe.Call(tab, "NewJob", "Sales");
          return $"{job.Host.ConnectTimeout}/{job.Options.ConnectionTimeout} {job.Options.CommandTimeout}";
        }
        Assert.AreEqual("/11 222", Of());
        Settings.Options = new Options { ConnectionTimeout = 12, CommandTimeout = 333 };
        Assert.AreEqual("/12 333", Of(), "changed meanwhile");
      });
    });

    // Just the server, told apart by the icon: a number is only of tabs of the same kind
    [TestMethod]
    public void TheTitle_IsTheServer() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      form.OpenDatabases(Probe.Server("A"));
      form.Open(Probe.Server("A"));
      form.Open(Probe.Server("A"));
      Assert.AreEqual("Overview|A|A|A (2)", Titles(form));
    }));

    // Who holds a reading up is on the status bar: another session, not one of this tab that only waits before it
    [TestMethod]
    public void WhoBlocksTheReading_IsOnTheStatusBar() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      Dictionary<object, Job> jobs = Probe.Field<Dictionary<object, Job>>(tab, "_detailJobs");
      Job Reading(string caption) {
        Job job = jobs[caption] = new Job(tab.Host, new Options()) { Caption = caption };
        job.Watch(new System.Data.SqlClient.SqlCommand());
        return job;
      }
      Job first = Reading("Read objects: Sales"), last = Reading("Read objects: HR");
      string Told() {
        Probe.Call(form, "RefreshAll");
        return Item(form, "labelInfo").Caption;
      }
      Assert.AreEqual("Read objects: HR", Told());

      first.Tell(new SessionState { SessionId = 61, BlockedBy = 60 });
      Assert.AreEqual("Read objects: Sales (blocked by session 60)", Told(), "not the last one");
      first.Tell(new SessionState { SessionId = 61, Blocks = 1, BlockedSession = 62 });
      Assert.AreEqual("Read objects: HR", Told(), "it goes on");
      jobs.Clear();
    }));

    private static DatabaseObject Table(int id, long? size, long rows) => new DatabaseObject { ObjectId = id, SchemaName = "dbo", ObjectName = $"T{id}", ObjectType = "TABLE", Size = size, DataSize = size, TotalRows = rows };
    private static DatabaseIndex IndexOf(int table, int id, string type, long? size) => new DatabaseIndex { ObjectId = table, IndexId = id, SchemaName = "dbo", ObjectName = $"T{table}", IndexName = id == 0 ? null : $"IX{table}_{id}", IndexType = type, Size = size };

    // 25 of each group, the others are one tile; a heap is a table, not an index
    [TestMethod]
    public void TheBiggest_AreOfTheWholeDatabase() {
      List<DatabaseObject> tables = Enumerable.Range(1, 40).Select(_ => Table(_, _ == 40 ? (long?)null : 10, _ == 7 ? 1000 : 0)).ToList();
      List<DatabaseIndex> indexes = new List<DatabaseIndex> { IndexOf(1, 0, "HEAP", 900), IndexOf(2, 1, "CLUSTERED", 30), IndexOf(2, 2, "NONCLUSTERED", 10), IndexOf(3, 2, "NONCLUSTERED", null) };
      List<BiggestTile> tiles = BiggestTile.Of(tables, indexes);

      Assert.AreEqual("TableSize 26|IndexSize 2|TableRows 1", string.Join("|", tiles.GroupBy(_ => _.Group).Select(_ => $"{_.Key} {_.Count()}")));
      Assert.AreEqual("2.6%", tiles[0].Percent, "of 39, not of the 25");
      Assert.AreEqual("14 more tables 1.09 MB 35.9% True", $"{tiles[25].Name} {tiles[25].Figure} {tiles[25].Percent} {tiles[25].Row == null}");
      Assert.AreEqual(100, tiles.Take(26).Sum(_ => _.Share), 0.001);
      Assert.AreEqual("1 more table", BiggestTile.Of(tables.Take(26).ToList(), indexes)[25].Name);
      Assert.AreEqual(25, BiggestTile.Of(tables.Take(25).ToList(), indexes).Count(_ => _.Group == BiggestGroup.TableSize), "no others");
      Assert.AreEqual("IX2_1 240 KB 75.0% 1|IX2_2 80 KB 25.0% 0.33", string.Join("|", tiles.Where(_ => _.Group == BiggestGroup.IndexSize).Select(_ => $"{_.Name} {_.Figure} {_.Percent} {_.Part:0.##}")));
      Assert.AreEqual("T7 1,000 rows 100.0%", $"{tiles.Last().Name} {tiles.Last().Figure} {tiles.Last().Percent}");
      Assert.AreEqual(0, BiggestTile.Of(new DatabaseObject[0], new DatabaseIndex[0]).Count);
    }

    // A table is chosen with all its indexes, an index with its table but not with the other indexes
    [TestMethod]
    public void ATable_IsChosenWithItsIndexes() {
      DatabaseObject[] tables = { Table(1, 50, 5), Table(2, 40, 4) };
      DatabaseIndex[] indexes = { IndexOf(1, 1, "CLUSTERED", 30), IndexOf(1, 2, "NONCLUSTERED", 20), IndexOf(2, 1, "CLUSTERED", 40) };
      List<BiggestTile> tiles = BiggestTile.Of(tables, indexes);
      string With(DatabaseStorage chosen) => string.Join(" ", tiles.Where(_ => _.IsChosenWith(chosen)).Select(_ => $"{_.Group}:{_.Name}"));
      Assert.AreEqual("TableSize:T1 IndexSize:IX1_1 IndexSize:IX1_2 TableRows:T1", With(tables[0]));
      Assert.AreEqual("TableSize:T1 IndexSize:IX1_2 TableRows:T1", With(indexes[1]));
      Assert.AreEqual("", With(null));
      Assert.IsFalse(BiggestTile.Of(Enumerable.Range(1, 30).Select(_ => Table(_, 9, 0)).ToList(), indexes).Single(_ => _.Row == null).IsChosenWith(tables[0]), "the others");
    }

    // The tiles cover their group without a hole and do not overlap, as big as their values; a group that is empty has no place
    [TestMethod]
    public void TheMap_IsFull() {
      Rectangle place = new Rectangle(10, 20, 906, 300);
      List<BiggestTile> tiles = BiggestTile.Of(Enumerable.Range(1, 30).Select(_ => Table(_, _ * _ * _, 5)).ToList(), new DatabaseIndex[0]);
      List<(BiggestTile Tile, Rectangle Bounds)> map = TileMap.Arrange(tiles, place);
      Assert.AreEqual(52, map.Count);
      foreach (var group in map.GroupBy(_ => _.Tile.Group)) {
        Assert.AreEqual(450 * 300, group.Sum(_ => _.Bounds.Width * _.Bounds.Height), $"{group.Key}");
        Assert.IsTrue(group.All(a => group.All(b => a.Tile == b.Tile || !a.Bounds.IntersectsWith(b.Bounds))), $"{group.Key}");
      }
      Assert.AreEqual(place, map.Select(_ => _.Bounds).Aggregate(Rectangle.Union));
      Assert.AreEqual(0, TileMap.Arrange(tiles, new Rectangle(0, 0, 5, 0)).Count, "no room");
      Assert.AreEqual(0, TileMap.Arrange(new BiggestTile[0], place).Count);
    }

    // A click on a tile chooses its row, seen when its tab is opened; a double click opens that tab
    [TestMethod]
    public void ATile_LeadsToItsRow() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      DetailGridView view = (DetailGridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(Enumerable.Range(1, 60).Select(_ => Table(_, 1000 - _, _)).ToList(), Enumerable.Range(1, 60).Select(_ => IndexOf(_, 1, "CLUSTERED", 1000 + _)).ToList());
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });

      DetailGridView Open(int at) {
        view.SetMasterRowExpandedEx(0, at, true);
        Application.DoEvents();
        return (DetailGridView)view.GetVisibleDetailView(0);
      }
      DatabaseStorage On(DetailGridView map, string handler, BiggestGroup group, int at) {
        (BiggestTile tile, Rectangle bounds) = TileMap.Arrange(map.Tiles, map.MapBounds).Where(_ => _.Tile.Group == group).ElementAt(at);
        Probe.Call(tab, handler, map, new MouseEventArgs(MouseButtons.Left, 1, bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2, 0));
        Application.DoEvents();
        return tile.Row;
      }
      void AssertAt(DatabaseStorage expected, string level) {
        DetailGridView open = (DetailGridView)view.GetVisibleDetailView(0);
        Assert.AreEqual(level, open.LevelName);
        Assert.AreSame(expected, open.GetFocusedRow());
        Assert.AreEqual(RowVisibleState.Visible, open.IsRowVisible(open.FocusedRowHandle));
      }

      DetailGridView biggest = Open(3);
      Assert.AreEqual("Biggest", biggest.LevelName);
      DatabaseStorage table = On(biggest, "OnTileClick", BiggestGroup.TableRows, 10), index = On(biggest, "OnTileClick", BiggestGroup.IndexSize, 20);
      Assert.AreSame(biggest, view.GetVisibleDetailView(0), "a click stays on the map");
      Assert.AreSame(index, row.Chosen);
      Open(0);
      AssertAt(table, "Objects");
      Open(1);
      AssertAt(index, "Indexes");

      // The tab was there already; then the user goes on in it
      table = On(Open(3), "OnTileClick", BiggestGroup.TableRows, 24);
      DetailGridView objects = Open(0);
      AssertAt(table, "Objects");
      objects.FocusedRowHandle = 3;
      Open(3);
      Open(0);
      Assert.AreEqual(3, objects.FocusedRowHandle, "told once");

      foreach (BiggestGroup group in new[] { BiggestGroup.IndexSize, BiggestGroup.TableRows, BiggestGroup.TableSize })
        AssertAt(On(Open(3), "OnTileDoubleClick", group, 15), group == BiggestGroup.IndexSize ? "Indexes" : "Objects");

      biggest = Open(3);
      foreach (string handler in new[] { "OnTileClick", "OnTileDoubleClick" }) {
        DatabaseStorage before = row.Chosen;
        Assert.IsNull(On(biggest, handler, BiggestGroup.TableSize, 25), "the others");
        Assert.AreSame(before, row.Chosen);
        Assert.AreSame(biggest, view.GetVisibleDetailView(0), "lead nowhere");
      }
    }));

    // Without the date of the last read or write there was none: no zeros then
    [TestMethod]
    public void AZeroOfTheUsage_IsShownBesideItsDate() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      DetailGridView view = (DetailGridView)tab.Grid.MainView;
      DatabaseObject Used(int id, long seeks, long updates, bool isRead, bool isWritten) {
        DatabaseObject table = Table(id, 100 - id, 1);
        (table.TotalSeeks, table.TotalScans, table.TotalLookups, table.TotalUpdates) = (seeks, 0, 0, updates);
        table.LastReadAt = isRead ? DateTime.Now : (DateTime?)null;
        table.LastWriteAt = isWritten ? DateTime.Now : (DateTime?)null;
        return table;
      }
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(new[] { Used(1, 5, 0, true, false), Used(2, 0, 7, false, true), Used(3, 0, 0, true, true) }, new DatabaseIndex[0]);
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      view.ExpandMasterRow(0, "Objects");
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      Assert.AreEqual("5,0,0,|,,,7|0,0,0,0", string.Join("|", Enumerable.Range(0, 3).Select(at => string.Join(",", new[] { "TotalSeeks", "TotalScans", "TotalLookups", "TotalUpdates" }.Select(_ => objects.GetRowCellDisplayText(at, _).Trim())))));
    }));

    // Objects and Indexes have a row to filter by; that of a database is not of another one, but the order and the widths are common
    [TestMethod]
    public void TheFilter_IsOfItsDatabaseAlone() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      DetailGridView view = (DetailGridView)tab.Grid.MainView;
      DatabaseRow sales = Row(5, "Sales", 9), hr = Row(6, "HR", 5);
      void Read(DatabaseRow row) => row.SetObjects(Enumerable.Range(1, 30).Select(_ => Table(_, 1000 - _, _)).ToList(), Enumerable.Range(1, 30).Select(_ => IndexOf(_, 1, "CLUSTERED", 1000 + _)).ToList());
      Read(sales);
      Read(hr);
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { sales, hr });
      DetailGridView Open(DatabaseRow row, int at) {
        view.SetMasterRowExpandedEx(view.HandleOf(row), at, true);
        Application.DoEvents();
        return (DetailGridView)view.GetVisibleDetailView(view.HandleOf(row));
      }

      DetailGridView first = Open(sales, 0), second = Open(hr, 0);
      Assert.IsTrue(first.OptionsView.ShowAutoFilterRow && first.OptionsCustomization.AllowFilter && Open(sales, 1).OptionsView.ShowAutoFilterRow && !Open(sales, 2).OptionsView.ShowAutoFilterRow);
      Open(sales, 0);
      first.SetRowCellValue(GridControl.AutoFilterRowHandle, "ObjectName", "2");
      Assert.AreEqual("12 30", $"{first.DataRowCount} {second.DataRowCount}", "anywhere in the name");
      second.SetRowCellValue(GridControl.AutoFilterRowHandle, "TotalRows", 21L);
      Assert.AreEqual("12 10", $"{first.DataRowCount} {second.DataRowCount}", "at least so many");

      second.Columns["ObjectName"].SortOrder = DevExpress.Data.ColumnSortOrder.Descending;
      second.Columns["ObjectName"].Width = 321;
      Application.DoEvents();
      Assert.AreEqual("Descending 321 12 10", $"{first.Columns["ObjectName"].SortOrder} {first.Columns["ObjectName"].Width} {first.DataRowCount} {second.DataRowCount}");
      Assert.AreEqual("2", $"{first.GetRowCellValue(GridControl.AutoFilterRowHandle, "ObjectName")}", "its cell too");

      first.Columns["ObjectName"].FilterInfo = new DevExpress.XtraGrid.Columns.ColumnFilterInfo("[ObjectName] = 'T2'");
      first.ActiveFilter.Clear();
      first.SetRowCellValue(GridControl.AutoFilterRowHandle, "ObjectName", "2");
      Assert.AreEqual(12, first.DataRowCount, "as before, also after one was chosen of the list");

      first.Renew(() => Read(sales));
      Assert.AreEqual(12, first.DataRowCount, "read again");
      Assert.AreEqual(30, Open(sales, 1).DataRowCount, "nor of the other tab");
      view.ApplyFindFilter("hr");
      view.ApplyFindFilter(string.Empty);
      Assert.AreEqual(12, Open(sales, 0).DataRowCount, "hidden and shown again");

      // The map leads to a row the filter hides
      sales.Choose(sales.Objects[2]);
      Open(sales, 3);
      Open(sales, 0);
      Assert.AreEqual("T3 30", $"{((DatabaseObject)first.GetFocusedRow()).ObjectName} {first.DataRowCount}");
      Assert.AreEqual(10, second.DataRowCount);
    }));

    [TestMethod]
    public void ASize_IsFilteredAsItIsShown() {
      string Of(string text) => $"{GridFilter.PagesOf(text)}";
      Assert.AreEqual("12800|12800|196608|9|1|134217728|131072", string.Join("|", new[] { "100", "100 MB", "1.5gb", "72 KB", " 8k ", "1 TB", "1,024 MB" }.Select(Of)));
      Assert.AreEqual("||||", string.Join("|", new[] { "", "MB", "abc", "-5", "1 PB" }.Select(Of)));
      foreach (long pages in new long[] { 1, 129, 121265, 1060000 })
        Assert.AreEqual(pages.FormatPages(), GridFilter.PagesOf(pages.FormatPages()).Value.FormatPages());
    }

    // The menus of the grids opened from the rows, as of the others; their columns are common to all the databases and kept
    [TestMethod]
    public void TheGridsOfARow_HaveTheirMenus() => Probe.OnStaThread(() => {
      DatabaseRow Read(int id, string name) {
        DatabaseRow row = Row(id, name, 20 - id);
        row.SetObjects(new[] { Table(1, 20, 1), Table(2, 10, 2) }, new[] { IndexOf(1, 1, "CLUSTERED", 10) });
        return row;
      }
      DetailGridView Open(DetailGridView from, int at, int relation) {
        from.SetMasterRowExpandedEx(at, relation, true);
        Application.DoEvents();
        return (DetailGridView)from.GetVisibleDetailView(at);
      }
      string Layout(GridView part) => string.Join(" ", part.VisibleColumns.Select(_ => $"{_.FieldName}:{_.Width}")) + "|" + string.Join(" ", part.SortInfo.Cast<DevExpress.XtraGrid.Columns.GridColumnSortInfo>().Select(_ => $"{_.Column.FieldName} {_.SortOrder}"));
      string Items(DXPopupMenu menu) => string.Join("|", menu.Items.Cast<DXMenuItem>().Where(_ => _.Visible).Select(_ => $"{(_.BeginGroup ? "- " : "")}{_.Caption}: {GridLayoutTests.Icon(_)}"));
      DXPopupMenu Header(GridView part, string field) {
        DevExpress.XtraGrid.Menu.GridViewColumnMenu menu = new DevExpress.XtraGrid.Menu.GridViewColumnMenu(part);
        menu.Init(part.Columns[field]);
        Probe.Call(part, "RaisePopupMenuShowing", new PopupMenuShowingEventArgs(GridMenuType.Column, menu, new GridHitInfo { Column = part.Columns[field] }, true));
        return menu;
      }
      void Press(DXPopupMenu menu, string caption) {
        menu.Items.Cast<DXMenuItem>().Single(_ => _.Caption == caption).GenerateClickEvent();
        Application.DoEvents();
      }

      string before = null, changed = null;
      Probe.WithWindow(form => {
        DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
        DetailGridView view = (DetailGridView)tab.Grid.MainView;
        Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { Read(5, "Sales"), Read(6, "HR") });
        DetailGridView first = Open(view, 0, 0), second = Open(view, 1, 0);
        const string common = "Sort Ascending: SortAscending|Sort Descending: SortDescending|- Hide This Column: HideColumn|Column Chooser: ColumnChooser|";
        Assert.AreEqual(common + "- Filter Editor...: Filter|- Restore Default Layout: ResetLayout", Items(Header(first, "ObjectName")));
        Assert.AreEqual(common + "- Restore Default Layout: ResetLayout", Items(Header(Open(view, 0, 2), "FileName")), "no filter there");
        first = Open(view, 0, 0);
        foreach ((int relation, string field) in new[] { (0, "IndexName"), (1, "ColumnName") })
          StringAssert.EndsWith(Items(Header(Open(first, 0, relation), field)), "|- Restore Default Layout: ResetLayout", field);
        first.CollapseAllDetails();

        before = Layout(first);
        StringAssert.StartsWith(before, "Chosen:");
        Press(Header(first, "Size"), "Hide This Column");
        Press(Header(first, "ObjectName"), "Sort Descending");
        first.Columns["ObjectName"].Width = 333;
        first.Columns["TotalRows"].VisibleIndex = 1;
        first.SetRowCellValue(GridControl.AutoFilterRowHandle, "ObjectName", "2");
        Application.DoEvents();
        changed = Layout(first);
        Assert.IsTrue(!changed.Contains(" Size:") && changed.Contains("ObjectName:333") && changed.EndsWith("|ObjectName Descending"), changed);
        Assert.AreEqual(changed, Layout(second), "of the other database too");
        Press(Header(second, "ObjectName"), "Restore Default Layout");
        Assert.AreEqual($"{before} {before}", $"{Layout(first)} {Layout(second)}");
        Assert.AreEqual("1 2", $"{first.DataRowCount} {second.DataRowCount}", "the filter is of one alone");

        // Of a cell: its text as it is shown
        DevExpress.XtraGrid.Menu.GridViewMenu menu = new DevExpress.XtraGrid.Menu.GridViewMenu(second);
        Rectangle cell = ((GridViewInfo)second.GetViewInfo()).GetGridCellInfo(0, second.Columns["ObjectName"]).Bounds;
        Probe.Call(second, "RaisePopupMenuShowing", new PopupMenuShowingEventArgs(GridMenuType.Row, menu, second.CalcHitInfo(new Point(cell.X + 5, cell.Y + 5)), true));
        Assert.AreEqual("Copy Value: TextBlock|Filter Value: Filter", Items(menu));
        Press(menu, "Filter Value");
        Assert.AreEqual("1 T1", $"{second.DataRowCount} {second.GetRowCellValue(0, "ObjectName")}");

        first.Columns["ObjectName"].Width = 222;
        first.Columns["Size"].Visible = false;
        Application.DoEvents();
      });

      // The next start
      Probe.WithWindow(form => {
        DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
        Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { Read(5, "Sales") });
        string kept = Layout(Open((DetailGridView)tab.Grid.MainView, 0, 0));
        Assert.IsTrue(kept.Contains("ObjectName:222") && !kept.Contains(" Size:") && kept.StartsWith("Chosen:"), kept);
      });
    });

    // Each once wherever it is chosen. A table is chosen when all that can be is, an index when all its partitions are
    [TestMethod]
    public void WhatIsChosen_IsOneList() {
      DatabaseIndex pk = IndexOf(1, 1, "CLUSTERED", 100), ix = IndexOf(1, 2, "NONCLUSTERED", 50), xml = IndexOf(1, 256000, "XML PRIMARY", 70), empty = IndexOf(1, 3, "NONCLUSTERED", 0), off = IndexOf(1, 4, "NONCLUSTERED", 9);
      foreach (DatabaseIndex index in new[] { pk, ix, xml, off })
        index.TotalRows = 5;
      off.IsDisabled = true;
      Assert.AreEqual("True True False False False", string.Join(" ", new[] { pk, ix, xml, empty, off }.Select(_ => _.CanBeMaintained)));
      DatabaseObject table = Table(1, 200, 5);
      table.Indexes = new List<DatabaseIndex> { pk, ix, xml, empty, off };
      DatabasePartition[] parts = new[] { 0L, 10, 20, 20 }.Select((rows, i) => new DatabasePartition { IndexName = pk.IndexName, PartitionNumber = i + 1, TotalRows = rows, Size = 25 }).ToArray();

      ChosenIndexes chosen = new ChosenIndexes();
      string State() => $"{chosen.StateOf("db", table)?.ToString() ?? "part"} {chosen.StateOf("db", pk)?.ToString() ?? "part"} {chosen.StateOf("db", ix)} {chosen.Count} {chosen.Size}";
      Assert.AreEqual("False False False 0 0", State());
      chosen.Choose("db", new[] { ix, ix }, true);
      Assert.AreEqual("part False True 1 50", State());
      chosen.Choose("db", table.Indexes, true);
      Assert.AreEqual("True True True 2 150", State(), "but those that cannot be");
      Assert.AreEqual(false, chosen.StateOf("other", table));

      chosen.Choose("db", pk, new[] { 3 }, false, parts);
      Assert.AreEqual("part part True 2 100", State());
      Assert.AreEqual("1 2:2 2:4", string.Join(" ", chosen.ToList().SelectMany(_ => _.Keys).Select(_ => _.PartitionNumber == null ? "1" : $"2:{_.PartitionNumber}").OrderBy(_ => _)));
      chosen.Choose("db", pk, new[] { 1, 3 }, true, parts);
      Assert.AreEqual("True True True 2 150", State(), "the empty one is not missed");
      chosen.Choose("db", pk, new[] { 2, 3, 4 }, false, parts);
      Assert.AreEqual("part False True 1 50", State());

      chosen.Choose("db", new[] { pk }, true);
      chosen.Retain("db", new[] { IndexOf(1, 1, "CLUSTERED", 100), ix });
      Assert.AreEqual("part False True 1 50", State(), "read again: it is empty now");
      chosen.Forget("db");
      Assert.AreEqual(0, chosen.Count);
    }

    // The check boxes of the grids are of the same list; the button of the window goes to a tab with these alone
    [TestMethod]
    public void TheChosenIndexes_GoToATabOfTheirOwn() => Probe.OnStaThread(() => Probe.WithServer(true, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      DetailGridView view = (DetailGridView)tab.Grid.MainView;
      DatabaseIndex[] indexes = { IndexOf(1, 1, "CLUSTERED", 100), IndexOf(1, 2, "NONCLUSTERED", 50), IndexOf(2, 256000, "SPATIAL", 70) };
      foreach (DatabaseIndex index in indexes)
        index.TotalRows = 5;
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(new[] { Table(1, 150, 5), Table(2, 70, 5) }, indexes);
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      DetailGridView Open(DetailGridView from, int at, string level) {
        from.SetMasterRowExpandedEx(at, Enumerable.Range(0, from.GetRelationCount(at)).First(_ => from.GetRelationName(at, _) == level), true);
        Application.DoEvents();
        return (DetailGridView)from.GetVisibleDetailView(at);
      }
      string Checks(GridView part) => string.Join(" ", Enumerable.Range(0, part.DataRowCount).Select(_ => $"{part.GetRowCellValue(_, ChosenColumn.FieldName) ?? "-"}"));
      void Press(GridView part, int at) {
        part.FocusedRowHandle = at;
        Probe.Call(part, "RaiseKeyDown", new KeyEventArgs(Keys.Space)); // As a click on its box
        Application.DoEvents();
      }
      BarItem run = Item(form, "buttonFix");
      Assert.AreEqual(false, run.Enabled);

      GridCellInfo cell = ((GridViewInfo)Open(view, 0, "Objects").GetViewInfo()).GetGridCellInfo(0, ((GridView)view.GetVisibleDetailView(0)).Columns[ChosenColumn.FieldName]);
      foreach (int x in new[] { cell.CellButtonRect.X + cell.CellButtonRect.Width / 2, cell.Bounds.Right - 17 }) {
        DevExpress.Utils.DXMouseEventArgs mouse = new DevExpress.Utils.DXMouseEventArgs(MouseButtons.Left, 1, x, cell.Bounds.Y + 5, 0);
        Probe.Call(view.GetVisibleDetailView(0), "RaiseRowCellClick", new RowCellClickEventArgs(mouse, 0, cell.Column));
        Assert.AreEqual(x > cell.CellButtonRect.Right ? 2 : 0, tab.Chosen.Count, "the button that opens the row chooses nothing");
      }
      tab.Chosen.Forget("Sales");

      DetailGridView tables = Open(view, 0, "Objects"), own = Open(tables, 0, "Indexes");
      Press(own, 1);
      Assert.AreEqual("False True|- -|True", $"{Checks(own)}|{Checks(tables)}|{run.Enabled}", "a part of the table; the other one has nothing to choose");
      Assert.AreEqual("1 400 KB", $"{Item(form, "labelIndexes").Caption} {Item(form, "labelIndexesSize").Caption}");
      Press(tables, 0);
      Assert.AreEqual("True True|True -|True True -", $"{Checks(own)}|{Checks(tables)}|{Checks(Open(view, 0, "Indexes"))}", "then all of it, everywhere");
      Press((GridView)view.GetVisibleDetailView(0), 0);

      Probe.Call(form, "ButtonRunClick", null, null);
      ServerView opened = (ServerView)Strip(form).SelectedPage.Tag;
      Assert.AreEqual("Sales", string.Join("|", opened.Host.Databases));
      Assert.AreEqual("IX1_2", string.Join("|", Probe.Field<IReadOnlyList<ChosenIndex>>(opened, "_only").Select(_ => _.IndexName)));
      Assert.IsTrue(opened.IsWorking, "it reads at once");
      _ = opened.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !opened.IsWorking));
      Assert.AreEqual(1, tab.Chosen.Count, "still chosen here");
    })));

    // The search box of the window looks through the grid of the tab
    [TestMethod]
    public void TheSearch_IsOfTheTab() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { Row(5, "Sales"), Row(6, "HR") });
      Assert.AreSame(tab.Grid, Probe.Field<DevExpress.XtraEditors.Repository.RepositoryItemSearchControl>(form, "boxSearchControl").Client);
      GridView view = (GridView)tab.Grid.MainView;
      view.ApplyFindFilter("sal");
      Assert.AreEqual("1 Sales", $"{view.DataRowCount} {view.GetRowCellValue(0, "DatabaseName")}");
    }));

    // An open row stays open and shows what is read after it was opened
    [TestMethod]
    public void ARow_OpensToItsFiles() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow small = Row(5, "Small", 256), big = Row(6, "Big", 1024);
      List<DatabaseRow> rows = new List<DatabaseRow> { small, big };
      Probe.Call(tab, "ShowDatabases", rows);
      Assert.AreEqual("Big", view.GetRowCellValue(0, "DatabaseName"), "the biggest first");
      Assert.AreEqual("2 MB|", $"{view.GetRowCellDisplayText(1, "DataSize").Trim()}|{view.GetRowCellDisplayText(1, "DataUsedSize").Trim()}", "not known yet: empty, not zero");

      Assert.AreEqual("Objects|Indexes|Files|Biggest", string.Join("|", Enumerable.Range(0, view.GetRelationCount(0)).Select(_ => view.GetRelationName(0, _))));
      view.ExpandMasterRow(1, "Files");
      Application.DoEvents();
      Assert.IsTrue(view.GetMasterRowExpanded(1), "also before anything is read");

      ShowFiles(tab, small, 384, "data", "log");
      Application.DoEvents();
      Assert.IsTrue(view.GetMasterRowExpanded(1), "it stays open");
      ShowFiles(tab, big, 100, "data");
      Assert.AreEqual("Small", view.GetRowCellValue(0, "DatabaseName"), "sorted again: the size of the other one was not exact");
      Assert.IsTrue(view.GetMasterRowExpanded(0) && !view.GetMasterRowExpanded(1), "also in another place");
      ShowFiles(tab, big, 1024, "data");
      Assert.AreEqual("2 MB|512 KB|1,024 KB|3 MB", string.Join("|", new[] { "DataSize", "DataUsedSize", "LogSize", "TotalSize" }.Select(_ => view.GetRowCellDisplayText(1, _).Trim())));
      GridView files = (GridView)view.GetVisibleDetailView(1);
      Assert.AreEqual("2 data 2 MB 1.50 MB", $"{files.DataRowCount} {files.GetRowCellValue(0, "FileName")} {files.GetRowCellDisplayText(0, "FileSize").Trim()} {files.GetRowCellDisplayText(0, "FreeSize").Trim()}");

      Probe.Call(tab, "ShowBackups", new List<DatabaseBackup> { Backup("SMALL", BackupType.Full, 1), Backup("Small", BackupType.Log, 2) });
      Assert.AreEqual($"{new DateTime(2026, 1, 1):yyyy-MM-dd HH:mm}||{new DateTime(2026, 1, 2):yyyy-MM-dd HH:mm}", string.Join("|", new[] { "Full", "Diff", "Log" }.Select(_ => view.GetRowCellDisplayText(1, $"{_}BackupDate"))), "in the row itself");
      Assert.IsTrue(view.GetMasterRowExpanded(1), "it is still open");
    }));

    // Read when the row is opened, not with the list; their tab is the first one, whatever the others have
    [TestMethod]
    public void TheObjects_AreReadWhenTheRowIsOpened() => Probe.OnStaThread(() => Probe.WithServer(true, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales", 256), offline = Row(6, "Old", 128, "OFFLINE");
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row, offline });
      ShowFiles(tab, row, 384, "data");
      Assert.IsFalse(tab.IsReading, "nothing is asked for yet");

      view.ExpandMasterRow(0);
      Application.DoEvents();
      Assert.AreEqual("Objects", view.GetRelationName(0, view.GetVisibleDetailRelationIndex(0)), "though the files are here already");
      Assert.IsTrue(tab.IsReading);
      Assert.AreEqual("Read objects: Sales|Stop|True", $"{tab.Caption}|{Item(form, "buttonRefreshIndex").Caption}|{Item(form, "buttonRefreshIndex").Enabled}");
      view.SetMasterRowExpanded(0, false);
      view.ExpandMasterRow(0);
      Assert.AreEqual(1, Probe.Field<Dictionary<object, Job>>(tab, "_detailJobs").Count, "once");

      System.Threading.Thread.Sleep(SystemInformation.DoubleClickTime + 50); // Else it is the second click of a double one
      Item(form, "buttonRefreshIndex").PerformClick();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));
      Assert.AreEqual("Stopped|0", $"{tab.Caption}|{tab.Progress.Errors}");
      view.SetMasterRowExpanded(0, false);
      view.ExpandMasterRow(0);
      Assert.IsTrue(tab.IsReading, "opened again, read again");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));

      Application.DoEvents();
      Assert.AreEqual("True False", string.Join(" ", new[] { 0, 1 }.Select(_ => !((GridViewInfo)view.GetViewInfo()).GetGridCellInfo(_, view.VisibleColumns[0]).CellButtonRect.IsEmpty)), "no button at the one offline");
      DoubleClick(tab, view, 1, "DatabaseName");
      view.ExpandMasterRow(1);
      Assert.IsFalse(view.GetMasterRowExpanded(1) || tab.IsReading);

      row.SetObjects(new List<DatabaseObject> { new DatabaseObject { SchemaName = "dbo", ObjectName = "Orders", StorageType = "B-TREE", IndexCount = 2, Size = 256, DataSize = 192, TotalRows = 1234567 }, new DatabaseObject { SchemaName = "dbo", ObjectName = "InMemory" } },
                     new List<DatabaseIndex> {
                       new DatabaseIndex { ObjectName = "Items", IndexName = "PK_Items", TotalSize = 224, Size = 224 },
                       WithKeys(new DatabaseIndex { ObjectName = "Orders", IndexName = "PK_Orders", TotalSize = 256, Size = 192 }, "[Year], [ID] DESC"),
                       new DatabaseIndex { ObjectName = "Orders", IndexName = "IX_Orders", TotalSize = 256, Size = 64 }
                     });
      Application.DoEvents();
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      Assert.AreEqual("2 Orders 2 MB 1,234,567", $"{objects.DataRowCount} {objects.GetRowCellValue(0, "ObjectName")} {objects.GetRowCellDisplayText(0, "Size").Trim()} {objects.GetRowCellDisplayText(0, "TotalRows").Trim()}");
      Assert.AreEqual("B-TREE 2: 1.50 MB + 512 KB", $"{objects.GetRowCellValue(0, "StorageType")} {objects.GetRowCellValue(0, "IndexCount")}: {objects.GetRowCellDisplayText(0, "DataSize").Trim()} + {objects.GetRowCellDisplayText(0, "IndexSize").Trim()}");
      Assert.AreEqual("", objects.GetRowCellDisplayText(1, "Size").Trim() + objects.GetRowCellDisplayText(1, "IndexSize").Trim(), "a table in memory has no size");
      view.ExpandMasterRow(0, "Indexes");
      GridView indexes = (GridView)view.GetVisibleDetailView(0);
      Assert.AreEqual("PK_Orders|IX_Orders|PK_Items", string.Join("|", Enumerable.Range(0, 3).Select(_ => indexes.GetRowCellValue(_, "IndexName"))), "by the size of the object, its indexes together");
      Assert.AreEqual("Chosen TotalSize", $"{indexes.VisibleColumns[0].FieldName} {indexes.VisibleColumns[1].FieldName}");
      Assert.AreEqual("PK_Orders [Year], [ID] DESC 1.50 MB", $"{indexes.GetRowCellValue(0, "IndexName")} {indexes.GetRowCellValue(0, "IndexColumns")} {indexes.GetRowCellDisplayText(0, "Size").Trim()}");
      view.SetMasterRowExpanded(0, false);
      view.ExpandMasterRow(0);
      Assert.IsFalse(tab.IsReading, "they are kept");
    })));

    private static DatabaseObject Table(int id, string name, long size = 1) => new DatabaseObject { ObjectId = id, ObjectName = name, Size = size };
    private static DatabaseIndex Index(int table, string name, long size = 1) => new DatabaseIndex { ObjectId = table, IndexName = name, Size = size };

    // Opens a row of the grid as a double click on its name does
    private static void DoubleClick(DatabasesView tab, GridView view, int row, string column) {
      Application.DoEvents();
      Rectangle cell = ((GridViewInfo)view.GetViewInfo()).GetGridCellInfo(row, view.Columns[column]).Bounds;
      Probe.Call(tab, "OnRowDoubleClick", view, new MouseEventArgs(MouseButtons.Left, 2, cell.X + 30, cell.Y + 5, 0));
      Application.DoEvents();
    }

    // 20 rows whatever there is to show; changed by the user, it is that of every tab of the row
    [TestMethod]
    public void TheHeightOfAnOpenRow_IsOfAllItsTabs() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales", 256);
      row.SetObjects(Enumerable.Range(1, 50).Select(_ => Table(_, $"T{_}")), new[] { Index(1, "PK") });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row, Row(6, "HR") });

      view.ExpandMasterRow(0);
      int Height(string name) {
        view.ExpandMasterRow(0, name);
        Application.DoEvents();
        return view.GetVisibleDetailView(0).ViewRect.Height;
      }
      int height = Height("Objects");
      Assert.AreEqual(20, ((GridViewInfo)view.GetVisibleDetailView(0).GetViewInfo()).RowsInfo.Count);
      Assert.AreEqual($"{height} {height}", $"{Height("Files")} {Height("Indexes")}", "also of an empty one");

      ((DetailGridView)view.GetVisibleDetailView(0)).DetailHeight = 200; // As its lower edge does when dragged
      Assert.AreEqual("200 200", $"{Height("Files")} {Height("Objects")}");
      view.CollapseMasterRow(0);
      Assert.AreEqual(200, Height("Objects"), "opened again");
      view.ExpandMasterRow(1);
      Assert.AreEqual(height, view.GetVisibleDetailView(1).DetailHeight, "another row has its own");
    }));

    // On the left, by icons: the names are in the tips
    [TestMethod]
    public void TheTabs_AreIconsOnTheLeft() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      DatabaseObject orders = Table(1, "Orders");
      orders.IsPartitioned = true;
      row.SetObjects(new[] { orders }, new[] { Index(1, "PK") });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      view.ExpandMasterRow(0);
      GridView tables = (GridView)view.GetVisibleDetailView(0);
      tables.ExpandMasterRow(0);
      Application.DoEvents();
      string Tips(GridView open) {
        List<string> tips = new List<string>();
        for (int y = open.ViewRect.Top; y < open.ViewRect.Top + 180; y += 5) {
          DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs e = new DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs(tab.Grid, null, null, new Point(open.ViewRect.Left + 12, y));
          Probe.Call(tab, "OnGetTip", null, e);
          if (e.Info != null && !tips.Contains(e.Info.Text)) tips.Add(e.Info.Text);
        }
        return string.Join("|", tips);
      }
      Assert.AreEqual("Objects|Indexes|Files|Biggest", Tips(tables));
      Assert.AreEqual("Indexes|Partitions|Columns", Tips((GridView)tables.GetVisibleDetailView(0)));

      Dictionary<string, DevExpress.Utils.Svg.SvgImage> icons = Probe.StaticField<Dictionary<string, DevExpress.Utils.Svg.SvgImage>>(typeof(DatabasesView), "TabIcons");
      Assert.AreEqual("Objects|Indexes|Files|Biggest|Partitions|Columns", string.Join("|", icons.Keys), "each has one");
      Assert.AreEqual(icons.Count, icons.Values.Distinct().Count(), "of its own");
    }));

    // Also after another tab is chosen by the mouse: the tabs are laid out again then
    [TestMethod]
    public void TheIconsOfTheTabs_StayInTheMiddle() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(new[] { Table(1, 10, 1) }, new[] { Index(1, "PK") });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      view.ExpandMasterRow(0);

      List<DevExpress.XtraTab.ViewInfo.BaseTabPageViewInfo> Tabs() {
        tab.Grid.Refresh();
        object info = ((GridView)view.GetVisibleDetailView(0)).GetViewInfo();
        return ((DevExpress.XtraTab.IXtraTab)TabControlOf.GetValue(info)).ViewInfo.HeaderInfo.AllPages.Cast<DevExpress.XtraTab.ViewInfo.BaseTabPageViewInfo>().ToList();
      }
      int[] Icons() => Tabs().Select(_ => _.Image.X).ToArray();
      int[] opened = Icons();
      Assert.AreEqual(1, opened.Distinct().Count(), "one under another");
      Rectangle first = Tabs()[0].Bounds;
      Assert.IsTrue(Math.Abs(opened[0] * 2 + 16 - first.X * 2 - first.Width) <= 1, "in the middle");

      foreach (int i in new[] { 1, 3, 0 }) {
        Rectangle at = Tabs()[i].Bounds;
        Click(tab.Grid, new Point(at.X + at.Width / 2, at.Y + at.Height / 2));
        Assert.AreEqual(view.GetRelationName(0, i), ((GridView)view.GetVisibleDetailView(0)).LevelName);
        CollectionAssert.AreEqual(opened, Icons(), $"tab {i}");
      }
    }));

    private static readonly System.Reflection.PropertyInfo TabControlOf = typeof(GridViewInfo).GetProperty("TabControl", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr keys, IntPtr at);

    // By the messages of the mouse: moved there, pressed, let go of
    private static void Click(Control control, Point at) {
      IntPtr place = (IntPtr)(at.Y << 16 | at.X);
      SendMessage(control.Handle, 0x200, IntPtr.Zero, place);
      SendMessage(control.Handle, 0x201, (IntPtr)1, place);
      SendMessage(control.Handle, 0x202, IntPtr.Zero, place);
      Application.DoEvents();
    }

    // Dragged further than there is room for, the lower edge of an open table makes the grid of the tables higher too
    [TestMethod]
    public void AnInnerGrid_GrowsWithTheOuterOne() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales", 9);
      row.SetObjects(Enumerable.Range(1, 50).Select(_ => Table(_, $"T{_}", 100 - _)), Enumerable.Range(1, 40).Select(_ => Index(3, $"IX{_}")));
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row, Row(6, "HR", 5) });
      view.ExpandMasterRow(0);
      GridView tables = (GridView)view.GetVisibleDetailView(0);
      tables.ExpandMasterRow(2);
      Application.DoEvents();
      DetailGridView Inner() => (DetailGridView)tables.GetVisibleDetailView(2);

      void Drag(int by) {
        int y = Inner().ViewRect.Bottom - 5;
        while (tables.CalcHitInfo(new Point(400, y)).HitTest != GridHitTest.RowDetailEdge)
          Assert.IsTrue(++y < Inner().ViewRect.Bottom + 5, "its edge");
        void Mouse(string handler, MouseButtons button, int at) {
          Probe.Call(tab.Grid, handler, new MouseEventArgs(button, 1, 400, at, 0));
          Application.DoEvents();
        }
        Mouse("OnMouseMove", MouseButtons.None, y);
        Mouse("OnMouseDown", MouseButtons.Left, y);
        Mouse("OnMouseMove", MouseButtons.Left, y + by);
        Mouse("OnMouseUp", MouseButtons.Left, y + by);
      }

      int outer = tables.DetailHeight, inner = Inner().DetailHeight;
      Drag(30);
      Assert.AreEqual(inner + 30, Inner().DetailHeight, 4);
      Assert.AreEqual(outer, tables.DetailHeight, "there was room");
      int seen = Inner().ViewRect.Height;
      Drag(150);
      Assert.AreEqual(seen + 150, Inner().DetailHeight, 4);
      GridViewInfo place = (GridViewInfo)tables.GetViewInfo();
      int needed = Inner().ViewRect.Top + Inner().DetailHeight + tables.DetailVerticalIndent, cut = tables.DetailHeight - tables.ViewRect.Height; // By the window
      Assert.IsTrue(tables.DetailHeight > outer);
      Assert.AreEqual(needed, place.ViewRects.Rows.Bottom + cut, 1, "as much as it needs");
      outer = tables.DetailHeight;
      Drag(-100);
      Assert.AreEqual(outer, tables.DetailHeight, "the outer one stays as it was made");
    }));

    [TestMethod]
    public void ADoubleClick_OpensAndCloses() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(new[] { Table(1, "Orders", 9), Table(2, "Items", 5) }, new[] { Index(1, "IX_Small", 2), Index(1, "PK", 7), Index(2, "PK_Items", 5) });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });

      DoubleClick(tab, view, 0, "DatabaseName");
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      Assert.AreEqual("Objects", objects.LevelName);
      DoubleClick(tab, objects, 0, "ObjectName");
      Assert.AreEqual("Indexes|Columns", string.Join("|", Enumerable.Range(0, objects.GetRelationCount(0)).Select(_ => objects.GetRelationName(0, _))));
      GridView indexes = (GridView)objects.GetVisibleDetailView(0);
      Assert.AreEqual("Indexes: PK IX_Small", $"{indexes.LevelName}: {string.Join(" ", Enumerable.Range(0, indexes.DataRowCount).Select(_ => indexes.GetRowCellValue(_, "IndexName")))}", "its own, the biggest first");
      Assert.IsFalse(tab.IsReading, "they are here already");

      foreach (GridView grid in new[] { view, objects, indexes })
        Assert.IsFalse(grid.OptionsBehavior.AllowPartialRedrawOnScrolling, "a scroll would leave traces of the frames");

      DoubleClick(tab, objects, 0, "ObjectName");
      Assert.IsFalse(objects.GetMasterRowExpanded(0));
      DoubleClick(tab, view, 0, "DatabaseName");
      Assert.IsFalse(view.GetMasterRowExpanded(0));
    }));

    [TestMethod]
    public void ThePartitions_AreOnlyOfAPartitionedTable() => Probe.OnStaThread(() => Probe.WithServer(true, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      DatabaseObject orders = Table(1, "Orders", 9);
      orders.IsPartitioned = true;
      row.SetObjects(new[] { orders, Table(2, "Items", 5) }, new[] { Index(1, "PK"), Index(2, "PK_Items") });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      view.ExpandMasterRow(0);
      DetailGridView objects = (DetailGridView)view.GetVisibleDetailView(0);
      string Tabs(int handle) => string.Join("|", Enumerable.Range(0, objects.GetRelationCount(handle)).Select(_ => objects.GetRelationName(handle, _)));
      Assert.AreEqual("System|Partitioned|Type|Storage", string.Join("|", objects.VisibleColumns.Skip(20).Select(_ => _.Caption)));
      Assert.IsTrue((bool)objects.GetRowCellValue(objects.LocateByValue("ObjectName", "Orders"), "IsPartitioned"));
      Assert.AreEqual("Indexes|Partitions|Columns", Tabs(0));
      Assert.AreEqual("Indexes|Columns", Tabs(1));

      objects.ExpandMasterRow(0);
      Assert.IsFalse(tab.IsReading);
      objects.ExpandMasterRow(0, "Partitions");
      Assert.IsTrue(tab.IsReading, "read when it is looked at");
      StringAssert.StartsWith(tab.Caption, "Read partitions: Sales.");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));

      objects.Renew(() => row.SetObjects(new[] { Table(1, "Orders", 9) }, new[] { Index(1, "PK") }));
      Application.DoEvents();
      Assert.AreEqual("Indexes|Columns Indexes", $"{Tabs(0)} {objects.GetVisibleDetailView(0).LevelName}", "not partitioned any more: opens to the indexes");
    })));

    // Of the grid that has the focus; what has nothing to open to is left alone
    [TestMethod]
    public void Enter_OpensAndClosesTheRow() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(new[] { Table(1, "Orders") }, new[] { Index(1, "PK") });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row, Row(6, "Old", 64, "OFFLINE") });
      Application.DoEvents();
      void Enter(GridView part, Keys keys = Keys.Enter) {
        tab.Grid.FocusedView = part;
        Probe.Call(tab.Grid, "OnKeyDown", new KeyEventArgs(keys));
        Application.DoEvents();
      }
      Enter(view);
      Assert.IsTrue(view.GetMasterRowExpanded(0));
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      Enter(objects);
      Assert.IsTrue(objects.GetMasterRowExpanded(0) && view.GetMasterRowExpanded(0), "a table inside of it");
      Enter((GridView)objects.GetVisibleDetailView(0));
      Assert.IsTrue(objects.GetMasterRowExpanded(0), "an index has nothing to open to");
      Enter(objects);
      Assert.IsTrue(!objects.GetMasterRowExpanded(0) && view.GetMasterRowExpanded(0));
      Enter(view, Keys.Shift | Keys.Enter);
      Assert.IsTrue(view.GetMasterRowExpanded(0), "Enter alone");
      Enter(view);
      Assert.IsFalse(view.GetMasterRowExpanded(0));
      view.FocusedRowHandle = 1;
      Enter(view);
      Assert.IsFalse(view.GetMasterRowExpanded(1), "offline");
    }));

    // On the tab Indexes: only a partitioned one has the button; it opens to the same grid as those of a table
    [TestMethod]
    public void APartitionedIndex_OpensToItsPartitions() => Probe.OnStaThread(() => Probe.WithServer(true, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      DatabaseIndex[] Read() {
        DatabaseIndex[] indexes = { Index(1, "PK", 9), Index(1, "IX", 5), Index(2, "PK", 3) };
        indexes[0].IsPartitioned = true;
        return indexes;
      }
      row.SetObjects(new[] { Table(1, "Orders", 14), Table(2, "Items", 3) }, Read());
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      view.ExpandMasterRow(0, "Indexes");
      DetailGridView open = (DetailGridView)view.GetVisibleDetailView(0);
      Application.DoEvents();
      int Of(int table, string name) => open.HandleOf(Index(table, name));
      string Buttons() => string.Join("|", new[] { Of(1, "PK"), Of(1, "IX"), Of(2, "PK") }.Select(_ => !((GridViewInfo)open.GetViewInfo()).GetGridCellInfo(_, open.VisibleColumns[0]).CellButtonRect.IsEmpty));
      Assert.AreEqual("True|False|False", Buttons());

      DoubleClick(tab, open, Of(1, "IX"), "IndexName");
      open.ExpandMasterRow(Of(1, "IX"));
      Assert.IsFalse(open.GetMasterRowExpanded(Of(1, "IX")) || tab.IsReading, "nothing to open");

      DoubleClick(tab, open, Of(1, "PK"), "IndexName");
      Assert.IsTrue(open.GetMasterRowExpanded(Of(1, "PK")) && tab.IsReading);
      StringAssert.EndsWith(tab.Caption, ".PK");
      GridView partitions = (GridView)open.GetVisibleDetailView(Of(1, "PK"));
      Assert.AreEqual("Partitions 10", $"{partitions.LevelName} {((DetailGridView)partitions).DetailRows}");
      Assert.AreEqual(string.Join("|", Probe.Field<GridView>(tab, "viewPartitions").Columns.Select(_ => $"{_.Caption} {_.Width}")), string.Join("|", partitions.Columns.Select(_ => $"{_.Caption} {_.Width}")), "the same grid");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));

      open.Renew(() => row.SetObjects(new[] { Table(1, "Orders", 14), Table(2, "Items", 3) }, Read()));
      Application.DoEvents();
      Assert.IsTrue(open.GetMasterRowExpanded(Of(1, "PK")) && tab.IsReading, "read again, it is still open");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));
    })));

    // Red: more, green: less, yellow: another text, date or flag. Against the refresh before, and only that one
    [TestMethod]
    public void WhatARefreshChanges_IsColored() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      const string More = "FFDFDC", Less = "DDF3D6", Other = "FFF6CC";
      string ColorIn(GridView grid, int handle, string field) {
        ComparedRow compared = (ComparedRow)grid.GetRow(handle);
        if (!(DatabasesView.ColorOf(compared, field, grid.GetRowCellValue(handle, field), Color.White) is Color color)) return "";

        // It has begun to fade already, by a shade or two
        bool Is(string full) => new[] { color.R, color.G, color.B }.Select((part, n) => Math.Abs(part - Convert.ToInt32(full.Substring(n * 2, 2), 16))).All(_ => _ <= 6);
        return new[] { More, Less, Other }.FirstOrDefault(Is) ?? $"{color}";
      }
      string Colors(GridView grid, int handle, params string[] names) => string.Join("|", names.Select(_ => ColorIn(grid, handle, _)));
      DatabaseObject Read(long size, long? seeks, string storage) => new DatabaseObject { ObjectId = 1, ObjectName = "T", Size = size, DataSize = size, TotalSeeks = seeks, StorageType = storage };

      DatabaseRow row = Row(5, "Sales", 256);
      row.SetObjects(new[] { Read(100, null, "HEAP") }, new[] { Index(1, "IX", 60) });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      ShowFiles(tab, row, 384, "data");
      view.ExpandMasterRow(0);
      DetailGridView objects = (DetailGridView)view.GetVisibleDetailView(0);
      string[] fields = { "TotalSize", "RecoveryModel", "IsReadOnly", "DatabaseName" }, tables = { "Size", "TotalSeeks", "StorageType", "TotalScans", "ObjectName" };
      Assert.AreEqual("||| ||||", $"{Colors(view, 0, fields)} {Colors(objects, 0, tables)}", "read for the first time");

      DatabaseRow again = Row(5, "Sales", 256);
      again.RecoveryModel = "FULL";
      again.IsReadOnly = again.IsAutoClose = true;
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { again });
      Assert.AreEqual(Other, Colors(view, 0, "IsAutoClose"));
      Assert.AreEqual($"|{Other}|{Other}|", Colors(view, 0, fields), "the size is not read again yet");
      ShowFiles(tab, row, 400, "data");
      Assert.AreEqual($"{More}|{Other}|{Other}|", Colors(view, 0, fields));
      objects.Renew(() => row.SetObjects(new[] { Read(90, 5, "B-TREE") }, new[] { Index(1, "IX", 70) }));
      Assert.AreEqual($"{Less}|{More}|{Other}||", Colors(objects, 0, tables));
      Assert.AreEqual(Change.More, row.Indexes[0].ChangeOf("Size", row.Indexes[0].Size));

      // Half way to white, then gone
      int Shade(double part) {
        row.Objects[0].ComparedAt = DateTime.UtcNow.AddSeconds(-part * ComparedRow.FadeTime.TotalSeconds);
        return DatabasesView.ColorOf(row.Objects[0], "TotalSeeks", 5L, Color.White).Value.G;
      }
      Assert.AreEqual(0xEF, Shade(0.5), 1);
      Assert.AreEqual(0xFF, Shade(1));

      again = Row(5, "Sales", 256);
      again.RecoveryModel = "FULL";
      again.IsReadOnly = true;
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { again });
      objects.Renew(() => row.SetObjects(new[] { Read(90, 5, "B-TREE") }, new[] { Index(1, "IX", 70) }));
      Assert.AreEqual("||| ||||", $"{Colors(view, 0, fields)} {Colors(objects, 0, tables)}", "nothing new since");
      Assert.IsNull(row.Objects[0].Previous.Previous, "one step back is kept");
    }));

    // By the counters of two refreshes; begun anew (a restart, AUTO_CLOSE), they tell nothing
    [TestMethod]
    public void TheDiskLoad_IsBetweenTwoRefreshes() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      const long MB = 1024 * 1024;
      void Read(long ms, long read, long written) {
        FileStats Stats() => new FileStats { SampleMs = ms, ReadBytes = read, ReadCount = ms / 100, ReadStall = ms / 40, WrittenBytes = written };
        DatabaseFile file = File(5, "data");
        file.Stats = Stats();
        Probe.Call(tab, "ShowFiles", new List<DatabaseSize> { new DatabaseSize { DatabaseId = 5, Total = 1, Stats = Stats() } }, new[] { file }.ToLookup(_ => _.DatabaseId));
      }
      string[] fields = { "ReadSize", "WrittenSize", "ReadRate", "WriteRate", "ReadLatency", "WriteLatency" };
      string Told() => string.Join("|", fields.Select(_ => view.GetRowCellDisplayText(0, _).Trim()));

      Read(1000, 100 * MB, 0);
      Assert.AreEqual("|||||", Told(), "the first time there is nothing to compare with");
      Read(5000, 180 * MB, 2048);
      Assert.AreEqual("80.0 MB|2.0 KB|20.0 MB/s|0.5 KB/s|2.5 ms|", Told());
      Assert.AreEqual(20 * MB, row.Files[0].ReadRate, "the file too");
      Read(6000, 180 * MB, 2048);
      Assert.AreEqual("|||||", Told().Replace("2.5 ms", ""), "nothing since");
      Read(7000, MB, 0);
      Assert.IsNull(row.ReadRate, "begun anew");
      ShowFiles(tab, row, 384, "data");
      Assert.AreEqual("|||||", Told(), "no right to see them");
    }));

    // Of a refresh to the end of the last open row; of a row opened later, its own
    [TestMethod]
    public void TheTime_IsOfAllThatIsRead() => Probe.OnStaThread(() => Probe.WithServer(true, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      GridView view = (GridView)tab.Grid.MainView;
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { Row(5, "Sales", 9), Row(6, "HR", 5) });
      System.Diagnostics.Stopwatch time = tab.Progress.Duration;
      view.ExpandMasterRow(0);
      Assert.IsTrue(time.IsRunning);
      Assert.IsTrue(Probe.WaitFor(() => time.ElapsedMilliseconds > 300));
      view.ExpandMasterRow(1);
      Assert.IsTrue(time.ElapsedMilliseconds > 300, "both together");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));
      Assert.IsFalse(time.IsRunning);
      Assert.AreEqual(time.Elapsed.ToString(@"hh\:mm\:ss\.fff"), Item(form, "labelElapsedTime").Caption, "on the status bar");

      view.SetMasterRowExpanded(0, false);
      view.ExpandMasterRow(0);
      Assert.IsTrue(time.IsRunning && time.ElapsedMilliseconds < 300, "anew");
    })));

    // While there is nothing to show yet: in the grid, in an open row and in an open table, on the tabs that are being read
    [TestMethod]
    public void TheFirstReading_ShowsASpinner() => Probe.OnStaThread(() => Probe.WithServer(true, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      DetailGridView view = (DetailGridView)tab.Grid.MainView;
      bool IsShown(GridView grid) => (bool)Probe.Call(tab, "IsWaiting", grid);
      int Blue() {
        Application.DoEvents();
        using (Bitmap image = new Bitmap(tab.Grid.Width, tab.Grid.Height)) {
          tab.Grid.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
          return Enumerable.Range(0, image.Width * image.Height).Count(_ => image.GetPixel(_ % image.Width, _ / image.Width).ToArgb() == Color.FromArgb(0x34, 0x87, 0xC7).ToArgb());
        }
      }
      Assert.AreEqual("False 0", $"{IsShown(view)} {Blue()}");
      tab.Reload();
      Assert.IsTrue(IsShown(view) && Blue() > 20, "the list");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));
      Assert.AreEqual("False 0", $"{IsShown(view)} {Blue()}");
      Assert.IsTrue(Probe.WaitFor(() => !Probe.Field<Timer>(tab, "_spin").Enabled), "nothing is painted in vain");

      DatabaseRow row = Row(5, "Sales");
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      view.ExpandMasterRow(0);
      Assert.IsTrue(IsShown((GridView)view.GetVisibleDetailView(0)) && Blue() > 20, "the objects");
      view.ExpandMasterRow(0, "Indexes");
      Assert.IsTrue(IsShown((GridView)view.GetVisibleDetailView(0)));
      view.ExpandMasterRow(0, "Files");
      Assert.IsFalse(IsShown((GridView)view.GetVisibleDetailView(0)), "there are just none");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));

      row.SetObjects(new[] { Table(1, "Orders") }, new[] { Index(1, "PK") });
      view.ExpandMasterRow(0, "Objects");
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      objects.ExpandMasterRow(0, "Columns");
      Assert.IsTrue(IsShown((GridView)objects.GetVisibleDetailView(0)) && Blue() > 20, "the columns");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));
    })));

    // Stopped: everything read before stays, open as it was
    [TestMethod]
    public void AStoppedRefresh_LeavesTheOldData() => Probe.OnStaThread(() => Probe.WithServer(true, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales", 9);
      row.SetObjects(new[] { Table(1, "Orders") }, new[] { Index(1, "PK") });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row, Row(6, "HR", 5) });
      ShowFiles(tab, row, 384, "data");
      view.ExpandMasterRow(0);
      ((GridView)view.GetVisibleDetailView(0)).ExpandMasterRow(0);
      string Told() => $"{view.DataRowCount} {view.GetRowCellDisplayText(0, "TotalSize").Trim()} {view.GetMasterRowExpanded(0)} {row.Files.Count} {row.Objects.Count} {((GridView)view.GetVisibleDetailView(0)).GetMasterRowExpanded(0)}";
      string before = Told();

      tab.Reload();
      Assert.IsTrue(tab.IsReading);
      Assert.AreEqual(before, Told(), "while it is read");
      Assert.IsFalse((bool)Probe.Call(tab, "IsWaiting", view) && view.DataRowCount == 0, "no spinner over the data");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));
      Assert.AreEqual($"{before} Stopped", $"{Told()} {tab.Caption}");

      Probe.Call(tab, "ReadOpenRows");
      Assert.IsTrue(tab.IsReading);
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));
      Assert.AreEqual(before, Told(), "stopped at an open row");
    })));

    // Green all over; read for the first time, nothing is new
    [TestMethod]
    public void ANewRow_IsGreen() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      string New(params ComparedRow[] rows) => string.Concat(rows.Select(_ => _.IsNew ? 1 : 0));
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      ShowFiles(tab, row, 384, "data");
      row.SetObjects(new[] { Table(1, "Orders") }, new[] { Index(1, "PK") });
      Assert.AreEqual("0000", New(row, row.Files[0], row.Objects[0], row.Indexes[0]));

      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { Row(5, "Sales"), Row(6, "HR", 64) });
      DatabaseRow added = (DatabaseRow)view.GetRow(1);
      ShowFiles(tab, row, 384, "data", "data2");
      row.SetObjects(new[] { Table(1, "Orders"), Table(2, "Items") }, new[] { Index(1, "PK"), Index(1, "IX"), Index(2, "PK") });
      Assert.AreEqual("01 01 01 011", $"{New(row, added)} {New(row.Files.ToArray())} {New(row.Objects.ToArray())} {New(row.Indexes.ToArray())}");
      foreach (string field in new[] { "DatabaseName", "TotalSize", "IsReadOnly" })
        Assert.AreEqual(0xF3, DatabasesView.ColorOf(added, field, view.GetRowCellValue(1, field), Color.White).Value.G, 1, field);
      added.ComparedAt = DateTime.UtcNow - ComparedRow.FadeTime;
      Assert.AreEqual(Color.White.ToArgb(), DatabasesView.ColorOf(added, "DatabaseName", "HR", Color.White).Value.ToArgb(), "faded");

      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { Row(5, "Sales"), Row(6, "HR", 64) });
      Assert.AreEqual("00", New(row, added), "not new the next time");
    }));

    [TestMethod]
    public void AZeroSize_IsLeftEmpty() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales", 0);
      row.SetObjects(new[] { new DatabaseObject { ObjectId = 1, Size = 0, DataSize = 0, UncompressedSize = 0, UnusedSpace = 0, TotalSeeks = 0, LastReadAt = DateTime.Now } }, new DatabaseIndex[0]);
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      Assert.AreEqual("0 KB||", $"{view.GetRowCellDisplayText(0, "TotalSize").Trim()}|{view.GetRowCellDisplayText(0, "DataSize")}|{view.GetRowCellDisplayText(0, "LogSize")}");
      view.ExpandMasterRow(0);
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      Assert.AreEqual("0 KB|||||0", string.Join("|", new[] { "Size", "IndexSize", "DataSize", "UncompressedSize", "UnusedSpace", "TotalSeeks" }.Select(_ => objects.GetRowCellDisplayText(0, _).Trim())), "a count is not a size");
    }));

    [TestMethod]
    public void TheRangeOfAPartition_IsInWords() {
      string Of(object lower, object upper, bool isRight = true) => new DatabasePartition { LowerBoundary = lower, UpperBoundary = upper, IsRangeRight = isRight }.Range;
      DateTime day = new DateTime(2024, 1, 1);
      Assert.AreEqual("< 2024-01-01", Of(null, day));
      Assert.AreEqual(">= 2024-01-01 AND < 2025-01-01", Of(day, day.AddYears(1)));
      Assert.AreEqual(">= 2024-01-01 12:30:00", Of(day.AddHours(12.5), null));
      Assert.AreEqual("> 100 AND <= 200", Of(100, 200, false));
      Assert.AreEqual("All", Of(null, null));
    }

    // Refreshed: what is open stays open and is read again, 4 databases at a time; one that is gone goes with what it showed
    [TestMethod]
    public void ARefresh_KeepsTheRowsOpen() => Probe.OnStaThread(() => Probe.WithServer(true, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      GridView view = (GridView)tab.Grid.MainView;
      List<DatabaseRow> Read(int count) => Enumerable.Range(1, count).Select(_ => Row(_, $"DB{_}", 1000 - _)).ToList();
      List<DatabaseRow> rows = Read(8);
      foreach (DatabaseRow row in rows)
        row.SetObjects(new[] { Table(1, "Orders"), Table(2, "Gone") }, new[] { Index(1, "PK") });
      Probe.Call(tab, "ShowDatabases", rows.ToList());
      for (int i = 0; i < 7; i++)
        view.ExpandMasterRow(i);
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      objects.ExpandMasterRow(0);
      objects.ExpandMasterRow(1);
      Assert.IsFalse(tab.IsReading);

      List<DatabaseRow> again = Read(8);
      again.RemoveAt(6);
      again[5].State = "RESTORING";
      again[0].RecoveryModel = "FULL";
      Probe.Call(tab, "ShowDatabases", again);
      Application.DoEvents();
      Assert.AreEqual("DB1 DB2 DB3 DB4 DB5 DB6 DB8", string.Join(" ", Enumerable.Range(0, view.DataRowCount).Select(_ => view.GetRowCellValue(_, "DatabaseName"))));
      Assert.AreEqual("1111100", string.Concat(Enumerable.Range(0, view.DataRowCount).Select(_ => view.GetMasterRowExpanded(_) ? 1 : 0)));
      Assert.AreEqual("FULL", view.GetRowCellValue(0, "RecoveryModel"), "with what is new");

      Probe.Call(tab, "ReadOpenRows");
      Assert.IsFalse(view.GetMasterRowExpanded(5), "nothing to show of it");
      Assert.AreEqual("5 databases", $"{Probe.Field<Dictionary<object, Job>>(tab, "_detailJobs").Count} databases");
      Assert.IsTrue(Probe.WaitFor(() => Probe.Field<System.Threading.SemaphoreSlim>(tab, "_connections").CurrentCount == 0), "4 at a time, the fifth waits");
      Assert.IsTrue(rows[0].HasObjects && !rows[7].HasObjects, "a closed one is read when it is opened");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading), "the one that waits too");
      Assert.AreEqual(4, Probe.Field<System.Threading.SemaphoreSlim>(tab, "_connections").CurrentCount);

      ((DetailGridView)objects).Renew(() => rows[0].SetObjects(new[] { Table(3, "New", 9), Table(1, "Orders") }, new[] { Index(1, "PK"), Index(1, "IX") }));
      Application.DoEvents();
      int orders = ((DetailGridView)objects).HandleOf(Table(1, null));
      Assert.AreEqual("True 2", $"{objects.GetMasterRowExpanded(orders)} {((GridView)objects.GetVisibleDetailView(orders)).DataRowCount}", "its table is still open");
      Assert.IsFalse(objects.GetMasterRowExpanded(1 - orders));
    })));

    // As in Execution Plan Viewer: the indexes of the current one's table in a pale blue, wherever they are in the list
    [TestMethod]
    public void TheIndexesOfTheCurrentTable_AreToldApart() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(new[] { Table(1, "Orders", 9), Table(2, "Items", 5) }, new[] { Index(1, "PK", 7), Index(2, "PK_Items", 5), Index(1, "IX", 2) });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      view.ExpandMasterRow(0, "Indexes");
      GridView indexes = (GridView)view.GetVisibleDetailView(0);
      indexes.ClearSorting();
      const string Same = "FFECF4FC", Current = "FFDCDCDC", Other = "FFFFFFFF";
      string Told() {
        Application.DoEvents();
        GridViewInfo info = (GridViewInfo)indexes.GetViewInfo();
        using (Bitmap image = new Bitmap(tab.Grid.Width, tab.Grid.Height)) {
          tab.Grid.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
          return string.Join("|", Enumerable.Range(0, 3).Select(_ => info.GetGridCellInfo(_, indexes.Columns["SchemaName"]).Bounds).Select(_ => image.GetPixel(_.X + 10, _.Y + 9).ToArgb().ToString("X8")));
        }
      }
      indexes.FocusedRowHandle = 0;
      Assert.AreEqual($"{Current}|{Other}|{Same}", Told());
      indexes.FocusedRowHandle = 1;
      Assert.AreEqual($"{Other}|{Current}|{Other}", Told(), "those of the table before are plain again");
      indexes.FocusedRowHandle = 2;
      Assert.AreEqual($"{Same}|{Other}|{Current}", Told());

      view.ExpandMasterRow(0, "Objects");
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      objects.ExpandMasterRow(0);
      GridView own = (GridView)objects.GetVisibleDetailView(0);
      Assert.AreEqual(Color.White, DatabasesView.BackOf(own, own.FocusedRowHandle == 0 ? 1 : 0), "under a table they are all its own");
    }));

    // As in the grid of the indexes. Under a table, a column of equal values has none: there is nothing to compare
    [TestMethod]
    public void TheSizesAndTheUsage_HaveBars() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseIndex Of(int table, string name, long size, long unused, long? rows, long seeks) {
        DatabaseIndex index = Index(table, name, size);
        (index.TotalSize, index.UncompressedSize, index.UnusedSpace, index.TotalRows, index.TotalSeeks, index.TotalScans) = (size, size, unused, rows, seeks, 5000);
        return index;
      }
      DatabaseObject Big(int id, string name, long size) {
        DatabaseObject table = Table(id, name, size);
        (table.DataSize, table.UncompressedSize, table.UnusedSpace, table.TotalRows, table.TotalSeeks, table.TotalUpdates) = (size / 2, size, size / 4, size, size, size);
        return table;
      }
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(new[] { Big(1, "Orders", 100000), Big(2, "Same", 100000) },
                     new[] { Of(1, "PK", 9000, 17, 10800, 9000), Of(1, "IX", 9, 700, 10800, 10), Of(1, "Disabled", 9, 7, null, 10), Of(2, "One", 5000, 500, 5000, 5000) });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });

      const string Red = "F8C6C5", Blue = "C2DBF8", Teal = "C0ECE7", Green = "CFECC2", Yellow = "FBF0B0", Used = "FDF7D7", Updated = "E7F5E0"; // The last two are half as strong
      string[] palette = { Red, Blue, Teal, Green, Yellow, Used, Updated };

      // The colour at the beginning of the cell; no bar: a dot, whatever the row is painted with
      string Bars(GridView part, int at, params string[] columns) {
        part.TopRowIndex = 0;
        part.OptionsView.ColumnAutoWidth = true; // All of them are seen
        Application.DoEvents();
        GridViewInfo info = (GridViewInfo)part.GetViewInfo();
        using (Bitmap image = new Bitmap(tab.Grid.Width, tab.Grid.Height)) {
          tab.Grid.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
          return string.Join(" ", columns.Select(_ => info.GetGridCellInfo(at, part.Columns[_]).Bounds).Select(_ => $"{image.GetPixel(_.X + 3, _.Y + 3).ToArgb() & 0xFFFFFF:X6}").Select(_ => palette.Contains(_) ? _ : "."));
        }
      }

      view.ExpandMasterRow(0, "Indexes");
      GridView indexes = (GridView)view.GetVisibleDetailView(0);
      int At(GridView part, string field, string value) => part.LocateByValue(field, value);
      string[] ofIndexes = { "TotalSize", "Size", "UncompressedSize", "UnusedSpace", "TotalRows", "TotalSeeks", "TotalScans" };
      Assert.AreEqual($"{Red} {Blue} . . {Green} {Used} {Used}", Bars(indexes, At(indexes, "IndexName", "PK"), ofIndexes), "equal scans are of no matter here; what is small has none");
      Assert.AreEqual($". . . {Teal} {Green} . {Used}", Bars(indexes, At(indexes, "IndexName", "IX"), ofIndexes));

      view.ExpandMasterRow(0, "Objects");
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      Assert.AreEqual($"{Red} {Yellow} {Blue} . {Teal} {Green} {Used} {Updated}", Bars(objects, At(objects, "ObjectName", "Orders"), "Size", "DataSize", "IndexSize", "UncompressedSize", "UnusedSpace", "TotalRows", "TotalSeeks", "TotalUpdates"), "also of equal tables");

      string[] ofTable = ofIndexes.Skip(1).ToArray();
      objects.ExpandMasterRow(At(objects, "ObjectName", "Orders"), "Indexes");
      GridView own = (GridView)objects.GetVisibleDetailView(At(objects, "ObjectName", "Orders"));
      Assert.AreEqual($"{Blue} . . . {Used} .", Bars(own, At(own, "IndexName", "PK"), ofTable), "the same rows and scans in all; one that is not known does not count");
      objects.CollapseAllDetails();
      objects.ExpandMasterRow(At(objects, "ObjectName", "Same"), "Indexes");
      own = (GridView)objects.GetVisibleDetailView(At(objects, "ObjectName", "Same"));
      Assert.AreEqual(". . . . . .", Bars(own, 0, ofTable), "the only one");
    }));

    // The width of the bars of a column, in percent of a full one, without the outline
    private static int[] Bars(GridView part, string field, int color, string key, params object[] rows) {
      part.OptionsView.ColumnAutoWidth = false;
      part.MakeColumnVisible(part.Columns[field]);
      Application.DoEvents();
      GridViewInfo info = (GridViewInfo)part.GetViewInfo();
      using (Bitmap image = new Bitmap(part.GridControl.Width, part.GridControl.Height)) {
        part.GridControl.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
        return rows.Select(row => {
          Rectangle cell = info.GetGridCellInfo(part.LocateByValue(key, row), part.Columns[field]).Bounds;
          return (int)Math.Round(Enumerable.Range(cell.X, cell.Width).Count(x => (image.GetPixel(x, cell.Y + 3).ToArgb() & 0xFFFFFF) == color) * 10.0 / (cell.Width - 4)) * 10;
        }).ToArray();
      }
    }

    // The used space of the size of its own files, not of the biggest database. The sizes themselves are
    // each up to the biggest one of their column. The same in the dialog of databases
    [TestMethod]
    public void TheBarOfTheUsedSpace_IsItsPartOfTheSize() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      string Of(GridView part) {
        object[] names = { "Big", "Small", "Half", "Empty" };
        return $"{string.Join(" ", Bars(part, "DataUsedSize", 0xE0EDFB, "DatabaseName", names))} | {string.Join(" ", Bars(part, "LogUsedSize", 0xDFF5F3, "DatabaseName", names))}";
      }
      void AllBars(GridView part) {
        Assert.AreEqual("100 0 50 0 | 50 80 100 0", Of(part));
        CollectionAssert.AreEqual(new[] { 100, 10, 0 }, Bars(part, "TotalSize", 0xF8C6C5, "DatabaseName", "Big", "Half", "Small"));
        CollectionAssert.AreEqual(new[] { 100, 10, 0 }, Bars(part, "DataSize", 0xC2DBF8, "DatabaseName", "Big", "Half", "Small"));
        CollectionAssert.AreEqual(new[] { 100, 30, 10 }, Bars(part, "LogSize", 0xC0ECE7, "DatabaseName", "Big", "Half", "Small"), "not of the biggest database");
        Assert.AreEqual("Total Size|Data Size|Data Used|Log Size|Log Used", string.Join("|", part.VisibleColumns.Skip(5).Take(5).Select(_ => _.Caption)));
      }
      (string Name, long Data, long DataUsed, long Log, long LogUsed)[] sizes = { ("Big", 1000000, 1000000, 1000, 500), ("Small", 100, 0, 100, 80), ("Half", 100000, 50000, 300, 300), ("Empty", 0, 0, 0, 0) };

      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      Probe.Call(tab, "ShowDatabases", sizes.Select((_, i) => {
        DatabaseRow row = Row(i + 5, _.Name, 50);
        (row.DataSize, row.LogSize) = (25, 25);
        return row;
      }).ToList());
      Assert.AreEqual("0 0 0 0 | 0 0 0 0", Of(view), "not known yet");
      Probe.Call(tab, "ShowFiles", sizes.Select((_, i) => new DatabaseSize { DatabaseId = i + 5, Total = _.Data + _.Log, Data = _.Data, DataUsed = _.DataUsed, Log = _.Log, LogUsed = _.LogUsed }).ToList(), new DatabaseFile[0].ToLookup(_ => _.DatabaseId));
      AllBars(view);

      using (DatabaseBox box = new DatabaseBox(new RecentHost { Server = "", ServerInfo = new ServerInfo("", "RTM", "", "Developer Edition", "16.0.1000", false) })) {
        const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        typeof(DatabaseBox).GetField("_scanning", Any).SetValue(box, true); // No server is asked
        box.Show();
        typeof(DatabaseBox).GetField("_databases", Any).SetValue(box, sizes.Select(_ => new Database { DatabaseName = _.Name, DataSize = _.Data, DataUsedSize = _.DataUsed, LogSize = _.Log, LogUsedSize = _.LogUsed }).ToList());
        Probe.Call(box, "ScanDatabasesFinish");
        AllBars(Probe.Field<GridView>(box, "view"));
      }
    }));

    // Of the size in its row, also in the grid of the indexes; from 512 KB
    [TestMethod]
    public void TheBarOfTheUnusedSpace_IsItsPartOfTheSize() => Probe.OnStaThread(() => {
      const int Teal = 0xC0ECE7;
      Probe.WithWindow(form => {
        DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
        GridView view = (GridView)tab.Grid.MainView;
        T With<T>(T storage, long unused) where T : DatabaseStorage {
          storage.UnusedSpace = unused;
          return storage;
        }
        DatabaseRow row = Row(5, "Sales");
        row.SetObjects(new[] { With(Table(1, "Big", 100000), 10000), With(Table(2, "Half", 2000), 1000), With(Table(3, "Small", 50), 50) },
                       new[] { With(Index(1, "PK", 40000), 8000), With(Index(1, "IX", 1000), 1000), With(Index(2, "Other", 1000), 300) });
        Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
        view.ExpandMasterRow(0, "Objects");
        GridView objects = (GridView)view.GetVisibleDetailView(0);
        CollectionAssert.AreEqual(new[] { 10, 50, 0 }, Bars(objects, "UnusedSpace", Teal, "ObjectName", "Big", "Half", "Small"));
        CollectionAssert.AreEqual(new[] { 100, 0 }, Bars(objects, "Size", 0xF8C6C5, "ObjectName", "Big", "Half"));
        ((DetailGridView)objects).Renew(() => row.SetObjects(new[] { With(Table(1, "Big", 100000), 10000), With(Table(2, "Half", 200000), 100000) }, row.Indexes.ToList()));
        CollectionAssert.AreEqual(new[] { 50, 100 }, Bars(objects, "Size", 0xF8C6C5, "ObjectName", "Big", "Half"), "read again, the scale is new");
        CollectionAssert.AreEqual(new[] { 10, 50 }, Bars(objects, "UnusedSpace", Teal, "ObjectName", "Big", "Half"));
        objects.ExpandMasterRow(objects.LocateByValue("ObjectName", "Big"), "Indexes");
        CollectionAssert.AreEqual(new[] { 20, 100 }, Bars((GridView)objects.GetVisibleDetailView(objects.LocateByValue("ObjectName", "Big")), "UnusedSpace", Teal, "IndexName", "PK", "IX"));
        view.ExpandMasterRow(0, "Indexes");
        CollectionAssert.AreEqual(new[] { 20, 100, 30 }, Bars((GridView)view.GetVisibleDetailView(0), "UnusedSpace", Teal, "IndexName", "PK", "IX", "Other"));
      });
      Probe.WithTab((tab, view) => {
        view.GridControl.DataSource = new List<Index> { new Index { IndexName = "A", PagesCount = 100000, UnusedPagesCount = 10000 }, new Index { IndexName = "B", PagesCount = 2000, UnusedPagesCount = 1000 }, new Index { IndexName = "C", PagesCount = 50, UnusedPagesCount = 50 } };
        CollectionAssert.AreEqual(new[] { 10, 50, 0 }, Bars(view, "UnusedPagesCount", Teal, "IndexName", "A", "B", "C"));
      });
    });

    // Which part of the rows, then how many
    [TestMethod]
    public void TheSampledRows_AreInPercent() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseIndex Of(string name, long? rows, long? sampled) {
        DatabaseIndex index = Index(1, name);
        (index.StatsRows, index.RowsSampled) = (rows, sampled);
        return index;
      }
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(new[] { Table(1, "Orders") }, new[] { Of("All", 2000, 2000), Of("Part", 2000, 251), Of("Almost", 100000, 99999), Of("Empty", 0, 0), Of("None", null, null) });
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });

      string Told(GridView part) {
        DevExpress.XtraGrid.Columns.GridColumn column = part.Columns.Single(_ => _.Caption == "Sampled");
        return string.Join("|", new[] { "All", "Part", "Almost", "Empty", "None" }.Select(_ => part.GetRowCellDisplayText(part.LocateByValue("IndexName", _), column).Trim()));
      }
      string expected = $"100 %|{12.6:n1} %|{99.9:n1} %||";
      view.ExpandMasterRow(0, "Objects");
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      objects.ExpandMasterRow(0, "Indexes");
      Assert.AreEqual(expected, Told((GridView)objects.GetVisibleDetailView(0)));
      view.ExpandMasterRow(0, "Indexes");
      GridView indexes = (GridView)view.GetVisibleDetailView(0);
      Assert.AreEqual(expected, Told(indexes));
      Assert.AreEqual($"{251:n0}|{99999:n0}", string.Join("|", new[] { "Part", "Almost" }.Select(_ => indexes.GetRowCellDisplayText(indexes.LocateByValue("IndexName", _), "RowsSampled").Trim())));
      Application.DoEvents();
      StringAssert.Contains(string.Join("|", indexes.VisibleColumns.Select(_ => _.Caption)), "Statistics|Sampled|Rows Sampled|Steps");
    }));

    // By the rules of the application: flags before the names, the table has the worst of its indexes
    [TestMethod]
    public void TheDuplicates_HaveFlags() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabaseIndex Of(int table, string name, string keys, string included = null, string type = "NONCLUSTERED", long size = 8) {
        DatabaseIndex index = WithKeys(Index(table, name, size), keys, included);
        index.IndexType = type;
        return index;
      }
      DatabaseIndex[] indexes = {
        Of(1, "PK", "[ID]", null, "CLUSTERED"), Of(1, "A", "[Name], [Age] DESC", "[X], [Y]"), Of(1, "B", "[Name], [Age] DESC", "[Y], [X]"), Of(1, "C", "[Name]"), Of(1, "D", "[NameOther]"), Of(1, "Empty", "[ID]", null, "NONCLUSTERED", 0),
        Of(2, "E", "[A]", null, "NONCLUSTERED", 10), Of(2, "F", "[A], [B]"), Of(2, "CS", null, "[A]", "NONCLUSTERED COLUMNSTORE", 6),
        Of(3, "G", "[A]"), Of(3, "H", "[A]"), Of(4, "I", "[A]")
      };
      indexes[9].IsPartitioned = indexes[10].IsPartitioned = true;
      DatabaseIndex.FindDuplicates(indexes);
      Assert.AreEqual("PK A:DUPLICATE B:DUPLICATE C:OVERLAP D Empty E:OVERLAP F:OVERLAP CS G H I", string.Join(" ", indexes.Select(_ => _.Warning == null ? _.IndexName : $"{_.IndexName}:{_.Warning}")));
      Assert.AreEqual("[Name], [Age] DESC|[X], [Y]", $"{indexes[1].IndexColumns}|{indexes[1].IncludedColumns}", "in brackets, as in the grid of the indexes");

      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow row = Row(5, "Sales");
      row.SetObjects(new[] { Table(1, "T1", 9), Table(2, "T2", 8), Table(3, "T3", 7), Table(4, "T4", 6) }, indexes);
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      string Flags(GridView grid, string field) => string.Join("|", Enumerable.Range(0, grid.DataRowCount).Select(_ => {
        DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e = new CustomRowCellEditEventArgs(_, grid.Columns[field], null);
        Probe.Call(tab, "ShowFlag", grid, e);
        DevExpress.Utils.Svg.SvgImage icon = (e.RepositoryItem as DevExpress.XtraEditors.Repository.RepositoryItemTextEdit)?.ContextImageOptions.SvgImage;
        return icon == Icons.FlagRed ? "red" : icon == Icons.FlagYellow ? "yellow" : "";
      }));
      view.ExpandMasterRow(0);
      GridView objects = (GridView)view.GetVisibleDetailView(0);
      Assert.AreEqual("red|yellow||", Flags(objects, "ObjectName"));
      Assert.AreEqual("|||", Flags(objects, "SchemaName"), "once in a row");
      objects.ExpandMasterRow(1);
      Assert.AreEqual("yellow|yellow|", Flags((GridView)objects.GetVisibleDetailView(1), "IndexName"), "under the table too");
    }));

    [TestMethod]
    public void TheTypeOfAColumn_IsAsInTSql() {
      string Of(string name, int length = 0, int precision = 0, int scale = 0, bool isUser = false) => DatabaseColumn.TypeOf(name, isUser, length, precision, scale);
      Assert.AreEqual("INT|VARCHAR(50)|NVARCHAR(50)|NVARCHAR(MAX)|VARBINARY(MAX)|DECIMAL(18, 2)|DATETIME2(0)|Flag",
                      string.Join("|", Of("int", 4, 10), Of("varchar", 50), Of("nvarchar", 100), Of("nvarchar", -1), Of("varbinary", -1), Of("decimal", 9, 18, 2), Of("datetime2", 6, 19), Of("Flag", 1, 1, 0, true)));
    }

    // Grey above and under what an open row shows, white under the last row
    [TestMethod]
    public void AnOpenRow_StandsOut() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      GridView view = (GridView)tab.Grid.MainView;
      DatabaseRow sales = Row(5, "Sales", 256);
      sales.SetObjects(new DatabaseObject[0], new DatabaseIndex[0]);
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { sales, Row(6, "HR") });
      view.ExpandMasterRow(0);
      Application.DoEvents();

      GridViewInfo info = (GridViewInfo)view.GetViewInfo();
      GridRowInfo row = info.RowsInfo[0];
      using (Bitmap image = new Bitmap(tab.Grid.Width, tab.Grid.Height)) {
        tab.Grid.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
        string At(int y) => image.GetPixel(400, y).ToArgb().ToString("X8");
        Assert.AreEqual("FFF0F0F0|FFF0F0F0|FFFFFFFF", $"{At(row.DataBounds.Bottom + 5)}|{At(row.TotalBounds.Bottom - 5)}|{At(info.ViewRects.EmptyRows.Top + 20)}");
      }
    }));

    [TestMethod]
    public void TheObjectsThatFail_AreCountedAndTold() => Probe.OnStaThread(() => Probe.WithServer(false, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      DatabaseRow row = Row(5, "Sales");
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row });
      ((GridView)tab.Grid.MainView).ExpandMasterRow(0);
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading));
      StringAssert.StartsWith(tab.Caption, "Failed: Read objects: Sales. ");
      Assert.IsFalse(row.HasObjects, "tried again when the row is opened again");
      Assert.AreEqual(1, tab.Progress.Errors);
    })));

    [TestMethod]
    public void TheLastBackupOfEachType_IsInTheRow() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server("A"));
      DatabaseRow row = Row(5, "Sales"), none = Row(6, "New");
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row, none });
      Probe.Call(tab, "ShowBackups", new List<DatabaseBackup> {
        Backup("Sales", BackupType.Full, 3, 10), Backup("Sales", BackupType.Full, 9, 20), Backup("Sales", BackupType.Differential, 5, 30), Backup("Dropped", BackupType.Log, 7)
      });
      Assert.AreEqual("9 20|5 30|", $"{row.FullBackupDate?.Day} {row.FullBackupSize}|{row.DiffBackupDate?.Day} {row.DiffBackupSize}|{row.LogBackupDate}{row.LogBackupSize}");
      Assert.IsNull(none.FullBackupDate);

      // Two names that differ only by case are two databases
      DatabaseRow lower = Row(7, "sales");
      Probe.Call(tab, "ShowDatabases", new List<DatabaseRow> { row, lower });
      Probe.Call(tab, "ShowBackups", new List<DatabaseBackup> { Backup("Sales", BackupType.Full, 1), Backup("sales", BackupType.Full, 2) });
      Assert.AreEqual("1 2", $"{row.FullBackupDate?.Day} {lower.FullBackupDate?.Day}");
    }));

    // It only reads: closed without a question (WithWindow fails on any)
    [TestMethod]
    public void AReadingTab_IsStoppedOrClosedAtOnce() => Probe.OnStaThread(() => Probe.WithServer(true, server => Probe.WithWindow(form => {
      DatabasesView tab = form.OpenDatabases(Probe.Server(server));
      Assert.IsTrue(Press(form, Keys.F5));
      Assert.IsTrue(tab.IsReading);
      Assert.AreEqual("Stop|True|False", $"{Item(form, "buttonRefreshIndex").Caption}|{Item(form, "buttonRefreshIndex").Enabled}|{Item(form, "buttonFix").Enabled}");
      System.Threading.Thread.Sleep(SystemInformation.DoubleClickTime + 50);
      Item(form, "buttonRefreshIndex").PerformClick();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsReading), "stopped");
      Assert.AreEqual("Stopped|Refresh|True|False", $"{tab.Caption}|{Item(form, "buttonRefreshIndex").Caption}|{Item(form, "buttonRefreshIndex").Enabled}|{Item(form, "buttonFix").Enabled}");

      tab.Reload();
      Job job = Probe.Field<Job>(tab, "_job");
      Press(form, Keys.Control | Keys.W);
      Assert.IsTrue(tab.IsDisposed && job.IsStopping);
      Assert.IsTrue(Probe.WaitFor(() => Probe.Field<System.Threading.Tasks.Task>(job, "_work").IsCompleted), "and the reading ends");
    })));

    [TestMethod]
    public void OnlyWhatCanBeRead_IsLookedInto() {
      Assert.IsTrue(Row(5, "a").IsReadable);
      Assert.IsFalse(Row(5, "a", 1, "RESTORING").IsReadable);
      DatabaseRow single = Row(5, "a");
      single.UserAccess = "SINGLE_USER";
      Assert.IsFalse(single.IsReadable, "its only connection is not taken");
      DatabaseRow restricted = Row(5, "a");
      restricted.UserAccess = "RESTRICTED_USER";
      Assert.IsTrue(restricted.IsReadable, "whether it is let in is told by the access");
      DatabaseRow closed = Row(5, "a");
      closed.HasAccess = false;
      Assert.IsFalse(closed.IsReadable);
    }

    // Read after the rest
    [TestMethod]
    public void TheWholeSizesOfColumnstore_AreThoseOfTheirTables() {
      DatabaseIndex Of(int table, int id, string type, long size) => new DatabaseIndex { ObjectId = table, IndexId = id, IndexType = type, Size = size, UnusedSpace = 0, TotalSize = size };
      DatabaseObjects read = new DatabaseObjects {
        Objects = { new DatabaseObject { ObjectId = 1, StorageType = "COLUMNSTORE", Size = 70, DataSize = 60 }, new DatabaseObject { ObjectId = 2, StorageType = "B-TREE", Size = 50, DataSize = 30 },
                    new DatabaseObject { ObjectId = 3, StorageType = "HEAP", Size = 8, DataSize = 8 } },
        Indexes = { Of(1, 1, "CLUSTERED COLUMNSTORE", 60), Of(1, 2, "NONCLUSTERED", 10), Of(2, 1, "CLUSTERED", 30), Of(2, 5, "NONCLUSTERED COLUMNSTORE", 20), Of(3, 0, "HEAP", 8) }
      };
      ColumnstoreSize Size(int table, int index, long size) => new ColumnstoreSize { ObjectId = table, IndexId = index, Size = size, UnusedSpace = 1 };
      read.SetSizes(new[] { Size(1, 1, 100), Size(2, 5, 25), Size(9, 1, 1) });
      Assert.AreEqual("110 100 10 1|55 30 25 1|8 8 0 ", string.Join("|", read.Objects.Select(_ => $"{_.Size} {_.DataSize} {_.IndexSize} {_.UnusedSpace}")));
      Assert.AreEqual("100/110 10/110 30/55 25/55 8/8", string.Join(" ", read.Indexes.Select(_ => $"{_.Size}/{_.TotalSize}")));

      DatabaseRow row = Row(5, "a");
      read.Objects[2].Size = 999;
      row.SetObjects(read.Objects, read.Indexes);
      row.SortObjects();
      Assert.AreEqual("3 1 2|3.0 1.1 1.2 2.1 2.5", $"{string.Join(" ", row.Objects.Select(_ => _.ObjectId))}|{string.Join(" ", row.Indexes.Select(_ => $"{_.ObjectId}.{_.IndexId}"))}", "the biggest first again");
    }

    // However odd the names are
    [TestMethod]
    public void TheColumnsOfAnIndex_AreListed() {
      DatabaseIndex index = Index(1, "IX");
      index.SetColumns(new[] { new IndexColumn { Name = "a], [b", IsKey = true, IsDescending = true }, new IndexColumn { Name = "c DESC", IsKey = true }, new IndexColumn { Name = "d" } });
      Assert.AreEqual("[a], [b] DESC, [c DESC]|[d]", $"{index.IndexColumns}|{index.IncludedColumns}");
      index.SetColumns(new IndexColumn[0]);
      Assert.IsTrue(index.IndexColumns == null && index.IncludedColumns == null, "a heap");
    }

    [TestMethod]
    public void TheList_IsByTheVersion() {
      string Of(string version, string edition = "Developer Edition") => DatabaseReader.QueryOf(new ServerInfo("A", "RTM", "", edition, version, false));
      Assert.AreSame(DatabaseQuery.List2008, Of("10.50.4000"));
      Assert.AreSame(DatabaseQuery.List2008, Of("11.0.7001"));
      Assert.AreSame(DatabaseQuery.List2014, Of("12.0.2000"));
      Assert.AreSame(DatabaseQuery.List2014, Of("17.0.1000"));
      Assert.AreSame(DatabaseQuery.ListAzure, Of("12.0.2000", "SQL Azure"));
      Assert.IsFalse(DatabaseQuery.List2008.Contains("delayed_durability_desc"));
      Assert.IsFalse(DatabaseQuery.ListAzure.Contains("master_files"));

      string Objects(string version, int compatibility = 100) => DatabaseQuery.ObjectsOf(new ServerInfo("A", "RTM", "", "Developer Edition", version, false), 10, compatibility);
      bool HasStats(string version, int compatibility = 100) => Objects(version, compatibility).Contains("dm_db_stats_properties");
      Assert.IsFalse(HasStats("10.50.6000", 80), "it does not let a function be applied to every row");
      Assert.AreEqual("False False True True", $"{HasStats("10.0.6000")} {HasStats("11.0.2100")} {HasStats("10.50.4000")} {HasStats("16.0.1000")}", "came with service packs");
      Assert.AreEqual("False True", $"{Objects("15.0.2000").Contains("column_store_order_ordinal")} {Objects("16.0.1000").Contains("column_store_order_ordinal")}");
      foreach (string query in new[] { DatabaseQuery.List2008, Objects("10.0.6000") })
        Assert.IsFalse(query.Contains("IIF(") || query.Contains("CONCAT("), "not in SQL Server 2008");
    }

    [TestMethod]
    public void AnObject_IsUnused_OnlyWhenThatIsKnown() {
      bool Of(long? size, long? seeks, long? updates, bool isKnown = true) =>
        new DatabaseObject { Size = size, TotalSeeks = seeks, TotalUpdates = updates, IsUsageKnown = isKnown }.IsUnused;
      Assert.IsTrue(Of(8, null, null), "no trace of it");
      Assert.IsTrue(Of(8, 0, 0));
      Assert.IsFalse(Of(8, 1, 0));
      Assert.IsFalse(Of(8, 0, 1), "written to");
      Assert.IsFalse(Of(null, null, null) || Of(0, null, null), "nothing of it on the disk");
      Assert.IsFalse(Of(8, null, null, false), "no right to see the usage");
    }

    [TestMethod]
    public void TheGrowthOfAFile_IsInWords() {
      string Of(int growth, bool isPercent, int max) {
        DatabaseFile file = new DatabaseFile { GrowthValue = growth, IsPercentGrowth = isPercent, MaxPages = max };
        return $"{file.Growth}, {file.MaxSize}";
      }
      Assert.AreEqual("10 %, Unlimited", Of(10, true, -1));
      Assert.AreEqual("64 MB, 2 TB", Of(8192, false, 268435456));
      Assert.AreEqual("None, No growth", Of(0, false, 0));
    }

  }

}
