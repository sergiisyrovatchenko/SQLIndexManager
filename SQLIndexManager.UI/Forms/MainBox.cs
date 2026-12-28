using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace SQLIndexManager {

  // The main window, as in Execution Plan Viewer: the Overview, a tab per connection (ServerView), the status bar; in the title
  // row the buttons and the search of the tab shown. A tab that works is closed only after a yes, which stops its work
  public sealed partial class MainBox : TabForm {

    // Asks a question with two answers; true: the first. The tests answer it themselves
    internal Func<string, string, string, bool> Ask;

    public MainBox() {
      InitializeComponent();
      SetIcons();

      Ask = (text, yes, no) => Dialogs.Ask(this, text, yes, no);
      Output.Add($"Log folder: {AppInfo.DataFolder}");

      overview.ConnectRequested += () => Connect();
      overview.SettingsRequested += EditSettings;
      overview.ShowRequested += ShowTab;
      overview.RecentRequested += OpenRecent;
      overview.RecentEditRequested += _ => Connect(_);
      overview.RecentRemoveRequested += host => ForgetRecent(_ => _ == host);
      overview.RecentClearRequested += ClearRecent;
      ShowRecent();
      RefreshAll();
    }

    // Not in the designer: it would write copies of the files into the resx of the form
    private void SetIcons() {
      buttonNewConnection.ImageOptions.SvgImage = Icons.Connect;
      buttonOptions.ImageOptions.SvgImage = Icons.Settings;
      buttonLog.ImageOptions.SvgImage = Icons.StatementText;
      buttonUpdate.ImageOptions.SvgImage = Icons.UpdateAvailable;
      buttonDatabases.ImageOptions.SvgImage = Icons.DatabaseGroup;
      buttonRefreshIndex.ImageOptions.SvgImage = Icons.Refresh;
      buttonFix.ImageOptions.SvgImage = Icons.RunOutline;
      buttonCopyFix.ImageOptions.SvgImage = Icons.Script;
      buttonSaveFix.ImageOptions.SvgImage = Icons.Save;
      buttonAutoScroll.ImageOptions.SvgImage = Icons.GoToBottom;
      labelServerInfo.ImageOptions.SvgImage = Icons.Server;
      labelElapsedTime.ImageOptions.SvgImage = Icons.Duration;
      labelSavedSpace.ImageOptions.SvgImage = Icons.CompactPlan;
      labelIndexesSize.ImageOptions.SvgImage = Icons.Reads;
      labelIndexes.ImageOptions.SvgImage = Icons.Indexes;
      labelErrors.ImageOptions.SvgImage = Icons.StatusInvalidOutline;
      labelDatabases.ImageOptions.SvgImage = Icons.DatabaseGroup;
      pageOverview.ImageOptions.SvgImage = Icons.Overview;
    }

    // The tab strip paints the form's text on the title row: it reads empty outside the designer. The window keeps its
    // title (Title) for the taskbar and Alt+Tab
    public override string Text {
      get => DesignMode ? base.Text : string.Empty;
      set => base.Text = value;
    }

    public string Title => base.Text;

    #region The window

    // Not in the constructor: the form sets the designer's size again when its window is created
    protected override void OnLoad(EventArgs e) {
      base.OnLoad(e);
      WindowPlace.Restore(this);
    }

    private void MainBox_Shown(object sender, EventArgs e) {
      ShowUpdate();
    }

    // A newer release (UpdateCheck, once per process): offered on the status bar, a click opens its page
    private async void ShowUpdate() {
      UpdateCheck.Release release = await UpdateCheck.Available;
      if (release == null || IsDisposed) return;

      buttonUpdate.Caption = $"Version {release.Version.ToString(3)} is available";
      buttonUpdate.Hint = release.Url;
      buttonUpdate.Tag = release.Url;
      buttonUpdate.Visibility = BarItemVisibility.Always;
    }

    private void ButtonUpdateClick(object sender, ItemClickEventArgs e) {
      if (buttonUpdate.Tag is string url && UpdateCheck.IsReleasePage(url))
        Dialogs.OpenLink(this, url);
    }

    // Set when the window closes for good
    private bool _leaving;

    // Asks once about the work in all the tabs, stops it and then closes; closed again meanwhile, it need not wait
    private async void MainBox_FormClosing(object sender, FormClosingEventArgs e) {
      List<ServerView> working = Views.Where(_ => _.HasWork).ToList();
      bool isSessionEnd = e.CloseReason == CloseReason.WindowsShutDown || e.CloseReason == CloseReason.TaskManagerClosing;

      if (!_leaving && !isSessionEnd && working.Count > 0) {
        e.Cancel = true;
        if (!AskToStop(working, "the application")) return;

        if (!working.All(_ => _.IsStopping))
          await Task.WhenAll(working.Select(_ => _.Stop()));
        if (IsDisposed || _leaving) return;

        _leaving = true;
        Close();
        return;
      }

      timer.Stop();
      WindowPlace.Save(this);
      overview.FlushLayout();
      foreach (ServerView view in Views.ToList())
        view.Dispose();
      Settings.Save();
    }

    // Ctrl+E: connect. F4, F5: the databases and the scan of the tab shown. F12: settings. Ctrl+F: the search
    // box. Ctrl+Q: the Overview. Ctrl+W closes the tab, Ctrl+Space or Ctrl+Tab goes to the next one, with Shift to the previous
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
      switch (keyData) {
        case Keys.Control | Keys.E:
          Connect();
          return true;

        case Keys.F4:
          Active?.SelectDatabases();
          return true;

        case Keys.F5:
          Active?.Scan();
          return true;

        case Keys.F12:
          EditSettings();
          return true;

        case Keys.Control | Keys.F:
          FocusSearch();
          return true;

        case Keys.Control | Keys.Q:
          tabs.SelectedPage = pageOverview;
          return true;

        case Keys.Control | Keys.W:
          CloseTabs(tabs.SelectedPage);
          return true;

        case Keys.Control | Keys.Space:
        case Keys.Control | Keys.Tab:
          SelectNextTab(1);
          return true;

        case Keys.Control | Keys.Shift | Keys.Space:
        case Keys.Control | Keys.Shift | Keys.Tab:
          SelectNextTab(-1);
          return true;
      }

      return base.ProcessCmdKey(ref msg, keyData);
    }

    #endregion

    #region Commands

    private void ButtonNewConnectionClick(object sender, ItemClickEventArgs e) => Connect();
    private void ButtonOptionsClick(object sender, ItemClickEventArgs e) => EditSettings();
    private void ButtonLogClick(object sender, ItemClickEventArgs e) => ShowLog();

    // Of the tab shown
    private void ButtonDatabasesClick(object sender, ItemClickEventArgs e) => Active?.SelectDatabases();
    private void ButtonRefreshIndexClick(object sender, ItemClickEventArgs e) => Active?.Scan();
    // Fix, or Stop while the tab works. The second click of a double one is not for what the button has just turned into
    private void ButtonFixClick(object sender, ItemClickEventArgs e) {
      ServerView view = Active;
      if (view == null || _turned?.ElapsedMilliseconds < SystemInformation.DoubleClickTime) return;

      if (view.IsWorking)
        _ = view.Stop();
      else
        view.Fix();
    }

    // The scripts are of the indexes chosen: there are none while the tab works
    private void OnPopupFixOpening(object sender, CancelEventArgs e) => e.Cancel = Active?.HasScript != true;

    private void ButtonCopyFixClick(object sender, ItemClickEventArgs e) => Active?.CopyFixScript();
    private void ButtonSaveFixClick(object sender, ItemClickEventArgs e) => Active?.SaveFixScript();
    private void ButtonAutoScrollClick(object sender, ItemClickEventArgs e) {
      if (Active != null)
        Active.FollowsFix = buttonAutoScroll.Down;
    }

    // The settings of the tab shown; on the Overview the last ones, which the next tab opens with
    private void EditSettings() {
      if (Active != null)
        Active.EditSettings();
      else
        SettingsBox.Edit(this, Settings.Options);
    }

    private void ShowLog() {
      try {
        using (Process.Start(LogFile.FileName)) { }
      }
      catch (Exception ex) {
        Dialogs.ShowErrorFrom(ex, "Show log file");
      }
    }

    // The connection dialog; the connection made opens in a tab of its own, which asks for the databases
    // host: what the dialog starts with. connect: it connects at once
    private void Connect(RecentHost host = null, bool connect = false) {
      using (ConnectionBox form = new ConnectionBox(host, connect)) {
        DialogResult result = form.ShowDialog(this);
        ShowRecent(); // The dialog can forget some
        if (result != DialogResult.OK) return;

        host = form.Host;
      }

      RecentHost last = Settings.Hosts.FirstOrDefault();
      bool isConnectionChanged = last == null || !last.IsServer(host.Server);

      Settings.AddRecentHost(host);
      Settings.Save();
      ShowRecent();

      Open(host).SelectDatabases(isConnectionChanged);
    }

    // A recent connection: its tab when there is one, else connected to
    private void OpenRecent(RecentHost host) {
      ServerView open = Views.FirstOrDefault(_ => _.Host.SameAs(host));
      if (open != null)
        ShowTab(open);
      else
        Connect(host, true);
    }

    private void ShowRecent() => overview.ShowRecent(Settings.Hosts.Where(_ => _.IsUserConnection));

    private void ForgetRecent(Predicate<RecentHost> match) {
      Settings.ForgetHosts(match);
      ShowRecent();
    }

    private void ClearRecent() {
      if (Ask(Dialogs.ForgetHosts, "Remove", "Cancel"))
        ForgetRecent(_ => true);
    }

    #endregion

    #region Tabs

    private IEnumerable<TabFormPage> Pages => tabs.Pages.Cast<TabFormPage>();

    // The tabs of the connections, in the strip's order
    private IEnumerable<TabFormPage> ServerPages => Pages.Where(_ => _.Tag is ServerView);

    private IEnumerable<ServerView> Views => Pages.Select(_ => _.Tag).OfType<ServerView>();

    private ServerView Active => tabs.SelectedPage?.Tag as ServerView;

    private TabFormPage PageOf(ServerView view) => Pages.FirstOrDefault(_ => _.Tag == view);

    internal ServerView Open(RecentHost host) {
      ServerView view = new ServerView(host) { Dock = DockStyle.Fill };
      TabFormContentContainer container = new TabFormContentContainer { Dock = DockStyle.Fill };
      container.Controls.Add(view);

      TabFormPage page = new TabFormPage { Text = TitleOf(host), Tag = view, ContentContainer = container };
      page.SuperTip = new SuperToolTip();
      page.SuperTip.Items.Add($"{host.Caption}\n{host.ServerInfo}");
      view.StateChanged += OnViewStateChanged;
      view.FixBegins += ClearSearch;

      tabs.Pages.Add(page);
      tabs.SelectedPage = page;
      ShowState(page, view);
      RefreshAll();
      return view;
    }

    // The server; the second tab of the same one "SERVER (2)"
    private string TitleOf(RecentHost host) {
      string title = host.Server;
      for (int i = 2; Pages.Any(_ => _.Text == title); i++)
        title = $"{host.Server} ({i})";
      return title;
    }

    private void ShowTab(ServerView view) {
      TabFormPage page = PageOf(view);
      if (page != null)
        tabs.SelectedPage = page;
    }

    private void SelectNextTab(int step) {
      List<TabFormPage> pages = Pages.ToList();
      tabs.SelectedPage = pages[(pages.IndexOf(tabs.SelectedPage) + step + pages.Count) % pages.Count];
    }

    private void OnTabChanged(object sender, TabFormSelectedPageChangedEventArgs e) => RefreshAll();

    // The Overview stays first: put back once the strip is done with its change
    private void OnTabCollectionChanged(object sender, EventArgs e) {
      if (IsDisposed || !IsHandleCreated || tabs.Pages.IndexOf(pageOverview) <= 0) return;

      BeginInvoke(new Action(() => {
        if (IsDisposed || tabs.Pages.IndexOf(pageOverview) <= 0) return;
        TabFormPage selected = tabs.SelectedPage;
        tabs.Pages.Remove(pageOverview);
        tabs.Pages.Insert(0, pageOverview);
        tabs.SelectedPage = selected;
      }));
    }

    // The Overview is not dragged. Set while the pointer moves: set by the press itself, the strip is laid out again under
    // it and the press is lost
    private void OnTabsMouseMove(object sender, MouseEventArgs e) {
      if (e.Button != MouseButtons.None || !(tabs.ViewInfo.CalcHitInfo(e.Location).Page is TabFormPage page)) return;

      bool movable = page != pageOverview;
      if (tabs.AllowMoveTabs != movable)
        tabs.AllowMoveTabs = movable;
    }

    // A right click on a tab opens its menu (the Overview has none)
    private void OnTabsMouseUp(object sender, MouseEventArgs e) {
      if (e.Button != MouseButtons.Right || !(tabs.ViewInfo.CalcHitInfo(e.Location).Page is TabFormPage page) || page == pageOverview) return;

      DXPopupMenu menu = new DXPopupMenu();
      AddTabItems(menu, page);
      MenuManagerHelper.ShowMenu(menu, LookAndFeel, null, tabs, e.Location);
    }

    // The menu of a tab on the strip
    private void AddTabItems(DXPopupMenu menu, TabFormPage page) {
      List<TabFormPage> pages = ServerPages.ToList();
      int at = pages.IndexOf(page);
      if (at < 0) return;

      foreach ((string name, SvgImage icon, Action run) in ((ServerView)page.Tag).Commands)
        menu.Items.Add(name, icon, run);

      Add("Close", Icons.Close, new[] { page }, menu.Items.Count > 0).Shortcut = Shortcut.CtrlW;
      Add("Close Other Tabs", null, pages.Where(_ => _ != page));
      Add("Close Tabs to Left", null, pages.Take(at));
      Add("Close Tabs to Right", null, pages.Skip(at + 1));
      Add("Close All Tabs", Icons.CloseAll, pages);

      DXMenuItem Add(string caption, SvgImage icon, IEnumerable<TabFormPage> of, bool beginGroup = false) {
        TabFormPage[] closing = of.ToArray();
        DXMenuItem item = menu.Items.Add(caption, icon, () => {
          // The one that stays is selected first, so the closed ones are not shown one by one
          if (!closing.Contains(page) && closing.Contains(tabs.SelectedPage))
            tabs.SelectedPage = page;
          CloseTabs(closing);
        }, beginGroup);
        item.Enabled = closing.Length > 0;
        return item;
      }
    }

    #endregion

    #region Closing

    // Every way to close a tab ends here: the idle ones go at once, for those that work the user is asked, once for all
    // Stopped, each closes when its work has ended; told to go on, they stay
    private async void CloseTabs(params TabFormPage[] pages) {
      List<TabFormPage> working = new List<TabFormPage>();
      foreach (TabFormPage page in pages.Where(_ => _ != null && tabs.Pages.Contains(_))) {
        if (!(page.Tag is ServerView view)) continue;

        if (view.HasWork)
          working.Add(page);
        else
          tabs.ClosePage(page);
      }
      if (working.Count == 0) return;

      List<ServerView> views = working.Select(_ => (ServerView)_.Tag).ToList();
      if (!AskToStop(views, views.Count == 1 ? "the tab" : "the tabs")) return;

      await Task.WhenAll(working.Select(StopAndClose));
    }

    private async Task StopAndClose(TabFormPage page) {
      ServerView view = page.Tag as ServerView;
      if (view == null) return; // Closed while the user was asked

      if (!view.IsStopping)
        await view.Stop();
      if (IsDisposed || !tabs.Pages.Contains(page)) return;

      _closedAtWork = page;
      try {
        tabs.ClosePage(page);
      }
      finally {
        _closedAtWork = null;
      }
    }

    // The tab the user does not want to wait for: it is let go of while its work still ends
    private TabFormPage _closedAtWork;

    // The cross and the middle button come here from the strip itself
    private void OnTabClosing(object sender, PageClosingEventArgs e) {
      TabFormPage page = e.Page;
      if (page == pageOverview)
        e.Cancel = true;
      else if (page != _closedAtWork && page.Tag is ServerView view && view.HasWork) {
        e.Cancel = true;
        BeginInvoke(new Action(() => CloseTabs(page)));
      }
    }

    // Nothing of the tab stays: its view lets go of the server and the grid, the page and its container of their windows
    private void OnTabClosed(object sender, PageClosedEventArgs e) {
      TabFormPage page = e.Page;
      if (page.Tag is ServerView view) {
        view.StateChanged -= OnViewStateChanged;
        view.Dispose();
      }
      page.Tag = null;
      page.ContentContainer?.Dispose();
      page.Dispose();
      overview.ShowTabs(Views.ToList()); // Also when another tab is shown: its row would hold the view until the Overview is
      RefreshAll();
      CollectSoon();
    }

    // The indexes of a closed tab are garbage the GC would keep for long without pressure
    private static void CollectSoon() {
      Timer soon = new Timer { Interval = 500 };
      soon.Tick += (s, e) => {
        soon.Dispose();
        GC.Collect();
      };
      soon.Start();
    }

    // Stop, or go on? Of work that is already being stopped (the server rolls back): not to wait for it, or to wait
    // Paused work would never be gone on with
    private bool AskToStop(IReadOnlyList<ServerView> working, string what) {
      string list = string.Join(Environment.NewLine, working.Take(10).Select(_ => $"{_.Host.Server}: {_.Status}{(_.Progress.IndexesText is string done ? $", {done}" : "")}")) + (working.Count > 10 ? $"{Environment.NewLine}..." : "");

      if (working.All(_ => _.IsPaused))
        return Ask($"Maintenance is paused.{Environment.NewLine}{Environment.NewLine}{list}{Environment.NewLine}{Environment.NewLine}Leave the rest undone and close {what}?", "Close", "Keep");

      return working.All(_ => _.IsStopping)
               ? Ask($"The server is still stopping the work, a rebuild is rolled back first.{Environment.NewLine}{Environment.NewLine}{list}{Environment.NewLine}{Environment.NewLine}Close {what} without waiting?", "Close now", "Wait")
               : Ask($"Work is in progress.{Environment.NewLine}{Environment.NewLine}{list}{Environment.NewLine}{Environment.NewLine}Stop it and close {what}?", "Stop and close", "Keep working");
    }

    #endregion

    #region What the tabs tell

    private void OnViewStateChanged(ServerView view) {
      TabFormPage page = PageOf(view);
      if (page != null)
        ShowState(page, view);
      if (view == Active)
        ShowCommands(view);
    }

    // The buttons are of the tab shown; the Overview has nothing to scan
    private void ShowCommands(ServerView view) {
      SetEnabled(buttonDatabases, view != null && !view.IsWorking);
      SetEnabled(buttonRefreshIndex, view?.CanScan == true);
      ShowFixOrStop(view);
      SetVisible(buttonAutoScroll, view?.State == ServerViewState.Fixing);
      if (view != null && buttonAutoScroll.Down != view.FollowsFix)
        buttonAutoScroll.Down = view.FollowsFix;
    }

    // The tab the Fix button was last shown for, and since when it is what it is there
    private ServerView _fixOf;
    private Stopwatch _turned;

    // One button: it fixes, and while the tab works it stops that work
    private void ShowFixOrStop(ServerView view) {
      bool isStop = view?.IsWorking == true;
      SvgImage icon = isStop ? Icons.StopOutline : Icons.RunOutline;
      if (buttonFix.ImageOptions.SvgImage != icon) {
        _turned = view == _fixOf ? Stopwatch.StartNew() : null;
        buttonFix.ImageOptions.SvgImage = icon;
        buttonFix.DropDownEnabled = !isStop;
        buttonFix.Refresh();
      }
      string caption = isStop ? "Stop" : view?.IsPaused == true ? "Continue" : "Fix Indexes";
      if (buttonFix.Caption != caption)
        buttonFix.Caption = buttonFix.Hint = caption;
      _fixOf = view;
      SetEnabled(buttonFix, isStop ? view.CanStop : view?.CanFix == true);
    }

    // The title row goes on drawing a button as it was until it is told to
    private static void SetEnabled(BarItem item, bool enabled) {
      if (item.Enabled == enabled) return;

      item.Enabled = enabled;
      item.Refresh();
    }

    private static void SetVisible(BarItem item, bool visible) {
      BarItemVisibility visibility = visible ? BarItemVisibility.Always : BarItemVisibility.Never;
      if (item.Visibility != visibility)
        item.Visibility = visibility;
    }

    // The state's icon on the tab: what runs is seen from any other one
    private static void ShowState(TabFormPage page, ServerView view) {
      SvgImage icon = view.StateIcon ?? Icons.Connect;
      if (page.ImageOptions.SvgImage != icon)
        page.ImageOptions.SvgImage = icon;
    }

    // The figures follow the work a few times a second, however often it reports
    private void OnTimerTick(object sender, EventArgs e) => RefreshAll();

    private void RefreshAll() {
      if (IsDisposed) return;

      ServerView active = Active;
      ShowCommands(active);
      ShowSearch();
      ShowStatus(active);

      string title = active == null ? AppInfo.Title : $"{active.Host.Server} - {AppInfo.Title}";
      if (Title != title)
        Text = title;

      if (tabs.SelectedPage == pageOverview)
        overview.ShowTabs(Views.ToList());
    }

    // The status bar is of the tab shown; on the Overview only the last message
    private void ShowStatus(ServerView view) {
      ProgressStatus ps = view?.Progress;
      SetCaption(labelInfo, view == null ? Output.Caption : view.Session?.BlockText is string block ? $"{view.Caption} ({block})" : view.Caption);
      SetCaption(labelErrors, ps?.Errors > 0 ? ps.Errors.ToString() : null);
      SetCaption(labelDatabases, ps?.Databases > 0 ? ps.Databases.ToString() : null);
      SetCaption(labelIndexes, ps?.Indexes > 0 ? ps.IndexesText : null);
      SetCaption(labelIndexesSize, ps?.IndexesSize > 0 ? ps.IndexesSize.FormatPages() : null);
      long space = ps == null ? 0 : ps.Fixed > 0 ? ps.SavedSpace : ps.UnusedSpace;
      SetCaption(labelSavedSpace, space != 0 ? space.FormatPages() : null);
      SetCaption(labelElapsedTime, ps?.Duration.ElapsedMilliseconds > 0 ? ps.Duration.Elapsed.ToString(@"hh\:mm\:ss\.fff") : null);
      SetCaption(labelServerInfo, view?.Host.ServerInfo.ToString());
    }

    private static void SetCaption(BarItem item, string caption) {
      SetVisible(item, !string.IsNullOrEmpty(caption));
      if (caption != null && item.Caption != caption)
        item.Caption = caption;
    }

    #endregion

    #region Search

    // The box searches the tab shown; what was typed for another one is kept in the Tag of its grid until it is back
    private void ShowSearch() {
      GridControl grid = Active?.Grid ?? overview.Grid;
      GridControl last = boxSearchControl.Client as GridControl;
      if (last == grid) return;

      barManager.ActiveEditItemLink?.CloseEditor();
      if (last != null && !last.IsDisposed)
        last.Tag = ((GridView)last.MainView).FindFilterText;

      string typed = grid.Tag as string ?? string.Empty;
      boxSearchControl.Client = grid;
      boxSearch.EditValue = typed;
      if (typed.Length > 0)
        ((GridView)grid.MainView).ApplyFindFilter(typed);
    }

    // Of a tab, shown or not
    private void ClearSearch(ServerView view) {
      if (boxSearchControl.Client == view.Grid) {
        barManager.ActiveEditItemLink?.CloseEditor();
        boxSearch.EditValue = string.Empty;
      }
      view.Grid.Tag = null;
      ((GridView)view.Grid.MainView).ApplyFindFilter(string.Empty);
    }

    private void FocusSearch() {
      if (boxSearch.Links.Count == 0) return;
      boxSearch.Links[0].Focus();
      (boxSearch.Links[0] as BarEditItemLink)?.ShowEditor();
    }

    #endregion

  }

}
