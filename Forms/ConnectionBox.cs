using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using SQLIndexManager.Properties;

namespace SQLIndexManager {

  public partial class ConnectionBox : XtraForm {

    public ConnectionBox() {
      InitializeComponent();

      boxServer.Properties.DataSource = Settings.Hosts;
      UpdateServerInfo(0);
    }

    public Host GetHost() {
      return new Host {
        Server = _server,
        AuthType = _authType,
        User = _user,
        Password = _password,
        Databases = _databases,
        IsUserConnection = true,
        ServerInfo = _serverInfo
      };
    }

    #region Connection

    private CancellationTokenSource _connecting;

    private async void TryOpenConnection() {
      if (_connecting != null) return;

      UpdateControlUsage(false);

      CancellationTokenSource cts = new CancellationTokenSource();
      _connecting = cts;

      SqlConnection connection = Connection.Create(GetHost());
      Exception error = null;

      try {
        await connection.OpenAsync(cts.Token);
      }
      catch (Exception ex) {
        error = ex;
      }

      if (cts.IsCancellationRequested || IsDisposed) {
        connection.Dispose();
        cts.Dispose();
        return;
      }

      _connecting = null;
      cts.Dispose();
      UpdateControlUsage(true);

      if (error != null) {
        connection.Dispose();
        string errorMsg = error.Message.Replace(". ", "." + Environment.NewLine);
        Output.Current.Add("Error", errorMsg);
        XtraMessageBox.Show(this, errorMsg, error.Source, MessageBoxButtons.OK, MessageBoxIcon.Error);
        boxServer.Focus();
        return;
      }

      CheckConnection(connection);
    }

    private void CancelConnection() {
      if (_connecting != null) {
        _connecting.Cancel();
        _connecting = null;
        UpdateControlUsage(true);
        boxServer.Focus();
      }
      else {
        DialogResult = DialogResult.Cancel;
      }
    }

    protected override void OnFormClosed(FormClosedEventArgs e) {
      _connecting?.Cancel();
      _connecting = null;
      base.OnFormClosed(e);
    }

    private void CheckConnection(SqlConnection opened) {
      using (SqlConnection connection = opened) {
        try {
          _serverInfo = QueryEngine.GetServerInfo(connection);
        }
        catch (Exception ex) {
          string errorMsg = ex.Message.Replace(". ", "." + Environment.NewLine);
          Output.Current.Add("Error", errorMsg);
          XtraMessageBox.Show(errorMsg, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
        }
      }

      if (_serverInfo.MajorVersion < ServerVersion.Sql2008) {
        XtraMessageBox.Show(Resources.MinVersionMessage, "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        boxServer.Focus();
      }
      else {
        DialogResult = DialogResult.OK;
      }
    }

    #endregion

    #region Properties

    private string _server {
      get => (string)boxServer.EditValue;
      set => boxServer.EditValue = value;
    }

    private AuthTypes _authType {
      get => (AuthTypes)boxAuthType.SelectedIndex;
      set => boxAuthType.SelectedIndex = (int)value;
    }

    private string _user {
      get => boxUser.Text;
      set => boxUser.Text = value;
    }

    private string _password {
      get => boxPassword.Text;
      set => boxPassword.Text = value;
    }

    private List<string> _databases;
    private ServerInfo _serverInfo;

    #endregion

    #region Controls

    private void ButtonOkClick(object sender, EventArgs e) {
      TryOpenConnection();
    }

    private void ButtonCancelClick(object sender, EventArgs e) {
      CancelConnection();
    }

    private void BoxServerSelectionChanged(object sender, EventArgs e) {
      UpdateServerInfo(boxServer.ItemIndex);
    }

    private void UpdateServerInfo(int index) {
      if (index == -1) return;

      Host host = Settings.Hosts[index];

      _server = host.Server;
      _authType = host.AuthType;
      _user = host.User;
      _password = host.Password;
      _databases = host.Databases;
    }

    private void BoxAuthTypeSelectionChanged(object sender, EventArgs e) {
      bool sqlAuth = (_authType == AuthTypes.Sql);
      boxUser.Enabled =
          boxPassword.Enabled = sqlAuth;

      if (!sqlAuth) {
        _user = _password = null;
      }
      else {
        _user = "sa";
      }
    }

    private void UpdateControlUsage(bool enabled) {
      foreach(Control c in Controls) {
        c.Enabled = enabled;
      }

      progressBar.Visible = !enabled;
      buttonCancel.Enabled = true;

      if (enabled) {
        boxUser.Enabled =
            boxPassword.Enabled = (_authType == AuthTypes.Sql);
      }
    }

    private void EditValueChanged(object sender, EventArgs e) {
      buttonOK.Enabled =
          !string.IsNullOrEmpty(_server) && !(string.IsNullOrEmpty(_user) && _authType == AuthTypes.Sql);
    }

    #endregion

    #region Override Methods

    protected override bool ProcessDialogKey(Keys keyData) {
      if (keyData == Keys.Escape) {
        CancelConnection();
        return true;
      }

      if (keyData == Keys.Enter && buttonOK.Enabled) {
        TryOpenConnection();
        return true;
      }

      return base.ProcessDialogKey(keyData);
    }

    #endregion

  }

}
