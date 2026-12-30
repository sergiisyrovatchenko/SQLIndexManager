using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace SQLIndexManager {

  public sealed partial class ConnectionBox : XtraForm {

    private static readonly Color MutedText = Color.FromArgb(0x6E, 0x6E, 0x6E);

    // Non-null while a connection is being opened
    private CancellationTokenSource _connecting;

    // The login typed in User, kept while Windows authentication shows the Windows user there
    private string _typedLogin = string.Empty;

    // Set while Recent Connections is refilled or set from the fields: its selection is then not the user's choice
    private bool _filling;

    // The connection that was opened, with what its server is
    public RecentHost Host { get; private set; }

    private readonly bool _connectAtOnce;

    public ConnectionBox() : this(null, false) { }

    private readonly bool _isDatabases;

    // Host: the connection to start with, the last one without it. connect: Connect is pressed for the user, unless a password has to be typed
    // isDatabases: to look at all the databases of the server, not to maintain indexes. The timeouts are then only shown, they are those of the settings
    public ConnectionBox(RecentHost host, bool connect, bool isDatabases = false) {
      InitializeComponent();

      _isDatabases = isDatabases;
      IconOptions.SvgImage = isDatabases ? Icons.DatabaseAudit : Icons.Connect;
      _connectTimeout.Enabled = _timeout.Enabled = !isDatabases;
      foreach (LabelControl label in new[] { _historyHeader, _connectionHeader, _optionsHeader, _status })
        label.Appearance.ForeColor = MutedText;

      EditorButton eraser = new EditorButton(ButtonPredefines.Glyph) { ToolTip = "Clear recent connections" };
      eraser.ImageOptions.SvgImage = Icons.Eraser;
      eraser.ImageOptions.SvgImageSize = new Size(16, 16);
      _history.Properties.Buttons.Add(eraser);

      host = host ?? Settings.Hosts.FirstOrDefault() ?? new RecentHost { Server = "localhost" };
      Apply(host);
      FillHistory();
      ShowRemembered();
      SetBusy(false, string.Empty);

      bool needsPassword = host.UsesLogin && _password.Text.Length == 0;
      ActiveControl = connect && needsPassword ? (Control)_password : _server;
      _connectAtOnce = connect && !needsPassword;
    }

    protected override void OnShown(EventArgs e) {
      base.OnShown(e);
      if (_connectAtOnce)
        ConnectAsync();
    }

    #region Connect, Cancel

    // Connect; Cancel while connecting: that stops, the dialog stays open
    private void OnOkClick(object sender, EventArgs e) {
      if (_connecting == null) {
        ConnectAsync();
      }
      else {
        _connecting.Cancel();
        _status.Text = "Cancelling...";
      }
    }

    // Esc: Cancel while connecting, else the dialog closes
    protected override bool ProcessDialogKey(Keys keyData) {
      if (keyData != Keys.Escape) return base.ProcessDialogKey(keyData);

      if (_connecting != null)
        OnOkClick(this, EventArgs.Empty);
      else
        DialogResult = DialogResult.Cancel;
      return true;
    }

    private async void ConnectAsync() {
      if (string.IsNullOrWhiteSpace(_server.Text)) {
        XtraMessageBox.Show(this, "Server name is required.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      RecentHost host = Current();
      CancellationTokenSource connecting = _connecting = new CancellationTokenSource();
      SetBusy(true, $"Connecting to {host.Server}...");

      Exception error = null;
      try {
        host.ServerInfo = await ReadServerInfo(host, connecting.Token);
      }
      catch (Exception ex) {
        error = ex;
      }

      bool cancelled = connecting.IsCancellationRequested;
      _connecting = null;
      connecting.Dispose();
      if (IsDisposed) return;

      if (cancelled) {
        SetBusy(false, "Cancelled.");
      }
      else if (error != null) {
        SetBusy(false, "The connection failed.");
        Output.Add($"Failed to connect: {host.Server}", error.Message);
        XtraMessageBox.Show(this, error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
      else if (host.ServerInfo.MajorVersion < ServerVersion.Sql2008) {
        SetBusy(false, string.Empty);
        XtraMessageBox.Show(this, ServerInfo.NotSupported, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
      else {
        if (_isDatabases)
          host.ExploredUtc = DateTime.UtcNow;
        else
          host.ConnectedUtc = DateTime.UtcNow;
        Host = host;
        DialogResult = DialogResult.OK;
      }
    }

    // Cancelling the token aborts the attempt
    private static async Task<ServerInfo> ReadServerInfo(RecentHost host, CancellationToken token) {
      using (SqlConnection connection = Connection.Create(host)) {
        await connection.OpenAsync(token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        return QueryEngine.GetServerInfo(connection);
      }
    }

    // Closing the window while connecting stops that; the continuation checks IsDisposed
    private void OnFormClosing(object sender, FormClosingEventArgs e) => _connecting?.Cancel();

    // While connecting the fields are locked and Connect turns into Cancel
    private void SetBusy(bool busy, string status) {
      UseWaitCursor = busy;
      _ok.Text = busy ? "Cancel" : "Connect";
      _ok.ImageOptions.SvgImage = busy ? Icons.Cancel : Icons.Connect;
      _props.Enabled = !busy;
      _options.Enabled = !busy;
      _status.Text = status;
    }

    #endregion

    #region The connection

    private void OnAuthChanged(object sender, EventArgs e) => UpdateAuthState();

    // User and Password only for a login of its own; Windows authentication shows the Windows user, greyed
    private void UpdateAuthState() {
      AuthTypes auth = (AuthTypes)_auth.SelectedIndex;
      bool usesLogin = new RecentHost { AuthType = auth }.UsesLogin;

      if (!usesLogin && _login.Enabled)
        _typedLogin = _login.Text.Trim();

      _login.Enabled = _password.Enabled = _rememberPassword.Enabled = usesLogin;
      _login.Text = usesLogin ? _typedLogin : auth == AuthTypes.Windows ? SQLIndexManager.Host.WindowsUser : string.Empty;
    }

    // What the fields say
    private RecentHost Current() {
      RecentHost host = new RecentHost {
        Server = _server.Text.Trim(),
        AuthType = (AuthTypes)_auth.SelectedIndex,
        Encrypt = _encrypt.SelectedIndex == 1,
        TrustCertificate = _trustCert.Checked,
        MultiSubnet = _multiSubnet.Checked,
        ReadOnlyIntent = _readOnlyIntent.Checked,
        ConnectTimeout = _isDatabases ? (int?)null : (int)_connectTimeout.Value,
        CommandTimeout = _isDatabases ? (int?)null : (int)_timeout.Value,
        IsUserConnection = true
      };

      if (host.UsesLogin) {
        host.User = _login.Text.Trim();
        host.Password = _password.Text;
        host.RememberPassword = _rememberPassword.Checked;
      }

      return host;
    }

    private void Apply(RecentHost host) {
      _server.Text = host.Server;
      _typedLogin = host.User ?? string.Empty;
      _login.Enabled = false; // What it shows is of the connection before
      _auth.SelectedIndex = (int)host.AuthType;
      UpdateAuthState();
      _password.Text = host.RememberPassword ? host.Password : string.Empty;
      _rememberPassword.Checked = host.RememberPassword;
      _encrypt.SelectedIndex = host.Encrypt ? 1 : 0;
      _trustCert.Checked = host.TrustCertificate;
      _multiSubnet.Checked = host.MultiSubnet;
      _readOnlyIntent.Checked = host.ReadOnlyIntent;
      _connectTimeout.Value = (_isDatabases ? null : host.ConnectTimeout) ?? Settings.Options.ConnectionTimeout;
      _timeout.Value = (_isDatabases ? null : host.CommandTimeout) ?? Settings.Options.CommandTimeout;
    }

    #endregion

    #region Recent connections

    private RecentHost PickedHistory => _history.EditValue as RecentHost;

    // Recent Connections' list, nothing picked; an empty one says so in the field
    private void FillHistory() {
      RecentHost[] recent = Settings.Hosts.Where(_ => _.IsUserConnection).ToArray();

      _filling = true;
      _history.Properties.Items.BeginUpdate();
      try {
        _history.Properties.Items.Clear();
        foreach (RecentHost host in recent)
          _history.Properties.Items.Add(new ImageComboBoxItem(host.Caption, host));
        _history.EditValue = null;
      }
      finally {
        _history.Properties.Items.EndUpdate();
        _filling = false;
      }
      _history.Properties.NullValuePrompt = recent.Length == 0 ? "No recent connections" : "Pick one to fill the fields below";

      string server = _server.Text;
      _server.Properties.Items.Clear();
      _server.Properties.Items.AddRange(Settings.Hosts.Select(_ => _.Server).Distinct(StringComparer.CurrentCultureIgnoreCase).ToArray());
      _server.Text = server;
    }

    // The connection the fields hold, shown picked when it is a recent one
    private void ShowRemembered() {
      RecentHost current = Current();
      _filling = true;
      try {
        _history.EditValue = _history.Properties.Items.Cast<ImageComboBoxItem>().Select(_ => (RecentHost)_.Value).FirstOrDefault(_ => _.SameAs(current));
      }
      finally {
        _filling = false;
      }
    }

    // A connection picked (the list, or the arrow keys on the closed field) fills the fields below
    private void OnHistoryPicked(object sender, EventArgs e) {
      if (!_filling && PickedHistory != null)
        Apply(PickedHistory);
    }

    // The eraser beside the list: every recent connection forgotten, after a yes
    private void OnHistoryButtonClick(object sender, ButtonPressedEventArgs e) {
      if (e.Button.Kind != ButtonPredefines.Glyph || _history.Properties.Items.Count == 0) return;

      if (Dialogs.Ask(this, Dialogs.ForgetHosts, "Remove", "Cancel"))
        Forget(_ => true);
    }

    // Delete on the closed field: the connection it shows out of the list
    private void OnHistoryKeyDown(object sender, KeyEventArgs e) {
      RecentHost picked = PickedHistory;
      if (e.KeyCode != Keys.Delete || _history.IsPopupOpen || picked == null) return;

      Forget(_ => _ == picked);
      e.Handled = true;
    }

    private void Forget(Predicate<RecentHost> match) {
      Settings.ForgetHosts(match);
      FillHistory();
    }

    #endregion

  }

}
