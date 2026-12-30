using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.UI {

  // The Overview: what every tab does, the recent connections
  [TestClass]
  public class OverviewTests {

    [TestInitialize]
    public void Reset() {
      Probe.ResetSettings();
      Settings.Hosts.Clear();
    }

    private static OverviewPage Page(MainBox form) => Probe.Field<OverviewPage>(form, "overview");

    private static string Cell(MainBox form, int row, string field) => Probe.Field<GridView>(Page(form), "view").GetRowCellDisplayText(row, field)?.Trim();

    [TestMethod]
    public void ARowPerTab_FollowsItsWork() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      ServerView first = form.Open(Probe.Server("A")), second = form.Open(Probe.Server("B"));
      Strip(form).SelectedPage = Strip(form).Pages[0];
      Assert.AreEqual("A Idle|B Idle", $"{Cell(form, 0, "Server")} {first.State}|{Cell(form, 1, "Server")} {second.State}");

      second.Host.Databases = new List<string> { "Sales", "HR" };
      Assert.IsTrue(Probe.WaitFor(() => Cell(form, 1, "Databases") == "Sales, HR"), "those chosen, by their names");

      // What a job tells while it runs
      typeof(ServerView).GetField("_job", Any).SetValue(second, new Job(second.Host, new Options()) { Caption = "db | dbo.T" });
      typeof(ServerView).GetProperty("State").SetValue(second, ServerViewState.Scanning);
      ProgressStatus ps = new ProgressStatus { Databases = 2, DatabasesDone = 1, Database = "db", Indexes = 50, IndexesTotal = 100, IndexesSize = 128 };
      typeof(ServerView).GetField("_ps", Any).SetValue(second, ps);
      Assert.IsTrue(Probe.WaitFor(() => second.Status == "Scanning db"), "shown without a click");
      Assert.AreEqual("75|db | dbo.T|50 / 100|1,024 KB|0 KB", $"{Cell(form, 1, "Percent")}|{Cell(form, 1, "Operation")}|{Cell(form, 1, "Indexes")}|{Cell(form, 1, "PagesCount")}|{Cell(form, 1, "PagesCountBefore")}");
      Assert.AreEqual("", Cell(form, 0, "Percent"), "an idle one has no progress");

      // Blocked on the server
      Job job = Probe.Field<Job>(second, "_job");
      job.Watch(new System.Data.SqlClient.SqlCommand());
      job.Tell(new SessionState { SessionId = 61, Query = "ALTER", WaitsSinceUtc = DateTime.UtcNow.AddSeconds(-65.5), BlockedBy = 60, BlockingQuery = "INSERT" });
      Assert.IsTrue(Probe.WaitFor(() => Cell(form, 1, "BlockedBy") == "60 - 00:01:05"));
      Assert.AreEqual("|", $"{Cell(form, 0, "BlockedBy")}|{Cell(form, 1, "Blocks")}");
      job.Tell(new SessionState { SessionId = 61, Query = "ALTER", Blocks = 3, BlockedSession = 70, BlockedSinceUtc = DateTime.UtcNow.AddSeconds(-5.5) });
      Assert.IsTrue(Probe.WaitFor(() => Cell(form, 1, "Blocks") == "3 - 00:00:05"), "others wait for it");
      Assert.AreEqual("", Cell(form, 1, "BlockedBy"));

      // The index it is at, with the time and the size
      job.Begin(new Index { DatabaseName = "db", SchemaName = "dbo", ObjectName = "T", IndexName = "IX", PagesCount = 256 });
      Assert.IsTrue(Probe.WaitFor(() => Cell(form, 1, "Operation") == "[db].[dbo].[T].[IX]"));
      Assert.AreEqual("2 MB|", $"{Cell(form, 1, "CurrentSize")}|{Cell(form, 0, "CurrentSize")}");

      // Another tab works with the table of its next index
      typeof(ServerView).GetProperty("State").SetValue(second, ServerViewState.Fixing);
      job.IsWaiting = true;
      Probe.Call(second, "Tell");
      Assert.IsTrue(Probe.WaitFor(() => second.Status == "Waiting"));
      Assert.AreSame(Icons.Duration, Strip(form).Pages[2].ImageOptions.SvgImage);
      job.IsWaiting = false;
      Assert.IsTrue(Probe.WaitFor(() => second.Status == "Fixing"));

      typeof(ServerView).GetField("_job", Any).SetValue(second, null);
      ps.Database = null;
      typeof(ServerView).GetProperty("State").SetValue(second, ServerViewState.Done);
      Probe.Call(second, "Tell");
      TabFormPage page = Strip(form).Pages[2];
      Assert.IsTrue(page.ImageOptions.SvgImage == Icons.CheckmarkGreen && page.ImageOptions.Image == null, "the state is on the tab");
      typeof(ServerView).GetProperty("State").SetValue(second, ServerViewState.Failed);
      Probe.Call(second, "Tell");
      Assert.AreSame(Icons.StatusInvalidOutline, page.ImageOptions.SvgImage);
      typeof(ServerView).GetProperty("State").SetValue(second, ServerViewState.Stopped);
      Probe.Call(second, "Tell");
      Assert.AreSame(Icons.StopOutline, page.ImageOptions.SvgImage);

      GridView view = Probe.Field<GridView>(Page(form), "view");
      view.FocusedRowHandle = 1;
      Probe.Call(Page(form), "OnGridKeyDown", null, new KeyEventArgs(Keys.Enter));
      Assert.AreEqual("B", Strip(form).SelectedPage.Text, "Enter shows the tab");
      Strip(form).SelectedPage = Strip(form).Pages[0];
      Probe.Call(Page(form), "OnGridKeyDown", null, new KeyEventArgs(Keys.Delete));
      Assert.IsFalse(second.IsDisposed || first.IsDisposed, "Delete closes nothing");
      Assert.AreEqual(2, view.DataRowCount);
    }));

    // Pressed and let go of on the same command; the second click of a double one is for nothing
    [TestMethod]
    public void ACommand_IsClickedInItsRow() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      ServerView tab = form.Open(Probe.Server("A"));
      tab.Grid.DataSource = new List<Index> { new Index() };
      Strip(form).SelectedPage = Strip(form).Pages[0];
      typeof(ServerView).GetProperty("State").SetValue(tab, ServerViewState.Paused);
      Application.DoEvents();

      GridView view = Probe.Field<GridView>(Page(form), "view");
      System.Drawing.Rectangle cell = ((DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo)view.GetViewInfo()).GetGridCellInfo(0, view.Columns.ColumnByName("Commands")).Bounds;
      void Mouse(string handler, int command, int clicks = 1) {
        System.Drawing.Rectangle place = GridMethod.IconPlace(cell, command, 2);
        Probe.Call(Page(form), handler, null, new MouseEventArgs(MouseButtons.Left, clicks, place.X + 8, place.Y + 8, 0));
      }

      Mouse("OnGridMouseDown", 0);
      Mouse("OnGridMouseUp", 1);
      Mouse("OnGridMouseDown", 1, 2);
      Mouse("OnGridMouseUp", 1);
      Assert.IsTrue(tab.IsPaused);
      Mouse("OnGridMouseDown", 1);
      Mouse("OnGridMouseUp", 1);
      Assert.AreEqual(ServerViewState.Stopped, tab.State);
      Assert.AreEqual("", string.Join("|", tab.Commands.Select(_ => _.Name)));
    }));

    private const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
    private static TabFormControl Strip(MainBox form) => Probe.Field<TabFormControl>(form, "tabs");

    [TestMethod]
    public void TheRecentConnections_AreThoseOfTheDialog() => Probe.OnStaThread(() => {
      Settings.Hosts.AddRange(new[] { Probe.Server("A"), Probe.Server("B"), new RecentHost { Server = "LOCAL" } });
      Probe.WithWindow(form => {
        ListBoxControl list = Probe.Field<ListBoxControl>(Page(form), "_recentList");
        string Listed() => string.Join("|", list.Items.Cast<RecentEntry>().Select(_ => _.Host.Server + (_.IsDatabases ? "*" : null)));
        Assert.AreEqual("A|B", Listed(), "without the instances never connected to");

        ServerView open = form.Open(Probe.Server("A"));
        Strip(form).SelectedPage = Strip(form).Pages[0];
        Probe.Call(form, "OpenRecent", list.Items[0]);
        Assert.AreEqual(2, Strip(form).Pages.Count, "one that is open is shown");
        Assert.AreEqual("A", Strip(form).SelectedPage.Text);

        list.SelectedIndex = 1;
        Probe.Call(Page(form), "OnRecentKeyDown", null, new KeyEventArgs(Keys.Delete));
        Assert.AreEqual("A", Listed());
        Assert.AreEqual("A|LOCAL", string.Join("|", Settings.Hosts.Select(_ => _.Server)));

        form.Ask = (text, yes, no) => true;
        Probe.Call(Page(form), "OnRecentClearClick", null, EventArgs.Empty);
        Assert.IsTrue(list.ItemCount == 0 && !list.Visible && Probe.Field<LabelControl>(Page(form), "_recentEmpty").Visible);
      });
    });

    // A server opened for both has two lines, each with its own time and icon; one is removed without the other
    [TestMethod]
    public void TheRecentConnections_AreOfBothKinds() => Probe.OnStaThread(() => {
      DateTime day = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
      RecentHost both = Probe.Server("A"), looked = Probe.Server("B"), old = Probe.Server("C");
      (both.ConnectedUtc, both.ExploredUtc, looked.ExploredUtc) = (day, day.AddDays(2), day.AddDays(1));
      UserSettings settings = new UserSettings();
      HostStore.Save(settings, new[] { both, looked, old });
      Assert.AreEqual("A 1 3|B  2|C  ", string.Join("|", HostStore.Load(settings).Select(_ => $"{_.Server} {_.ConnectedUtc?.Day} {_.ExploredUtc?.Day}")), "kept");

      Settings.Hosts.AddRange(new[] { both, looked, old });
      Probe.WithWindow(form => {
        ListBoxControl list = Probe.Field<ListBoxControl>(Page(form), "_recentList");
        string Listed() => string.Join("|", list.Items.Cast<RecentEntry>().Select(_ => _.Host.Server + (_.IsDatabases ? "*" : null)));
        Assert.AreEqual("A*|B*|A|C", Listed(), "the newest first");

        DatabasesView databases = form.OpenDatabases(both);
        Probe.Call(form, "OpenRecent", list.Items[0]);
        Assert.AreSame(databases, Strip(form).SelectedPage.Tag, "one that is open is shown");
        Strip(form).SelectedPage = Strip(form).Pages[0];
        Assert.AreEqual("True False", $"{Probe.Call(Page(form), "IsOpen", list.Items[0])} {Probe.Call(Page(form), "IsOpen", list.Items[2])}", "of its kind");

        Probe.Call(form, "ForgetRecent", list.Items[0]);
        Assert.AreEqual("B*|A|C", Listed());
        Probe.Call(form, "ForgetRecent", list.Items[0]);
        Assert.AreEqual("A|C", Listed());
        Assert.AreEqual("A|C", string.Join("|", Settings.Hosts.Select(_ => _.Server)), "the other server is gone with its last line");

        Settings.AddRecentHost(new RecentHost { Server = "a", IsUserConnection = true, ExploredUtc = day.AddDays(5) });
        Assert.AreEqual(day, Settings.Hosts[0].ConnectedUtc, "connected to again, the other line stays");
      });
    });

    // Three buttons there, with their keys; the settings and the log of the window work on the Overview too
    [TestMethod]
    public void TheStartPanel_ConnectsAndOpensTheSettings() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      GridView view = Probe.Field<GridView>(Page(form), "view");
      foreach ((string column, string label) in new[] { ("Databases", "labelDatabases"), ("Indexes", "labelIndexes"), ("PagesCount", "labelIndexesSize"), ("SavedSpace", "labelSavedSpace"), ("Errors", "labelErrors"), ("Elapsed", "labelElapsedTime") })
        Assert.AreSame(Probe.Field<BarItem>(form, label).ImageOptions.SvgImage, view.Columns.ColumnByName(column).ImageOptions.SvgImage, column);
      Assert.AreEqual("Commands|Percent", string.Join("|", view.Columns.Where(_ => _.ImageOptions.SvgImage == null).Select(_ => _.Name)), "the others have an icon");
      string status = string.Join("|", Probe.Field<Bar>(form, "statusBar").ItemLinks.Cast<BarItemLink>().Select(_ => _.Item.Name));
      StringAssert.Contains(status, "buttonAutoScroll|buttonLog|labelInfo", "the log's icon is by its last message");
      Assert.AreEqual("Index Manager|for SQL Server", $"{Probe.Field<LabelControl>(Page(form), "_logoTitle").Text}|{Probe.Field<LabelControl>(Page(form), "_logoSubtitle").Text}");
      Assert.AreEqual("Connect to server... F2|Explore databases... F3|Settings... F12", string.Join("|", Probe.AllControls(Page(form)).OfType<SimpleButton>().OrderBy(_ => _.Top).Select(_ => $"{_.Text} {_.Tag}")));
      SimpleButton settings = Probe.Field<SimpleButton>(Page(form), "_settingsButton");
      Assert.AreSame(Probe.Field<BarItem>(form, "buttonOptions").ImageOptions.SvgImage, settings.ImageOptions.SvgImage, "the same gear");
      Assert.IsTrue(Probe.Field<BarItem>(form, "buttonOptions").Enabled && Probe.Field<BarItem>(form, "buttonLog").Enabled);
    }));

  }

}
