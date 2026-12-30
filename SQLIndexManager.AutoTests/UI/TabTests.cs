using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using DevExpress.Utils.Menu;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.UI {

  // The tabs: opened, gone through, closed; one that works is closed only when the user says so
  // "Work" is a scan or a fix on a server of this computer that takes the connection and never answers, until it is stopped
  [TestClass]
  public class TabTests {

    [TestInitialize]
    public void Reset() => Probe.ResetSettings();

    private static TabFormControl Strip(MainBox form) => Probe.Field<TabFormControl>(form, "tabs");
    private static string[] Titles(MainBox form) => Strip(form).Pages.Cast<TabFormPage>().Select(_ => _.Text).ToArray();
    private static string Shown(MainBox form) => Strip(form).SelectedPage.Text;
    private static TabFormPage Page(MainBox form, ServerView tab) => Strip(form).Pages.Cast<TabFormPage>().Single(_ => _.Tag == tab);
    private static bool Press(MainBox form, Keys keys) => (bool)Probe.Call(form, "ProcessCmdKey", new Message(), keys);

    private static DXPopupMenu Menu(MainBox form, ServerView tab) {
      DXPopupMenu menu = new DXPopupMenu();
      Probe.Call(form, "AddTabItems", menu, Page(form, tab));
      return menu;
    }

    private static void Click(DXPopupMenu menu, string caption) => menu.Items.Cast<DXMenuItem>().Single(_ => _.Caption == caption).GenerateClickEvent();

    // Runs the test with a server that never answers, or hangs up at once
    private static void WithSilentServer(Action<Func<RecentHost>> test, bool silent = true) => Probe.WithServer(silent, server => test(() => Probe.Server(server)));

    [TestMethod]
    public void AConnection_IsATab_TheOverviewIsFirst() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      Assert.AreEqual("Overview", string.Join("|", Titles(form)), "the start");
      form.Open(Probe.Server("A"));
      form.Open(Probe.Server("B"));
      form.Open(Probe.Server("A"));
      Assert.AreEqual("Overview|A|B|A (2)", string.Join("|", Titles(form)));
      Assert.AreEqual("A (2)", Shown(form), "a new one is shown");
      Assert.AreEqual("A - SQL Index Manager", form.Title);

      Press(form, Keys.Control | Keys.Tab);
      Assert.AreEqual("Overview", Shown(form), "past the end");
      Press(form, Keys.Control | Keys.Shift | Keys.Space);
      Press(form, Keys.Control | Keys.Shift | Keys.Tab);
      Assert.AreEqual("B", Shown(form), "back");
      Assert.IsTrue(Press(form, Keys.Control | Keys.Q));
      Assert.AreEqual("Overview", Shown(form), "Ctrl+Q from any tab");
      Press(form, Keys.Control | Keys.Q);
      Assert.AreEqual("Overview", Shown(form), "it stays there");

      // Dragged before the Overview
      TabFormPage overview = Strip(form).Pages[0];
      Strip(form).Pages.Remove(overview);
      Strip(form).Pages.Insert(2, overview);
      Assert.IsTrue(Probe.WaitFor(() => Titles(form)[0] == "Overview"), "it goes back to its place");
    }));

    [TestMethod]
    public void TheWaysToClose() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      ServerView[] tabs = "ABCDEF".Select(_ => form.Open(Probe.Server(_.ToString()))).ToArray();
      string Left() => string.Concat(Titles(form).Skip(1));

      Press(form, Keys.Control | Keys.W);
      Assert.AreEqual("ABCDE", Left(), "Ctrl+W closes the one shown");
      Click(Menu(form, tabs[1]), "Close Tabs to Left");
      Assert.AreEqual("BCDE", Left());
      Click(Menu(form, tabs[3]), "Close Tabs to Right");
      Assert.AreEqual("BCD", Left());
      Click(Menu(form, tabs[2]), "Close Other Tabs");
      Assert.AreEqual("C", Left());
      Assert.AreEqual("C", Shown(form), "the one that stays is shown");
      Click(Menu(form, tabs[2]), "Close");
      Assert.AreEqual("", Left());

      Press(form, Keys.Control | Keys.W);
      Strip(form).ClosePage(Strip(form).Pages[0]);
      Assert.AreEqual("Overview", string.Join("|", Titles(form)), "never closed");

      form.Open(Probe.Server("A"));
      Click(Menu(form, form.Open(Probe.Server("B"))), "Close All Tabs");
      Assert.AreEqual("Overview", string.Join("|", Titles(form)));
    }));

    [TestMethod]
    public void AClosedTab_LeavesNothing() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      AssertGone(OpenAndClose(form));

      // Seen on the Overview, closed while another tab is shown: the Overview does not hold it either
      ServerView other = form.Open(Probe.Server("B"));
      AssertGone(OpenAndClose(form, () => {
        Strip(form).SelectedPage = Strip(form).Pages[0];
        Application.DoEvents();
        Strip(form).SelectedPage = Page(form, other);
      }));
      Assert.AreEqual("B", Shown(form));
    }));

    private static void AssertGone(WeakReference tab) {
      for (int i = 0; i < 20 && tab.IsAlive; i++) {
        Application.DoEvents();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Thread.Sleep(20);
      }
      Assert.IsFalse(tab.IsAlive, "its view is let go of");
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndClose(MainBox form, Action before = null) {
      ServerView tab = form.Open(Probe.Server("A"));
      Probe.Field<GridView>(tab, "view").GridControl.DataSource = new List<Index> { new Index() };
      Application.DoEvents();
      before?.Invoke();
      Strip(form).ClosePage(Page(form, tab));
      Assert.IsTrue(tab.IsDisposed);
      return new WeakReference(tab);
    }

    // SKIP is nothing to do: it is neither fixed nor in the script
    [TestMethod]
    public void OnlyWhatIsNotSkipped_IsFixed() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      Index Ix(string name, IndexOp op) => new Index { DatabaseName = "db", SchemaName = "dbo", ObjectName = "T", IndexName = name, IndexType = IndexType.NONCLUSTERED, FixType = op, IsSelected = true };
      Index skipped = Ix("SKIPPED", IndexOp.SKIP);
      tab.Grid.DataSource = new List<Index> { skipped };
      Assert.IsFalse(tab.CanFix);
      tab.Grid.DataSource = new List<Index> { skipped, Ix("DONE", IndexOp.DISABLE_INDEX) };
      Assert.IsTrue(tab.CanFix);
      string script = (string)Probe.Call(tab, "GetFixChanges");
      Assert.IsTrue(script.Contains("[DONE]") && !script.Contains("SKIPPED"), script);
    }));

    [TestMethod]
    public void AnEmptyCell_IsNotCopied() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      tab.Grid.DataSource = new List<Index> { new Index { DatabaseName = "db", IncludedColumns = "" } };
      view.FocusedRowHandle = 0;
      Probe.Call(tab, "CopyValue", view.Columns["IncludedColumns"]);
      Probe.Call(tab, "CopyValue", view.Columns["ObjectName"]);
    }));

    [TestMethod]
    public void TheUsersSort_IsBackAfterAFix() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      string Sort() => string.Join(" ", view.SortInfo.Cast<DevExpress.XtraGrid.Columns.GridColumnSortInfo>().Select(_ => _.Column.FieldName));
      view.SortInfo.Clear();
      view.Columns["RowsCount"].SortOrder = DevExpress.Data.ColumnSortOrder.Descending;
      Probe.Call(tab, "SaveSortRules");
      Assert.AreEqual("", Sort());
      Probe.Call(tab, "RestoreSortRules");
      Assert.AreEqual("RowsCount", Sort());

      Probe.Call(tab, "SaveSortRules");
      view.Columns["PagesCount"].SortOrder = DevExpress.Data.ColumnSortOrder.Descending;
      Probe.Call(tab, "RestoreSortRules");
      Assert.AreEqual("PagesCount", Sort(), "sorted by hand since");
      Probe.Call(tab, "SaveSortRules");
      Probe.Call(tab, "RestoreSortRules");
      Assert.AreEqual("PagesCount", Sort(), "the one before is forgotten");
    }));

    [TestMethod]
    public void ClosingAWorkingTab_AsksFirst() => Probe.OnStaThread(() => WithSilentServer(host => Probe.WithWindow(form => {
      List<string> asked = new List<string>();
      bool stop = false;
      form.Ask = (text, yes, no) => {
        asked.Add($"{yes}/{no}: {text}");
        return stop;
      };

      ServerView idle = form.Open(Probe.Server("IDLE")), tab = form.Open(host());
      tab.Scan();
      Assert.IsTrue(tab.IsWorking && tab.Status == "Scanning");
      Strip(form).ClosePage(Page(form, tab)); // As the cross does
      Assert.IsTrue(Probe.WaitFor(() => asked.Count == 1));
      StringAssert.StartsWith(asked[0], "Stop and close/Keep working: Work is in progress.");
      StringAssert.Contains(asked[0], $"{tab.Host.Server}: Scanning");
      Assert.IsTrue(tab.IsWorking && !tab.IsStopping && !tab.IsDisposed, "kept working");

      Click(Menu(form, tab), "Close All Tabs");
      Assert.IsTrue(idle.IsDisposed, "the idle one is closed without a question");
      Assert.AreEqual(2, asked.Count, "asked once for the others");
      Assert.IsFalse(tab.IsStopping);

      stop = true;
      Press(form, Keys.Control | Keys.W);
      Assert.IsTrue(tab.IsStopping && !tab.IsDisposed, "it is closed when its work has ended");
      Assert.AreEqual("Stopping...", tab.Status);
      Assert.IsTrue(Probe.WaitFor(() => tab.IsDisposed), "and it ends");
      Assert.AreEqual("Overview", string.Join("|", Titles(form)));
      Assert.AreEqual(3, asked.Count);
    })));

    [TestMethod]
    public void ATabBeingStopped_CanBeLeft() => Probe.OnStaThread(() => WithSilentServer(host => Probe.WithWindow(form => {
      List<string> asked = new List<string>();
      form.Ask = (text, yes, no) => { asked.Add(yes); return true; };
      ServerView tab = form.Open(host());
      tab.Scan();
      Press(form, Keys.Control | Keys.W);
      Assert.IsFalse(tab.IsDisposed);
      Press(form, Keys.Control | Keys.W);
      Assert.IsTrue(tab.IsDisposed, "closed without waiting for the server");
      Assert.AreEqual("Stop and close|Close now", string.Join("|", asked));
    })));

    [TestMethod]
    public void ClosingTheWindow_AsksAboutTheWork() => Probe.OnStaThread(() => WithSilentServer(host => {
      using (MainBox form = new MainBox()) {
        int asked = 0;
        bool stop = false;
        form.Ask = (text, yes, no) => { asked++; return stop; };
        form.Show();
        ServerView[] tabs = { form.Open(host()), form.Open(host()) };
        foreach (ServerView tab in tabs) tab.Scan();

        form.Close();
        Assert.IsTrue(form.Visible && asked == 1 && tabs.All(_ => _.IsWorking && !_.IsStopping), "it goes on");

        stop = true;
        form.Close();
        Assert.IsTrue(form.Visible && tabs.All(_ => _.IsStopping), "waits for the work to end");
        Assert.IsTrue(Probe.WaitFor(() => form.IsDisposed || !form.Visible), "and closes by itself");
        Assert.AreEqual(2, asked, "asked once for both");
        Assert.IsTrue(tabs.All(_ => _.IsDisposed));
      }
    }));

    [TestMethod]
    public void TheQuestion_HasItsAnswersOnTheButtons() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      string buttons = null;
      using (System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 20 }) {
        timer.Tick += (s, e) => {
          Form box = Application.OpenForms.Cast<Form>().FirstOrDefault(_ => _ is XtraMessageBoxForm);
          if (box == null) return;
          timer.Stop();
          SimpleButton[] all = Probe.AllControls(box).OfType<SimpleButton>().OrderBy(_ => _.Left).ToArray();
          buttons = string.Join("|", all.Select(_ => _.Text));
          all.Last().PerformClick();
        };
        timer.Start();
        Assert.IsFalse(Dialogs.Ask(form, "?", "Stop and close", "Keep working"));
      }
      Assert.AreEqual("Stop and close|Keep working", buttons);
    }));

    private static List<Index> Indexes(params string[] names) => names.Select(_ => new Index { ObjectName = _, DatabaseName = "", SchemaName = "", IndexName = "", IndexColumns = "", IncludedColumns = "" }).ToList();

    private static int Rows(ServerView tab) => ((GridView)tab.Grid.MainView).DataRowCount;

    private static void Search(MainBox form, string text) {
      Probe.Field<DevExpress.XtraEditors.Repository.RepositoryItemSearchControl>(form, "boxSearchControl").FindDelay = 1; // Not waited for
      Press(form, Keys.Control | Keys.F);
      BaseEdit editor = Probe.Field<BarManager>(form, "barManager").ActiveEditor;
      Assert.IsInstanceOfType(editor, typeof(SearchControl), "Ctrl+F goes to the box");
      editor.Text = text;
    }

    // The box searches the tab shown, each tab keeps its own search
    [TestMethod]
    public void TheSearch_IsOfTheTabShown() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      ServerView a = form.Open(Probe.Server("A")), b = form.Open(Probe.Server("B"));
      a.Grid.DataSource = Indexes("Orders", "Customers", "Items");
      b.Grid.DataSource = Indexes("Orders", "Orders2", "Items");
      BarEditItem box = Probe.Field<BarEditItem>(form, "boxSearch");

      Search(form, "orders");
      Assert.IsTrue(Probe.WaitFor(() => Rows(b) == 2));
      Assert.AreEqual(3, Rows(a), "the other tab is not touched");

      Strip(form).SelectedPage = Page(form, a);
      Assert.AreEqual("", box.EditValue);
      Search(form, "items");
      Assert.IsTrue(Probe.WaitFor(() => Rows(a) == 1));

      Strip(form).SelectedPage = Page(form, b);
      Assert.AreEqual("orders 2", $"{box.EditValue} {Rows(b)}", "its search is back");
      Search(form, "");
      Assert.IsTrue(Probe.WaitFor(() => Rows(b) == 3));

      OverviewPage overview = Probe.Field<OverviewPage>(form, "overview");
      Strip(form).SelectedPage = Strip(form).Pages[0];
      Search(form, "nothing");
      Assert.IsTrue(Probe.WaitFor(() => ((GridView)overview.Grid.MainView).DataRowCount == 0), "the Overview is searched too");
      Strip(form).SelectedPage = Page(form, a);
      Assert.AreEqual("items 1", $"{box.EditValue} {Rows(a)}");
    }));

    // All the indexes of a fix are seen, whatever was searched for before: in the tab shown and in one that is not
    [TestMethod]
    public void AFix_ClearsTheSearch() => Probe.OnStaThread(() => WithSilentServer(host => Probe.WithWindow(form => {
      BarEditItem box = Probe.Field<BarEditItem>(form, "boxSearch");
      foreach (bool isShown in new[] { true, false }) {
        ServerView tab = form.Open(host());
        List<Index> indexes = Indexes("Orders", "Customers", "Items");
        indexes[0].IsSelected = indexes[1].IsSelected = true;
        tab.Grid.DataSource = indexes;
        Search(form, "customers");
        Assert.IsTrue(Probe.WaitFor(() => Rows(tab) == 1));
        if (!isShown) Strip(form).SelectedPage = Strip(form).Pages[0];

        tab.Fix();
        Strip(form).SelectedPage = Page(form, tab);
        Application.DoEvents();
        Assert.AreEqual(" 2", $"{box.EditValue} {Rows(tab)}");
        _ = tab.Stop();
        Assert.IsTrue(Probe.WaitFor(() => !tab.IsWorking));
        Assert.AreEqual(2, Rows(tab), "the search does not come back");
      }
    })));

    // The buttons of the title row are of the tab shown
    [TestMethod]
    public void TheButtons_AreOfTheTabShown() => Probe.OnStaThread(() => WithSilentServer(host => Probe.WithWindow(form => {
      form.Ask = (text, yes, no) => true;
      BarItem Item(string name) => Probe.Field<BarItem>(form, name);
      string Buttons() => string.Concat(new[] { "buttonDatabases", "buttonRefreshIndex", "buttonFix" }.Select(_ => Item(_).Enabled ? '1' : '0'))
                        + (Item("buttonRefreshIndex").ImageOptions.SvgImage == Icons.StopOutline ? " stop" : " refresh");

      bool IsDrawnEnabled(string name) {
        bool? enabled = null;
        Strip(form).ViewInfo.LinkInfoProvider.ForEachLinkInfo(_ => {
          if (_.Link.Item == Item(name)) enabled = (_.LinkState & DevExpress.XtraBars.ViewInfo.BarLinkState.Disabled) == 0;
        });
        return enabled.Value;
      }

      Assert.AreEqual("000 refresh", Buttons(), "the Overview");
      Assert.IsTrue(Item("buttonNewConnection").Enabled && Item("buttonOptions").Enabled);

      ServerView idle = form.Open(Probe.Server("IDLE"));
      Assert.AreEqual("110 refresh", Buttons(), "nothing to fix yet");
      idle.Grid.DataSource = Indexes("T", "U");
      ((GridView)idle.Grid.MainView).SelectRow(0);
      Assert.AreEqual("111 refresh", Buttons(), "an index is chosen");
      Assert.IsTrue(IsDrawnEnabled("buttonFix"), "and it is seen at once, without going to another tab");
      ((GridView)idle.Grid.MainView).ClearSelection();
      Assert.IsFalse(Item("buttonFix").Enabled || IsDrawnEnabled("buttonFix"));
      ((GridView)idle.Grid.MainView).SelectRow(0);

      ServerView working = form.Open(host());
      Item("buttonRefreshIndex").PerformClick();
      Assert.IsTrue(working.IsWorking && !idle.IsWorking, "a click is for the tab shown");
      Assert.AreEqual("010 stop", Buttons(), "Refresh is Stop while the tab works");
      PopupMenu scripts = Probe.Field<PopupMenu>(form, "popupFix");
      scripts.ShowPopup(System.Drawing.Point.Empty);
      Assert.IsFalse(scripts.Visible, "no scripts of what is being read");
      Item("buttonRefreshIndex").PerformClick();
      Assert.IsFalse(working.IsStopping, "the second click of a double one does not stop what the first began");
      Strip(form).SelectedPage = Page(form, idle);
      Assert.AreEqual("111 refresh", Buttons(), "the idle tab is not held by the other one");

      Strip(form).SelectedPage = Page(form, working);
      Item("buttonRefreshIndex").PerformClick();
      Assert.AreEqual("000 stop", Buttons(), "being stopped");
      Assert.IsTrue(Probe.WaitFor(() => Buttons() == "110 refresh"), "and it can be scanned again");
    })));

    // While a fix runs, not only when it has ended: the bars of all the columns, of the rows before too
    [TestMethod]
    public void TheBars_FollowTheFix() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      List<Index> indexes = Indexes("A", "B", "C");
      tab.Grid.DataSource = indexes;
      foreach (string field in new[] { "PagesCountBefore", "Duration" }) {
        view.Columns[field].Visible = true;
        view.Columns[field].VisibleIndex = 0;
      }
      typeof(ServerView).GetField("_job", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(tab, new Job(tab.Host, new Options()));
      typeof(ServerView).GetProperty("State").SetValue(tab, ServerViewState.Fixing);

      // How much of a cell is coloured
      int Bar(int row, string field) {
        System.Drawing.Rectangle cell = ((DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo)view.GetViewInfo()).GetGridCellInfo(row, view.Columns[field]).Bounds;
        using (System.Drawing.Bitmap picture = new System.Drawing.Bitmap(tab.Grid.Width, tab.Grid.Height)) {
          tab.Grid.DrawToBitmap(picture, tab.Grid.ClientRectangle);
          return Enumerable.Range(cell.X + 2, cell.Width - 4).Count(_ => { System.Drawing.Color c = picture.GetPixel(_, cell.Y + 3); return Math.Abs(c.R - c.G) + Math.Abs(c.G - c.B) > 20; });
        }
      }
      void Done(int row, long value) {
        indexes[row].Duration = indexes[row].PagesCountBefore = value;
        object progress = new FixProgress { Position = row, Status = tab.Progress };
        typeof(ServerView).GetMethod("ShowProgress", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, null, new[] { typeof(FixProgress) }, null).Invoke(tab, new[] { progress });
      }

      Done(0, 10);
      Done(1, 1000);
      foreach (string field in new[] { "Duration", "PagesCountBefore" })
        Assert.IsTrue(Probe.WaitFor(() => Bar(1, field) > 30), $"{field}: the longest");
      int before = Bar(1, "Duration");
      Done(2, 4000);
      Assert.IsTrue(Probe.WaitFor(() => Bar(2, "Duration") >= before && Bar(1, "Duration") < before / 2), "a longer one makes the others shorter");
      typeof(ServerView).GetField("_job", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(tab, null);
    }));

    // Paused, a fix waits to go on with the first index not done; the commands are those of the Overview's first column too
    [TestMethod]
    public void AFix_CanBePaused() => Probe.OnStaThread(() => WithSilentServer(host => Probe.WithWindow(form => {
      string Commands(ServerView view) => string.Join("|", view.Commands.Select(_ => _.Name));
      BarItem fix = Probe.Field<BarItem>(form, "buttonFix");

      ServerView tab = form.Open(host());
      Assert.AreEqual("", Commands(tab), "nothing to fix");
      List<Index> indexes = Indexes("T", "U");
      foreach (Index index in indexes) index.IsSelected = true;
      tab.Grid.DataSource = indexes;
      Assert.AreEqual("Fix", Commands(tab));

      tab.Fix();
      Assert.AreEqual("Pause|Stop", Commands(tab));
      Click(Menu(form, tab), "Pause");
      Assert.AreEqual("Pausing...", tab.Status);
      Assert.AreEqual("", Commands(tab), "until it has stopped");
      Assert.IsTrue(Probe.WaitFor(() => tab.IsPaused));
      Assert.AreEqual("Paused 0 / 2 Waiting Waiting", $"{tab.Status} {tab.Progress.IndexesText} {indexes[0].Progress} {indexes[1].Progress}");
      Assert.AreEqual("Continue|Stop", Commands(tab));
      Probe.Call(form, "OnPopupFixOpening", null, new System.ComponentModel.CancelEventArgs());
      BarItem Command(string name) => Probe.Field<BarItem>(form, name);
      Assert.AreEqual("True Continue maintenance False", $"{fix.Enabled} {Command("buttonRun").Caption} {Command("buttonCopyFix").Enabled || Command("buttonSaveFix").Enabled}", "no scripts of what is begun");
      Assert.AreSame(Icons.PauseOutline, Page(form, tab).ImageOptions.SvgImage);

      // Its rest is not given up without a question
      string asked = null;
      form.Ask = (text, yes, no) => { asked = $"{yes}/{no} {text}"; return false; };
      Press(form, Keys.Control | Keys.W);
      StringAssert.StartsWith(asked, "Close/Keep");
      StringAssert.Contains(asked, $"{tab.Host.Server}: Paused, 0 / 2");
      Assert.IsFalse(tab.IsDisposed);

      tab.Fix();
      Assert.IsTrue(tab.IsWorking && tab.Status == "Fixing", "it goes on");
      _ = tab.Pause();
      Assert.IsTrue(Probe.WaitFor(() => tab.IsPaused));

      _ = tab.Stop();
      Assert.AreEqual("Stopped None None", $"{tab.Status} {indexes[0].Progress} {indexes[1].Progress}", "the rest is left");
      Assert.AreEqual("", Commands(tab));
    })));

    // Without the mark of UTF-8 sqlcmd takes a file for one of the code page of Windows
    [TestMethod]
    public void TheSavedScript_KeepsTheNames() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      ServerView tab = form.Open(Probe.Server("A"));
      List<Index> indexes = Indexes("\u0417\u0430\u043A\u0430\u0437\u044B");
      indexes[0].IsSelected = true;
      tab.Grid.DataSource = indexes;
      string file = System.IO.Path.GetTempFileName();
      try {
        tab.SaveFixScript(file);
        CollectionAssert.AreEqual(new byte[] { 0xEF, 0xBB, 0xBF }, System.IO.File.ReadAllBytes(file).Take(3).ToArray());
        StringAssert.Contains(System.IO.File.ReadAllText(file), $"[{indexes[0].ObjectName}]");
      }
      finally {
        System.IO.File.Delete(file);
      }
    }));

    // One found index after another, a row each time: both stay chosen
    [TestMethod]
    public void TheSearchOfIndexes_KeepsThoseChosen() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      ServerView tab = form.Open(Probe.Server("A"));
      List<Index> indexes = Indexes("Alpha", "Beta", "Gamma");
      tab.Grid.DataSource = indexes;
      GridView view = (GridView)tab.Grid.MainView;
      view.SelectRow(0);
      view.SelectRow(1);
      foreach (string found in new[] { "Alpha", "Beta", "Gamma", "" }) {
        view.ApplyFindFilter(found);
        Application.DoEvents();
        Assert.AreEqual("True True False", string.Join(" ", indexes.Select(_ => _.IsSelected)), found);
      }
      Assert.AreEqual(2, view.SelectedRowsCount);
    }));

    // The server is gone: said once, and the fix waits to be gone on with
    [TestMethod]
    public void AFix_IsPausedWhenTheServerIsGone() => Probe.OnStaThread(() => WithSilentServer(host => Probe.WithWindow(form => {
      ServerView tab = form.Open(host());
      List<Index> indexes = Indexes("T", "U");
      foreach (Index index in indexes) index.IsSelected = true;
      tab.Grid.DataSource = indexes;

      int told = 0;
      using (System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 20 }) {
        timer.Tick += (s, e) => {
          ErrorBox box = Application.OpenForms.OfType<ErrorBox>().FirstOrDefault(_ => _.Visible);
          if (box == null || box.DialogResult != DialogResult.None) return;
          told++;
          box.DialogResult = DialogResult.OK;
        };
        timer.Start();

        for (int i = 1; i <= 2; i++) { // Begun, then gone on with
          tab.Fix();
          Assert.IsTrue(tab.IsWorking);
          Assert.IsTrue(Probe.WaitFor(() => told == i && tab.IsPaused));
          Assert.AreEqual("0 / 2 Waiting Waiting", $"{tab.Progress.IndexesText} {indexes[0].Progress} {indexes[1].Progress}");
          StringAssert.StartsWith(tab.Caption, "Paused. ");
        }
      }
      _ = tab.Stop();
    }), silent: false));

    // The commands of a fix are in the menu of a button that does nothing by itself
    [TestMethod]
    public void TheMaintenance_IsAMenu() => Probe.OnStaThread(() => WithSilentServer(host => Probe.WithWindow(form => {
      form.Ask = (text, yes, no) => true;
      ServerView tab = form.Open(host());
      List<Index> indexes = Indexes("T");
      indexes[0].IsSelected = true;
      tab.Grid.DataSource = indexes;
      BarButtonItem menu = Probe.Field<BarButtonItem>(form, "buttonFix");
      PopupMenu popup = Probe.Field<PopupMenu>(form, "popupFix");
      Assert.IsTrue(Probe.WaitFor(() => menu.Enabled) && menu.ActAsDropDown && menu.ImageOptions.SvgImage == Icons.RunOutline);
      System.ComponentModel.CancelEventArgs opening = new System.ComponentModel.CancelEventArgs();
      Probe.Call(form, "OnPopupFixOpening", null, opening);
      Assert.IsFalse(opening.Cancel);
      Assert.AreEqual("Run maintenance True|Copy Fix Script True|Save Fix Script True", string.Join("|", popup.ItemLinks.Cast<BarItemLink>().Select(_ => $"{_.Item.Caption} {_.Item.Enabled}")));

      popup.ItemLinks[0].Item.PerformClick();
      Assert.IsTrue(tab.IsWorking);
      Assert.AreEqual("Stop False", $"{Probe.Field<BarItem>(form, "buttonRefreshIndex").Caption} {menu.Enabled}");
      Assert.IsTrue(Press(form, Keys.F5));
      Assert.IsFalse(tab.IsStopping, "F5 only reads anew");
      System.Threading.Thread.Sleep(SystemInformation.DoubleClickTime + 50);
      Probe.Field<BarItem>(form, "buttonRefreshIndex").PerformClick();
      Assert.IsTrue(tab.IsStopping);
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsWorking));
    })));

    // Every command has its SVG, no picture of the old set is left beside them
    [TestMethod]
    public void TheCommands_HaveSvgIcons() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      string[] commands = { "buttonNewConnection", "buttonDatabases", "buttonRefreshIndex", "buttonRun", "buttonCopyFix", "buttonSaveFix", "buttonOptions",
                            "buttonAutoScroll", "buttonLog", "buttonUpdate", "labelServerInfo", "labelElapsedTime", "labelSavedSpace", "labelIndexesSize", "labelIndexes", "labelErrors" };
      foreach (string name in commands) {
        BarItemImageOptions icon = Probe.Field<BarItem>(form, name).ImageOptions;
        Assert.IsTrue(icon.SvgImage != null && icon.Image == null, name);
      }
      Assert.AreEqual(commands.Length, commands.Select(_ => Probe.Field<BarItem>(form, _).ImageOptions.SvgImage).Distinct().Count(), "each its own");

      // As in Execution Plan Viewer: a black one is drawn in the grey of the skin, by the class "Black", not by a colour of its own
      foreach (string name in new[] { "Settings", "Copy", "GoToBottom" })
        using (System.IO.StreamReader svg = new System.IO.StreamReader(typeof(Icons).Assembly.GetManifestResourceStream($"SQLIndexManager.Images.{name}.svg"))) {
          string text = svg.ReadToEnd();
          Assert.IsTrue(text.Contains("class=\"Black\"") && !text.Contains("fill=\"#202020"), name);
        }
    }));

    // Every icon the code names is there, every SVG in the application has its name in the code
    [TestMethod]
    public void TheIcons_AreAllThere() {
      const System.Reflection.BindingFlags any = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
      System.Reflection.FieldInfo[] icons = typeof(Icons).GetFields(any);
      Assert.AreEqual("", string.Join("|", icons.Where(_ => _.GetValue(null) == null).Select(_ => _.Name)));
      System.Reflection.PropertyInfo[] pictures = typeof(Properties.Resources).GetProperties(any).Where(_ => _.PropertyType == typeof(System.Drawing.Bitmap)).ToArray();
      Assert.AreEqual("", string.Join("|", pictures.Where(_ => _.GetValue(null) == null).Select(_ => _.Name)));

      string[] files = typeof(Icons).Assembly.GetManifestResourceNames().Where(_ => _.EndsWith(".svg")).Select(_ => _.Split('.')[2]).OrderBy(_ => _).ToArray();
      Assert.AreEqual(string.Join("|", icons.Where(_ => _.FieldType == typeof(DevExpress.Utils.Svg.SvgImage)).Select(_ => _.Name).OrderBy(_ => _)), string.Join("|", files));
    }

    // Icons are files of Images alone: the resources of a form keep no copy, which would stay as it is when the file changes
    [TestMethod]
    public void NoForm_KeepsAPictureOfItsOwn() {
      System.Reflection.Assembly app = typeof(MainBox).Assembly;
      foreach (string name in app.GetManifestResourceNames().Where(_ => _.EndsWith(".resources") && !_.EndsWith("Properties.Resources.resources")))
        using (System.Resources.ResourceReader reader = new System.Resources.ResourceReader(app.GetManifestResourceStream(name)))
          Assert.AreEqual("", string.Join("|", reader.Cast<System.Collections.DictionaryEntry>().Select(_ => _.Key)), name);
    }

    // Changed in one tab, the settings are its own and those the next one opens with
    // From any tab, as the icon of the Overview does
    [TestMethod]
    public void F1_OpensTheProject() => Probe.OnStaThread(() => {
      Action<string> start = Dialogs.Start;
      List<string> opened = new List<string>();
      Dialogs.Start = opened.Add;
      try {
        Probe.WithWindow(form => {
          Assert.IsTrue(Press(form, Keys.F1));
          form.Open(Probe.Server("A"));
          Assert.IsTrue(Press(form, Keys.F1));
          form.OpenDatabases(Probe.Server("A"));
          Assert.IsTrue(Press(form, Keys.F1));
          Probe.Call(Probe.Field<OverviewPage>(form, "overview"), "OnGitHubClick", null, EventArgs.Empty);
        });
      }
      finally {
        Dialogs.Start = start;
      }
      Assert.AreEqual($"4 https://github.com/{UpdateCheck.Repository}", $"{opened.Count} {opened.Distinct().Single()}");
    });

    // From any tab; Ctrl+E is no key of the window any more
    [TestMethod]
    public void TheKeysOfConnecting_WorkEverywhere() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      foreach (Action show in new Action[] { () => form.Open(Probe.Server("A")), () => form.OpenDatabases(Probe.Server("A")), () => Press(form, Keys.Control | Keys.Q) }) {
        show();
        Answer<ConnectionBox>(_ => Assert.AreSame(Icons.Connect, _.IconOptions.SvgImage), () => Assert.IsTrue(Press(form, Keys.F2)), DialogResult.Cancel);
        Answer<ConnectionBox>(_ => Assert.AreSame(Icons.DatabaseAudit, _.IconOptions.SvgImage), () => Assert.IsTrue(Press(form, Keys.F3)), DialogResult.Cancel);
      }
      Assert.IsFalse(Press(form, Keys.Control | Keys.E));
      Assert.AreEqual(3, Strip(form).Pages.Count, "cancelled: no tab is opened");
    }));

    [TestMethod]
    public void EveryTab_HasItsSettings() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      Settings.Options = new Options { MaxDop = 1 };
      RecentHost slow = Probe.Server("A");
      slow.CommandTimeout = 777;
      ServerView first = form.Open(slow);
      Assert.AreEqual("1 777", $"{first.Options.MaxDop} {first.Options.CommandTimeout}", "the last ones, with the timeouts of the connection");
      ServerView second = form.Open(Probe.Server("B"));
      Assert.AreEqual(new Options().CommandTimeout, second.Options.CommandTimeout);

      Answer<SettingsBox>(box => Probe.Field<SpinEdit>(box, "boxMaxDod").Value = 8, () => Press(form, Keys.F12));
      Assert.AreEqual("1 8 8", $"{first.Options.MaxDop} {second.Options.MaxDop} {form.Open(Probe.Server("C")).Options.MaxDop}");

      Index index = new Index { SchemaName = "dbo", ObjectName = "T", IndexName = "I", DatabaseName = "db", IndexType = IndexType.CLUSTERED };
      StringAssert.Contains((string)Probe.Call(first, "GetFixScript", index), "MAXDOP = 1)");
      StringAssert.Contains((string)Probe.Call(second, "GetFixScript", index), "MAXDOP = 8)");

      // The button of the Overview: for the next tab, not for those open
      Press(form, Keys.Control | Keys.Q);
      SimpleButton button = Probe.Field<SimpleButton>(Probe.Field<OverviewPage>(form, "overview"), "_settingsButton");
      Answer<SettingsBox>(box => Probe.Field<SpinEdit>(box, "boxMaxDod").Value = 4, () => Probe.Call(button, "OnClick", EventArgs.Empty));
      Assert.AreEqual("1 8 4", $"{first.Options.MaxDop} {second.Options.MaxDop} {form.Open(Probe.Server("D")).Options.MaxDop}");
    }));

    [TestMethod]
    public void TheSettings_OpenWhileTheTabWorks_AndAreForTheNextRun() => Probe.OnStaThread(() => WithSilentServer(host => Probe.WithWindow(form => {
      form.Ask = (text, yes, no) => true;
      ServerView tab = form.Open(host());
      tab.Scan();
      Job job = Probe.Field<Job>(tab, "_job");
      Answer<SettingsBox>(box => Probe.Field<SpinEdit>(box, "boxMaxDod").Value = 8, () => Press(form, Keys.F12));
      Assert.AreEqual("8 0", $"{tab.Options.MaxDop} {job.Options.MaxDop}");
      Assert.IsTrue(tab.IsWorking && !tab.IsStopping, "the scan goes on");
      tab.Stop();
      Assert.IsTrue(Probe.WaitFor(() => !tab.IsWorking));
      Assert.AreEqual(ServerViewState.Stopped, tab.State);
    })));

    // Runs show, which opens a dialog, and answers it with OK
    private static void Answer<T>(Action<T> fill, Action show, DialogResult result = DialogResult.OK) where T : Form {
      bool answered = false;
      using (System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 20 }) {
        timer.Tick += (s, e) => {
          T box = Application.OpenForms.OfType<T>().FirstOrDefault(_ => _.Visible);
          if (box == null || answered) return;
          answered = true;
          fill(box);
          box.DialogResult = result;
        };
        timer.Start();
        show();
      }
      Assert.IsTrue(answered, $"{typeof(T).Name} opens");
    }

  }

}
