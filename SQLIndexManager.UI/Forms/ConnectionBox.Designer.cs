namespace SQLIndexManager
{
    partial class ConnectionBox
    {
        // Required designer variable.
        private System.ComponentModel.IContainer components = null;

        // Clean up any resources being used.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Required method for Designer support - do not modify the contents of this method with the code editor.
        private void InitializeComponent()
        {
            this._props = new System.Windows.Forms.TableLayoutPanel();
            this._historyHeader = new DevExpress.XtraEditors.LabelControl();
            this._history = new DevExpress.XtraEditors.ImageComboBoxEdit();
            this._connectionHeader = new DevExpress.XtraEditors.LabelControl();
            this._serverLabel = new DevExpress.XtraEditors.LabelControl();
            this._server = new DevExpress.XtraEditors.ComboBoxEdit();
            this._authLabel = new DevExpress.XtraEditors.LabelControl();
            this._auth = new DevExpress.XtraEditors.ComboBoxEdit();
            this._loginLabel = new DevExpress.XtraEditors.LabelControl();
            this._login = new DevExpress.XtraEditors.TextEdit();
            this._passwordLabel = new DevExpress.XtraEditors.LabelControl();
            this._password = new DevExpress.XtraEditors.TextEdit();
            this._rememberPassword = new DevExpress.XtraEditors.CheckEdit();
            this._options = new System.Windows.Forms.TableLayoutPanel();
            this._optionsHeader = new DevExpress.XtraEditors.LabelControl();
            this._connectTimeoutLabel = new DevExpress.XtraEditors.LabelControl();
            this._connectTimeout = new DevExpress.XtraEditors.SpinEdit();
            this._multiSubnet = new DevExpress.XtraEditors.CheckEdit();
            this._timeoutLabel = new DevExpress.XtraEditors.LabelControl();
            this._timeout = new DevExpress.XtraEditors.SpinEdit();
            this._readOnlyIntent = new DevExpress.XtraEditors.CheckEdit();
            this._encryptLabel = new DevExpress.XtraEditors.LabelControl();
            this._encrypt = new DevExpress.XtraEditors.ComboBoxEdit();
            this._trustCert = new DevExpress.XtraEditors.CheckEdit();
            this._footer = new System.Windows.Forms.TableLayoutPanel();
            this._status = new DevExpress.XtraEditors.LabelControl();
            this._ok = new DevExpress.XtraEditors.SimpleButton();
            this._props.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._history.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._server.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._auth.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._login.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._password.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._rememberPassword.Properties)).BeginInit();
            this._options.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._connectTimeout.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._multiSubnet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._timeout.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._readOnlyIntent.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._encrypt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._trustCert.Properties)).BeginInit();
            this._footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // _props
            // 
            this._props.AutoSize = true;
            this._props.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._props.ColumnCount = 2;
            this._props.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this._props.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._props.Controls.Add(this._historyHeader, 0, 0);
            this._props.Controls.Add(this._history, 0, 1);
            this._props.Controls.Add(this._connectionHeader, 0, 2);
            this._props.Controls.Add(this._serverLabel, 0, 3);
            this._props.Controls.Add(this._server, 1, 3);
            this._props.Controls.Add(this._authLabel, 0, 4);
            this._props.Controls.Add(this._auth, 1, 4);
            this._props.Controls.Add(this._loginLabel, 0, 5);
            this._props.Controls.Add(this._login, 1, 5);
            this._props.Controls.Add(this._passwordLabel, 0, 6);
            this._props.Controls.Add(this._password, 1, 6);
            this._props.Controls.Add(this._rememberPassword, 1, 7);
            this._props.Dock = System.Windows.Forms.DockStyle.Top;
            this._props.Location = new System.Drawing.Point(12, 10);
            this._props.Name = "_props";
            this._props.RowCount = 9;
            this._props.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._props.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._props.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._props.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._props.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._props.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._props.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._props.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._props.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._props.Size = new System.Drawing.Size(416, 210);
            this._props.TabIndex = 0;
            // 
            // _historyHeader
            // 
            this._historyHeader.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this._props.SetColumnSpan(this._historyHeader, 2);
            this._historyHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this._historyHeader.LineLocation = DevExpress.XtraEditors.LineLocation.Center;
            this._historyHeader.LineVisible = true;
            this._historyHeader.Location = new System.Drawing.Point(3, 0);
            this._historyHeader.Margin = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this._historyHeader.Name = "_historyHeader";
            this._historyHeader.Size = new System.Drawing.Size(410, 18);
            this._historyHeader.TabIndex = 0;
            this._historyHeader.Text = "Recent Connections";
            // 
            // _history
            // 
            this._props.SetColumnSpan(this._history, 2);
            this._history.Dock = System.Windows.Forms.DockStyle.Fill;
            this._history.Location = new System.Drawing.Point(3, 25);
            this._history.Name = "_history";
            this._history.Properties.AllowFocused = false;
            this._history.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._history.Properties.DropDownRows = 12;
            this._history.Size = new System.Drawing.Size(410, 20);
            this._history.TabIndex = 1;
            this._history.SelectedIndexChanged += new System.EventHandler(this.OnHistoryPicked);
            this._history.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.OnHistoryButtonClick);
            this._history.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnHistoryKeyDown);
            // 
            // _connectionHeader
            // 
            this._connectionHeader.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this._props.SetColumnSpan(this._connectionHeader, 2);
            this._connectionHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this._connectionHeader.LineLocation = DevExpress.XtraEditors.LineLocation.Center;
            this._connectionHeader.LineVisible = true;
            this._connectionHeader.Location = new System.Drawing.Point(3, 58);
            this._connectionHeader.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this._connectionHeader.Name = "_connectionHeader";
            this._connectionHeader.Size = new System.Drawing.Size(410, 18);
            this._connectionHeader.TabIndex = 2;
            this._connectionHeader.Text = "Connection";
            // 
            // _serverLabel
            // 
            this._serverLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._serverLabel.Location = new System.Drawing.Point(3, 86);
            this._serverLabel.Name = "_serverLabel";
            this._serverLabel.Size = new System.Drawing.Size(32, 13);
            this._serverLabel.TabIndex = 2;
            this._serverLabel.Text = "Server";
            // 
            // _server
            // 
            this._server.Dock = System.Windows.Forms.DockStyle.Fill;
            this._server.Location = new System.Drawing.Point(113, 83);
            this._server.Name = "_server";
            this._server.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._server.Size = new System.Drawing.Size(300, 20);
            this._server.TabIndex = 3;
            // 
            // _authLabel
            // 
            this._authLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._authLabel.Location = new System.Drawing.Point(3, 112);
            this._authLabel.Name = "_authLabel";
            this._authLabel.Size = new System.Drawing.Size(70, 13);
            this._authLabel.TabIndex = 4;
            this._authLabel.Text = "Authentication";
            // 
            // _auth
            // 
            this._auth.Dock = System.Windows.Forms.DockStyle.Fill;
            this._auth.Location = new System.Drawing.Point(113, 109);
            this._auth.Name = "_auth";
            this._auth.Properties.AllowFocused = false;
            this._auth.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._auth.Properties.Items.AddRange(new object[] {
            "Windows Authentication",
            "SQL Server Authentication",
            "Microsoft Entra Password",
            "Microsoft Entra Integrated"});
            this._auth.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this._auth.Size = new System.Drawing.Size(300, 20);
            this._auth.TabIndex = 5;
            this._auth.SelectedIndexChanged += new System.EventHandler(this.OnAuthChanged);
            // 
            // _loginLabel
            // 
            this._loginLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._loginLabel.Location = new System.Drawing.Point(3, 138);
            this._loginLabel.Name = "_loginLabel";
            this._loginLabel.Size = new System.Drawing.Size(22, 13);
            this._loginLabel.TabIndex = 6;
            this._loginLabel.Text = "User";
            // 
            // _login
            // 
            this._login.Dock = System.Windows.Forms.DockStyle.Fill;
            this._login.Location = new System.Drawing.Point(113, 135);
            this._login.Name = "_login";
            this._login.Size = new System.Drawing.Size(300, 20);
            this._login.TabIndex = 7;
            // 
            // _passwordLabel
            // 
            this._passwordLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._passwordLabel.Location = new System.Drawing.Point(3, 164);
            this._passwordLabel.Name = "_passwordLabel";
            this._passwordLabel.Size = new System.Drawing.Size(46, 13);
            this._passwordLabel.TabIndex = 8;
            this._passwordLabel.Text = "Password";
            // 
            // _password
            // 
            this._password.Dock = System.Windows.Forms.DockStyle.Fill;
            this._password.Location = new System.Drawing.Point(113, 161);
            this._password.Name = "_password";
            this._password.Properties.UseSystemPasswordChar = true;
            this._password.Size = new System.Drawing.Size(300, 20);
            this._password.TabIndex = 9;
            // 
            // _rememberPassword
            // 
            this._rememberPassword.Location = new System.Drawing.Point(113, 187);
            this._rememberPassword.Name = "_rememberPassword";
            this._rememberPassword.Properties.AllowFocused = false;
            this._rememberPassword.Properties.AutoWidth = true;
            this._rememberPassword.Properties.Caption = "Remember Password";
            this._rememberPassword.Size = new System.Drawing.Size(123, 20);
            this._rememberPassword.TabIndex = 10;
            // 
            // _options
            // 
            this._options.AutoSize = true;
            this._options.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._options.ColumnCount = 3;
            this._options.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this._options.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39.54248F));
            this._options.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.45752F));
            this._options.Controls.Add(this._optionsHeader, 0, 0);
            this._options.Controls.Add(this._connectTimeoutLabel, 0, 1);
            this._options.Controls.Add(this._connectTimeout, 1, 1);
            this._options.Controls.Add(this._multiSubnet, 2, 1);
            this._options.Controls.Add(this._timeoutLabel, 0, 2);
            this._options.Controls.Add(this._timeout, 1, 2);
            this._options.Controls.Add(this._readOnlyIntent, 2, 2);
            this._options.Controls.Add(this._encryptLabel, 0, 3);
            this._options.Controls.Add(this._encrypt, 1, 3);
            this._options.Controls.Add(this._trustCert, 2, 3);
            this._options.Dock = System.Windows.Forms.DockStyle.Fill;
            this._options.Location = new System.Drawing.Point(12, 220);
            this._options.Name = "_options";
            this._options.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this._options.RowCount = 5;
            this._options.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._options.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._options.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._options.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._options.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._options.Size = new System.Drawing.Size(416, 122);
            this._options.TabIndex = 1;
            // 
            // _optionsHeader
            // 
            this._optionsHeader.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this._options.SetColumnSpan(this._optionsHeader, 3);
            this._optionsHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this._optionsHeader.LineLocation = DevExpress.XtraEditors.LineLocation.Center;
            this._optionsHeader.LineVisible = true;
            this._optionsHeader.Location = new System.Drawing.Point(3, 12);
            this._optionsHeader.Margin = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this._optionsHeader.Name = "_optionsHeader";
            this._optionsHeader.Size = new System.Drawing.Size(410, 18);
            this._optionsHeader.TabIndex = 0;
            this._optionsHeader.Text = "Options";
            // 
            // _connectTimeoutLabel
            // 
            this._connectTimeoutLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._connectTimeoutLabel.Location = new System.Drawing.Point(3, 40);
            this._connectTimeoutLabel.Name = "_connectTimeoutLabel";
            this._connectTimeoutLabel.Size = new System.Drawing.Size(81, 13);
            this._connectTimeoutLabel.TabIndex = 1;
            this._connectTimeoutLabel.Text = "Connect Timeout";
            // 
            // _connectTimeout
            // 
            this._connectTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._connectTimeout.EditValue = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this._connectTimeout.Location = new System.Drawing.Point(113, 37);
            this._connectTimeout.Name = "_connectTimeout";
            this._connectTimeout.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._connectTimeout.Properties.IsFloatValue = false;
            this._connectTimeout.Properties.MaxValue = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this._connectTimeout.Size = new System.Drawing.Size(114, 20);
            this._connectTimeout.TabIndex = 2;
            // 
            // _multiSubnet
            // 
            this._multiSubnet.Location = new System.Drawing.Point(239, 37);
            this._multiSubnet.Margin = new System.Windows.Forms.Padding(9, 3, 3, 3);
            this._multiSubnet.Name = "_multiSubnet";
            this._multiSubnet.Properties.AllowFocused = false;
            this._multiSubnet.Properties.AutoWidth = true;
            this._multiSubnet.Properties.Caption = "Multi Subnet Failover";
            this._multiSubnet.Size = new System.Drawing.Size(123, 20);
            this._multiSubnet.TabIndex = 7;
            // 
            // _timeoutLabel
            // 
            this._timeoutLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._timeoutLabel.Location = new System.Drawing.Point(3, 66);
            this._timeoutLabel.Name = "_timeoutLabel";
            this._timeoutLabel.Size = new System.Drawing.Size(88, 13);
            this._timeoutLabel.TabIndex = 3;
            this._timeoutLabel.Text = "Command Timeout";
            // 
            // _timeout
            // 
            this._timeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._timeout.EditValue = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this._timeout.Location = new System.Drawing.Point(113, 63);
            this._timeout.Name = "_timeout";
            this._timeout.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._timeout.Properties.IsFloatValue = false;
            this._timeout.Properties.MaxValue = new decimal(new int[] {
            86400,
            0,
            0,
            0});
            this._timeout.Size = new System.Drawing.Size(114, 20);
            this._timeout.TabIndex = 4;
            // 
            // _readOnlyIntent
            // 
            this._readOnlyIntent.Location = new System.Drawing.Point(239, 63);
            this._readOnlyIntent.Margin = new System.Windows.Forms.Padding(9, 3, 3, 3);
            this._readOnlyIntent.Name = "_readOnlyIntent";
            this._readOnlyIntent.Properties.AllowFocused = false;
            this._readOnlyIntent.Properties.AutoWidth = true;
            this._readOnlyIntent.Properties.Caption = "Read-Only Intent";
            this._readOnlyIntent.Size = new System.Drawing.Size(107, 20);
            this._readOnlyIntent.TabIndex = 8;
            // 
            // _encryptLabel
            // 
            this._encryptLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._encryptLabel.Location = new System.Drawing.Point(3, 92);
            this._encryptLabel.Name = "_encryptLabel";
            this._encryptLabel.Size = new System.Drawing.Size(37, 13);
            this._encryptLabel.TabIndex = 5;
            this._encryptLabel.Text = "Encrypt";
            // 
            // _encrypt
            // 
            this._encrypt.Dock = System.Windows.Forms.DockStyle.Fill;
            this._encrypt.Location = new System.Drawing.Point(113, 89);
            this._encrypt.Name = "_encrypt";
            this._encrypt.Properties.AllowFocused = false;
            this._encrypt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._encrypt.Properties.Items.AddRange(new object[] {
            "Optional",
            "Mandatory"});
            this._encrypt.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this._encrypt.Size = new System.Drawing.Size(114, 20);
            this._encrypt.TabIndex = 6;
            // 
            // _trustCert
            // 
            this._trustCert.EditValue = true;
            this._trustCert.Location = new System.Drawing.Point(239, 89);
            this._trustCert.Margin = new System.Windows.Forms.Padding(9, 3, 3, 3);
            this._trustCert.Name = "_trustCert";
            this._trustCert.Properties.AllowFocused = false;
            this._trustCert.Properties.AutoWidth = true;
            this._trustCert.Properties.Caption = "Trust Server Certificate";
            this._trustCert.Size = new System.Drawing.Size(136, 20);
            this._trustCert.TabIndex = 9;
            // 
            // _footer
            // 
            this._footer.AutoSize = true;
            this._footer.ColumnCount = 2;
            this._footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this._footer.Controls.Add(this._status, 0, 0);
            this._footer.Controls.Add(this._ok, 1, 0);
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footer.Location = new System.Drawing.Point(12, 342);
            this._footer.Name = "_footer";
            this._footer.Padding = new System.Windows.Forms.Padding(0, 8, 0, 12);
            this._footer.RowCount = 1;
            this._footer.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._footer.Size = new System.Drawing.Size(416, 52);
            this._footer.TabIndex = 2;
            // 
            // _status
            // 
            this._status.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this._status.Location = new System.Drawing.Point(298, 17);
            this._status.Margin = new System.Windows.Forms.Padding(3, 0, 12, 0);
            this._status.Name = "_status";
            this._status.Size = new System.Drawing.Size(0, 13);
            this._status.TabIndex = 0;
            // 
            // _ok
            // 
            this._ok.Location = new System.Drawing.Point(313, 11);
            this._ok.Name = "_ok";
            this._ok.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this._ok.Size = new System.Drawing.Size(100, 26);
            this._ok.TabIndex = 1;
            this._ok.Text = "Connect";
            this._ok.Click += new System.EventHandler(this.OnOkClick);
            // 
            // ConnectionBox
            // 
            this.AcceptButton = this._ok;
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 394);
            this.Controls.Add(this._options);
            this.Controls.Add(this._props);
            this.Controls.Add(this._footer);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.None;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConnectionBox";
            this.Padding = new System.Windows.Forms.Padding(12, 10, 12, 0);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New Connection";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OnFormClosing);
            this._props.ResumeLayout(false);
            this._props.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._history.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._server.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._auth.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._login.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._password.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._rememberPassword.Properties)).EndInit();
            this._options.ResumeLayout(false);
            this._options.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._connectTimeout.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._multiSubnet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._timeout.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._readOnlyIntent.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._encrypt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._trustCert.Properties)).EndInit();
            this._footer.ResumeLayout(false);
            this._footer.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _props;
        private System.Windows.Forms.TableLayoutPanel _options;
        private DevExpress.XtraEditors.LabelControl _historyHeader;
        private DevExpress.XtraEditors.LabelControl _connectionHeader;
        private DevExpress.XtraEditors.ImageComboBoxEdit _history;
        private DevExpress.XtraEditors.LabelControl _serverLabel;
        private DevExpress.XtraEditors.ComboBoxEdit _server;
        private DevExpress.XtraEditors.LabelControl _authLabel;
        private DevExpress.XtraEditors.ComboBoxEdit _auth;
        private DevExpress.XtraEditors.LabelControl _loginLabel;
        private DevExpress.XtraEditors.TextEdit _login;
        private DevExpress.XtraEditors.LabelControl _passwordLabel;
        private DevExpress.XtraEditors.TextEdit _password;
        private DevExpress.XtraEditors.CheckEdit _rememberPassword;
        private DevExpress.XtraEditors.LabelControl _encryptLabel;
        private DevExpress.XtraEditors.ComboBoxEdit _encrypt;
        private DevExpress.XtraEditors.CheckEdit _trustCert;
        private DevExpress.XtraEditors.LabelControl _optionsHeader;
        private DevExpress.XtraEditors.LabelControl _connectTimeoutLabel;
        private DevExpress.XtraEditors.SpinEdit _connectTimeout;
        private DevExpress.XtraEditors.LabelControl _timeoutLabel;
        private DevExpress.XtraEditors.SpinEdit _timeout;
        private DevExpress.XtraEditors.CheckEdit _multiSubnet;
        private DevExpress.XtraEditors.CheckEdit _readOnlyIntent;
        private System.Windows.Forms.TableLayoutPanel _footer;
        private DevExpress.XtraEditors.LabelControl _status;
        private DevExpress.XtraEditors.SimpleButton _ok;
    }
}
