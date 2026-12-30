using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Menu;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using SQLIndexManager.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SQLIndexManager {

  public sealed partial class OverviewPage : XtraUserControl {

    private const string GitHubUrl = "https://github.com/" + UpdateCheck.Repository;
    private const string LinkedInUrl = "https://linkedin.com/in/sergiisyrovatchenko/";

    private readonly GridLayout _layout;
    private readonly IconEdits _iconEdits;

    public event Action ConnectRequested, DatabasesRequested, SettingsRequested;
    public event Action<Control> ShowRequested;
    public event Action<RecentEntry> RecentRequested, RecentRemoveRequested;
    public event Action RecentClearRequested;

    public OverviewPage() {
      InitializeComponent();

      _logo.Image = Resources.icon;
      _connectButton.ImageOptions.SvgImage = Icons.Connect;
      _databasesButton.ImageOptions.SvgImage = Icons.DatabaseAudit;
      _settingsButton.ImageOptions.SvgImage = Icons.Settings;
      _recentClear.ImageOptions.SvgImage = Icons.Eraser;
      _gitHub.ImageOptions.SvgImage = Icons.GitHub;
      _linkedIn.ImageOptions.SvgImage = Icons.LinkedIn;
      _copyright.Text = $"\u00A9 {AppInfo.Copyright}";
      _version.Text = $"Version {AppInfo.Version}";

      Server.ImageOptions.SvgImage = Icons.Server;
      Operation.ImageOptions.SvgImage = Icons.Event;
      Session.ImageOptions.SvgImage = Icons.Key;
      BlockedBy.ImageOptions.SvgImage = Blocks.ImageOptions.SvgImage = Icons.Lock;
      Databases.ImageOptions.SvgImage = Icons.DatabaseGroup;
      Indexes.ImageOptions.SvgImage = Icons.Indexes;
      CurrentSize.ImageOptions.SvgImage = PagesCount.ImageOptions.SvgImage = Icons.Reads;
      SavedSpace.ImageOptions.SvgImage = Icons.CompactPlan;
      Errors.ImageOptions.SvgImage = Icons.StatusInvalidOutline;
      Elapsed.ImageOptions.SvgImage = TimeLeft.ImageOptions.SvgImage = Icons.Duration;
      Version.ImageOptions.SvgImage = Icons.Version;
      foreach (GridColumn column in view.Columns)
        column.ImageOptions.SvgImageSize = new Size(16, 16);

      GridMethod.Apply(view);
      _iconEdits = new IconEdits(grid);
      _layout = new GridLayout(view, "grid.overview", Settings.Store);
    }

    // What the window's search box looks through
    public GridControl Grid => grid;

    public void FlushLayout() => _layout.Flush();

    #region The open tabs

    // A row: what its tab tells at the moment
    private sealed class Row {

      public readonly Control Page;
      public readonly ServerView Tab; // Null: it is of databases
      private readonly DatabasesView _databases;

      public Row(Control page) {
        Page = page;
        Tab = page as ServerView;
        _databases = page as DatabasesView;
      }

      private RecentHost Host => Tab?.Host ?? _databases.Host;

      public string Server => Host.Server;
      public int? Percent => Tab?.HasWork == true ? Tab.Progress.Percent : (int?)null;
      public string Operation => Tab?.Current?.NameIn(Tab.Host) ?? Tab?.Caption;
      public string TimeLeft => Tab?.TimeLeft is TimeSpan left ? Format.Time(left) : null;
      public long? CurrentSize => Tab?.Current?.PagesCount;
      public string SessionId => Tab?.SessionId is short id ? Tab.OperationTime is TimeSpan time ? $"{id} - {time:hh\\:mm\\:ss}" : $"{id}" : null;
      public string BlockedBy => Tab?.Session is SessionState session && session.BlockedBy != null ? $"{session.BlockedBy} - {session.Waits:hh\\:mm\\:ss}" : null;
      public string Blocks => Tab?.Session is SessionState session && session.Blocks > 0 ? $"{session.Blocks} - {session.BlockedWaits:hh\\:mm\\:ss}" : null;
      public string Databases => Tab == null ? null : string.Join(", ", Tab.Host.Databases);
      public string Indexes => Tab?.Progress.IndexesText;
      public long? PagesCount => Tab?.Progress.IndexesSize;
      public long? PagesCountBefore => Tab?.Progress.SavedSpace;
      public int? Errors => Tab?.Progress.Errors;
      public string Elapsed => Tab == null || Tab.Progress.Duration.ElapsedMilliseconds == 0 ? null : Tab.Progress.Duration.Elapsed.ToString(@"hh\:mm\:ss\.f");
      public string Version => Host.ServerInfo?.ToString();

    }

    private List<Row> _rows = new List<Row>();

    // The open tabs in their order. Called again and again while something runs: the figures are read anew, the current
    // row stays its tab's
    public void ShowTabs(IReadOnlyList<Control> tabs) {
      if (tabs.SequenceEqual(_rows.Select(_ => _.Page))) {
        if (_rows.Count > 0) view.RefreshData();
        return;
      }

      Control current = PageAt(view.FocusedRowHandle);
      _rows = tabs.Select(_ => new Row(_)).ToList();
      grid.DataSource = _rows;

      int row = Enumerable.Range(0, view.DataRowCount).FirstOrDefault(_ => PageAt(_) == current);
      if (_rows.Count > 0) view.FocusedRowHandle = row;
      _recentList.Invalidate();
    }

    private ServerView TabAt(int rowHandle) => (view.GetRow(rowHandle) as Row)?.Tab;

    private Control PageAt(int rowHandle) => (view.GetRow(rowHandle) as Row)?.Page;

    private void OnRowDoubleClick(object sender, EventArgs e) {
      GridHitInfo hit = view.CalcHitInfo(grid.PointToClient(MousePosition));
      if (hit.InRowCell && hit.Column != Commands && PageAt(hit.RowHandle) is Control tab)
        ShowRequested?.Invoke(tab);
    }

    // The command under the pointer; its Name is null when there is none
    private (string Name, SvgImage Icon, Action Run) CommandAt(Point point) {
      GridHitInfo hit = view.CalcHitInfo(point);
      if (!hit.InRowCell || hit.Column != Commands || !(TabAt(hit.RowHandle) is ServerView tab)) return default((string, SvgImage, Action));

      Rectangle cell = ((GridViewInfo)view.GetViewInfo()).GetGridCellInfo(hit.RowHandle, Commands).Bounds;
      var commands = tab.Commands.ToArray();
      return commands.Where((_, i) => Rectangle.Inflate(GridMethod.IconPlace(cell, i, commands.Length), 4, 4).Contains(point)).FirstOrDefault();
    }

    private string _pressed; // The command under the pointer when the button went down

    // The second click of a double one is not for what the first has just turned the commands into
    private void OnGridMouseDown(object sender, MouseEventArgs e) => _pressed = e.Button == MouseButtons.Left && e.Clicks == 1 ? CommandAt(e.Location).Name : null;

    // Let go of on the same command: it runs. Not by RowCellClick, which an inactive window does not get
    private void OnGridMouseUp(object sender, MouseEventArgs e) {
      var command = CommandAt(e.Location);
      if (_pressed != null && command.Name == _pressed)
        command.Run();
      _pressed = null;
    }

    private void OnGridKeyDown(object sender, KeyEventArgs e) {
      if (e.KeyCode != Keys.Enter || !(PageAt(view.FocusedRowHandle) is Control tab)) return;

      ShowRequested?.Invoke(tab);
      e.Handled = true;
    }

    private void OnRowCellEdit(object sender, CustomRowCellEditEventArgs e) {
      if (e.Column == Server && PageAt(e.RowHandle) is Control page)
        e.RepositoryItem = _iconEdits.Of(IconOf(page is DatabasesView));
      if (e.Column != Operation || !(TabAt(e.RowHandle) is ServerView tab)) return;

      SvgImage operation = tab.State == ServerViewState.Fixing ? tab.Current?.FixType.Icon() : null;
      if (operation != null)
        e.RepositoryItem = _iconEdits.Of(operation, IconStep);
      else if (tab.StateIcon is SvgImage state)
        e.RepositoryItem = _iconEdits.Of(state);
    }

    // The name of a command, all the databases, or the queries of the session and of those it blocks or waits for
    private void OnGridTip(object sender, ToolTipControllerGetActiveObjectInfoEventArgs e) {
      GridHitInfo hit = view.CalcHitInfo(e.ControlMousePosition);
      if (CommandAt(e.ControlMousePosition).Name is string command)
        e.Info = new ToolTipControlInfo($"{hit.RowHandle} - {command}", command);
      else if (hit.InRowCell && hit.Column == Databases && TabAt(hit.RowHandle)?.Host.Databases is List<string> databases && databases.Count > 0)
        e.Info = new ToolTipControlInfo($"{hit.RowHandle} - databases", string.Join(", ", databases));
      else if (hit.InRowCell && (hit.Column == Session || hit.Column == BlockedBy || hit.Column == Blocks) && TabAt(hit.RowHandle)?.DescribeSession() is SessionState session)
        e.Info = GridMethod.Tip(grid, $"{hit.RowHandle} - {session.SessionId} - {session.BlockedBy} - {session.BlockedSession}", SqlHighlighter.ToMarkup(session.ToScript(1500)));
    }

    private const int IconStep = 20;

    private void OnCustomDrawCell(object sender, RowCellCustomDrawEventArgs e) {
      if (!(TabAt(e.RowHandle) is ServerView tab)) return;

      // By the editor the cell has got: the work goes on meanwhile, and asked again the tab may be at something else
      if (e.Column == Operation && ((GridCellInfo)e.Cell).Editor is RepositoryItemTextEdit edit && edit.Padding.Left == IconStep && tab.StateIcon != null) {
        e.DefaultDraw();
        GridMethod.DrawIcon(grid, e.Cache, tab.StateIcon, new Rectangle(e.Bounds.X + 3, e.Bounds.Y + (e.Bounds.Height - 16) / 2, 16, 16));
        e.Handled = true;
      }
      if (e.Column != Commands) return;

      e.DefaultDraw();
      var commands = tab.Commands.ToArray();
      for (int i = 0; i < commands.Length; i++)
        GridMethod.DrawIcon(grid, e.Cache, commands[i].Icon, GridMethod.IconPlace(e.Bounds, i, commands.Length));
      e.Handled = true;
    }

    #endregion

    #region Recent connections

    private static readonly Color RecentName = Color.FromArgb(30, 30, 30);
    private static readonly Color RecentDetail = Color.FromArgb(110, 110, 110);
    private static readonly Font RecentNameFont = new Font("Segoe UI", 10F);
    private static readonly Font RecentDetailFont = new Font("Segoe UI", 8.25F);
    private static readonly StringFormat RecentFormat = new StringFormat(StringFormatFlags.NoWrap) {
      LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, HotkeyPrefix = HotkeyPrefix.None
    };

    private const int RecentIndent = 24; // Of the texts, for the icon

    // The row under the pointer (-1: none), drawn highlighted: the list tracks it only while it has the focus
    private int _hotRecent = -1;

    // Newest first; an empty list says what will be listed
    public void ShowRecent(IEnumerable<RecentEntry> entries) {
      _recentList.BeginUpdate();
      try {
        _recentList.Items.Clear();
        foreach (RecentEntry entry in entries)
          _recentList.Items.Add(entry);
      }
      finally {
        _recentList.EndUpdate();
      }

      _recentList.SelectedIndex = -1;
      _recentList.Visible = _recentClear.Visible = _recentList.ItemCount > 0;
      _recentEmpty.Visible = _recentList.ItemCount == 0;
      LayoutRecentList();
    }

    // As high as its rows, down to the footer at most
    private void LayoutRecentList() {
      int room = _footer.Top - 12 - _recentList.Top;
      _recentList.Height = Math.Max(0, Math.Min(_recentList.ItemCount * _recentList.ItemHeight + 2, room));
    }

    private void OnStartPanelResize(object sender, EventArgs e) => LayoutRecentList();

    // In a tab of its kind
    private bool IsOpen(RecentEntry entry) => _rows.Any(_ => (entry.IsDatabases ? (_.Page as DatabasesView)?.Host : _.Tab?.Host)?.SameAs(entry.Host) == true);

    private static SvgImage IconOf(bool isDatabases) => isDatabases ? Icons.DatabaseAudit : Icons.Connect;

    private RecentEntry RecentAt(Point point) {
      int i = _recentList.IndexFromPoint(point);
      return i < 0 ? null : (RecentEntry)_recentList.Items[i];
    }

    private void SetHotRecent(int index) {
      if (index == _hotRecent) return;
      _hotRecent = index;
      _recentList.Invalidate();
    }

    private void OnRecentMouseMove(object sender, MouseEventArgs e) => SetHotRecent(_recentList.IndexFromPoint(e.Location));
    private void OnRecentMouseLeave(object sender, EventArgs e) => SetHotRecent(-1);

    // A left click connects, a right click shows the menu
    private void OnRecentMouseClick(object sender, MouseEventArgs e) {
      RecentEntry entry = RecentAt(e.Location);
      if (entry == null) return;

      if (e.Button == MouseButtons.Left)
        RecentRequested?.Invoke(entry);
      else if (e.Button == MouseButtons.Right)
        MenuManagerHelper.ShowMenu(RecentMenu(entry), _recentList.LookAndFeel, null, _recentList, e.Location);
    }

    private DXPopupMenu RecentMenu(RecentEntry entry) {
      DXPopupMenu menu = new DXPopupMenu();
      menu.Items.Add(IsOpen(entry) ? "Show" : "Connect", IconOf(entry.IsDatabases), () => RecentRequested?.Invoke(entry));
      menu.Items.Add("Remove from list", Icons.Close, () => RecentRemoveRequested?.Invoke(entry), true);
      return menu;
    }

    // Enter connects to the current row's server, Delete removes it
    private void OnRecentKeyDown(object sender, KeyEventArgs e) {
      if (!(_recentList.SelectedItem is RecentEntry entry)) return;

      if (e.KeyCode == Keys.Enter)
        RecentRequested?.Invoke(entry);
      else if (e.KeyCode == Keys.Delete)
        RecentRemoveRequested?.Invoke(entry);
      else
        return;
      e.Handled = true;
    }

    private void OnRecentClearClick(object sender, EventArgs e) => RecentClearRequested?.Invoke();

    private void OnRecentTip(object sender, ToolTipControllerGetActiveObjectInfoEventArgs e) {
      if (e.SelectedControl != _recentList || !(RecentAt(e.ControlMousePosition) is RecentEntry entry)) return;

      RecentHost host = entry.Host;
      string text = $"{host.Caption}\n{(entry.IsDatabases ? "All the databases" : "Maintenance of indexes")}";
      if (entry.AtUtc is DateTime connected)
        text += $"\nConnected {connected.ToLocalTime().ToString("d MMM yyyy, HH:mm", CultureInfo.InvariantCulture)}";
      if (host.Databases.Count > 0 && !entry.IsDatabases)
        text += $"\nDatabases: {string.Join(", ", host.Databases.Take(10))}{(host.Databases.Count > 10 ? "..." : "")}";
      if (IsOpen(entry))
        text += "\nOpen in a tab";
      e.Info = new ToolTipControlInfo(entry, text);
    }

    // What it was opened for by the icon, the server (a grey dot on its right when open in a tab), under it who signs in and when it was connected to last
    private void OnRecentDrawItem(object sender, ListBoxDrawItemEventArgs e) {
      if (!(e.Item is RecentEntry entry)) return;

      RecentHost host = entry.Host;
      Rectangle b = e.Bounds;
      e.Cache.FillRectangle(_recentList.Appearance.BackColor, b);
      if (e.Index == _hotRecent || ((e.State & DrawItemState.Selected) != 0 && _recentList.Focused)) {
        SkinElementInfo button = new SkinElementInfo(CommonSkins.GetSkin(_recentList.LookAndFeel)[CommonSkins.SkinButton], b) { State = ObjectState.Hot, ImageIndex = 1 };
        ObjectPainter.DrawObject(e.Cache, SkinElementPainter.Default, button);
      }

      string detail = entry.AtUtc is DateTime connected ? $"{Format.When(connected.ToLocalTime(), DateTime.Now)}, {host.Who}" : host.Who;
      Rectangle name = new Rectangle(b.X + 6 + RecentIndent, b.Y + 3, b.Width - 24 - RecentIndent, 19);
      e.Cache.DrawSvgImage(IconOf(entry.IsDatabases), new Rectangle(b.X + 6, b.Y + (b.Height - 16) / 2, 16, 16), SvgPaletteHelper.GetSvgPalette(_recentList.LookAndFeel, ObjectState.Normal));
      e.Cache.DrawString(host.Server, RecentNameFont, e.Cache.GetSolidBrush(RecentName), name, RecentFormat);
      e.Cache.DrawString(detail, RecentDetailFont, e.Cache.GetSolidBrush(RecentDetail), new Rectangle(b.X + 6 + RecentIndent, b.Y + 21, b.Width - 10 - RecentIndent, 16), RecentFormat);

      if (IsOpen(entry)) {
        Graphics g = e.Cache.Graphics;
        SmoothingMode smoothing = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.FillEllipse(e.Cache.GetSolidBrush(RecentDetail), b.Right - 14, name.Top + name.Height / 2 - 3, 7, 7);
        g.SmoothingMode = smoothing;
      }
      e.Handled = true;
    }

    #endregion

    #region Start panel

    private void OnConnectClick(object sender, EventArgs e) => ConnectRequested?.Invoke();
    private void OnDatabasesClick(object sender, EventArgs e) => DatabasesRequested?.Invoke();
    private void OnSettingsClick(object sender, EventArgs e) => SettingsRequested?.Invoke();

    public void OpenProject() => Dialogs.OpenLink(this, GitHubUrl);

    private void OnGitHubClick(object sender, EventArgs e) => OpenProject();
    private void OnLinkedInClick(object sender, EventArgs e) => Dialogs.OpenLink(this, LinkedInUrl);
    private void OnVersionClick(object sender, EventArgs e) => Dialogs.OpenLink(this, GitHubUrl + "/releases");

    // A button's shortcut (its Tag) in grey on its right
    private void OnButtonPaint(object sender, PaintEventArgs e) {
      Control button = (Control)sender;
      if (button.Tag is string keys)
        TextRenderer.DrawText(e.Graphics, keys, RecentDetailFont, new Rectangle(0, 0, button.Width - 10, button.Height), RecentDetail,
                              TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
    }

    #endregion

  }

}
