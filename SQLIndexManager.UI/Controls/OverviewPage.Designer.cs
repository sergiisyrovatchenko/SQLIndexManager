namespace SQLIndexManager
{
    partial class OverviewPage
    {
        // Required designer variable.
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        // Required method for Designer support - do not modify the contents of this method with the code editor.
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule2 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar2 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            this._startPanel = new DevExpress.XtraEditors.PanelControl();
            this._logo = new DevExpress.XtraEditors.PictureEdit();
            this._logoTitle = new DevExpress.XtraEditors.LabelControl();
            this._logoSubtitle = new DevExpress.XtraEditors.LabelControl();
            this._connectButton = new DevExpress.XtraEditors.SimpleButton();
            this._databasesButton = new DevExpress.XtraEditors.SimpleButton();
            this._settingsButton = new DevExpress.XtraEditors.SimpleButton();
            this._recentHeader = new DevExpress.XtraEditors.LabelControl();
            this._recentClear = new DevExpress.XtraEditors.LabelControl();
            this._recentList = new DevExpress.XtraEditors.ListBoxControl();
            this._recentTips = new DevExpress.Utils.ToolTipController(this.components);
            this._recentEmpty = new DevExpress.XtraEditors.LabelControl();
            this._footer = new DevExpress.XtraEditors.PanelControl();
            this._footerLine = new DevExpress.XtraEditors.PanelControl();
            this._copyright = new DevExpress.XtraEditors.LabelControl();
            this._version = new DevExpress.XtraEditors.LabelControl();
            this._gitHub = new DevExpress.XtraEditors.LabelControl();
            this._linkedIn = new DevExpress.XtraEditors.LabelControl();
            this._startPanelEdge = new DevExpress.XtraEditors.PanelControl();
            this._gridTips = new DevExpress.Utils.ToolTipController(this.components);
            this._gridPanel = new DevExpress.XtraEditors.PanelControl();
            this.grid = new DevExpress.XtraGrid.GridControl();
            this.view = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.Commands = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Server = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Percent = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Operation = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CurrentSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Session = new DevExpress.XtraGrid.Columns.GridColumn();
            this.BlockedBy = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Blocks = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Elapsed = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TimeLeft = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Databases = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Indexes = new DevExpress.XtraGrid.Columns.GridColumn();
            this.PagesCount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.SavedSpace = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Errors = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Version = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this._startPanel)).BeginInit();
            this._startPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._logo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._recentList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._footer)).BeginInit();
            this._footer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._footerLine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._startPanelEdge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridPanel)).BeginInit();
            this._gridPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view)).BeginInit();
            this.SuspendLayout();
            // 
            // _startPanel
            // 
            this._startPanel.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._startPanel.Appearance.Options.UseBackColor = true;
            this._startPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._startPanel.Controls.Add(this._logo);
            this._startPanel.Controls.Add(this._logoTitle);
            this._startPanel.Controls.Add(this._logoSubtitle);
            this._startPanel.Controls.Add(this._connectButton);
            this._startPanel.Controls.Add(this._databasesButton);
            this._startPanel.Controls.Add(this._settingsButton);
            this._startPanel.Controls.Add(this._recentHeader);
            this._startPanel.Controls.Add(this._recentClear);
            this._startPanel.Controls.Add(this._recentList);
            this._startPanel.Controls.Add(this._recentEmpty);
            this._startPanel.Controls.Add(this._footer);
            this._startPanel.Controls.Add(this._startPanelEdge);
            this._startPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this._startPanel.Location = new System.Drawing.Point(0, 0);
            this._startPanel.Name = "_startPanel";
            this._startPanel.Size = new System.Drawing.Size(280, 500);
            this._startPanel.TabIndex = 0;
            this._startPanel.Resize += new System.EventHandler(this.OnStartPanelResize);
            // 
            // _logo
            // 
            this._logo.Location = new System.Drawing.Point(17, 23);
            this._logo.Name = "_logo";
            this._logo.Properties.AllowFocused = false;
            this._logo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this._logo.Properties.Appearance.Options.UseBackColor = true;
            this._logo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._logo.Properties.ReadOnly = true;
            this._logo.Properties.ShowMenu = false;
            this._logo.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this._logo.Size = new System.Drawing.Size(62, 53);
            this._logo.TabIndex = 0;
            // 
            // _logoTitle
            // 
            this._logoTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F);
            this._logoTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this._logoTitle.Appearance.Options.UseFont = true;
            this._logoTitle.Appearance.Options.UseForeColor = true;
            this._logoTitle.Location = new System.Drawing.Point(89, 22);
            this._logoTitle.Name = "_logoTitle";
            this._logoTitle.Size = new System.Drawing.Size(140, 30);
            this._logoTitle.TabIndex = 12;
            this._logoTitle.Text = "Index Manager";
            // 
            // _logoSubtitle
            // 
            this._logoSubtitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._logoSubtitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this._logoSubtitle.Appearance.Options.UseFont = true;
            this._logoSubtitle.Appearance.Options.UseForeColor = true;
            this._logoSubtitle.Location = new System.Drawing.Point(90, 55);
            this._logoSubtitle.Name = "_logoSubtitle";
            this._logoSubtitle.Size = new System.Drawing.Size(85, 17);
            this._logoSubtitle.TabIndex = 13;
            this._logoSubtitle.Text = "for SQL Server";
            // 
            // _connectButton
            // 
            this._connectButton.AllowFocus = false;
            this._connectButton.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._connectButton.Appearance.Options.UseFont = true;
            this._connectButton.Appearance.Options.UseTextOptions = true;
            this._connectButton.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this._connectButton.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this._connectButton.ImageOptions.ImageToTextIndent = 8;
            this._connectButton.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._connectButton.Location = new System.Drawing.Point(14, 105);
            this._connectButton.Name = "_connectButton";
            this._connectButton.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this._connectButton.Size = new System.Drawing.Size(252, 36);
            this._connectButton.TabIndex = 1;
            this._connectButton.Tag = "F2";
            this._connectButton.Text = "Connect to server...";
            this._connectButton.Click += new System.EventHandler(this.OnConnectClick);
            this._connectButton.Paint += new System.Windows.Forms.PaintEventHandler(this.OnButtonPaint);
            // 
            // _databasesButton
            // 
            this._databasesButton.AllowFocus = false;
            this._databasesButton.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._databasesButton.Appearance.Options.UseFont = true;
            this._databasesButton.Appearance.Options.UseTextOptions = true;
            this._databasesButton.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this._databasesButton.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this._databasesButton.ImageOptions.ImageToTextIndent = 8;
            this._databasesButton.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._databasesButton.Location = new System.Drawing.Point(14, 149);
            this._databasesButton.Name = "_databasesButton";
            this._databasesButton.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this._databasesButton.Size = new System.Drawing.Size(252, 36);
            this._databasesButton.TabIndex = 2;
            this._databasesButton.Tag = "F3";
            this._databasesButton.Text = "Explore databases...";
            this._databasesButton.Click += new System.EventHandler(this.OnDatabasesClick);
            this._databasesButton.Paint += new System.Windows.Forms.PaintEventHandler(this.OnButtonPaint);
            // 
            // _settingsButton
            // 
            this._settingsButton.AllowFocus = false;
            this._settingsButton.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._settingsButton.Appearance.Options.UseFont = true;
            this._settingsButton.Appearance.Options.UseTextOptions = true;
            this._settingsButton.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this._settingsButton.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this._settingsButton.ImageOptions.ImageToTextIndent = 8;
            this._settingsButton.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._settingsButton.Location = new System.Drawing.Point(14, 193);
            this._settingsButton.Name = "_settingsButton";
            this._settingsButton.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this._settingsButton.Size = new System.Drawing.Size(252, 36);
            this._settingsButton.TabIndex = 3;
            this._settingsButton.Tag = "F12";
            this._settingsButton.Text = "Settings...";
            this._settingsButton.Click += new System.EventHandler(this.OnSettingsClick);
            this._settingsButton.Paint += new System.Windows.Forms.PaintEventHandler(this.OnButtonPaint);
            // 
            // _recentHeader
            // 
            this._recentHeader.Appearance.Font = new System.Drawing.Font("Segoe UI", 13F);
            this._recentHeader.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this._recentHeader.Appearance.Options.UseFont = true;
            this._recentHeader.Appearance.Options.UseForeColor = true;
            this._recentHeader.Location = new System.Drawing.Point(14, 257);
            this._recentHeader.Name = "_recentHeader";
            this._recentHeader.Size = new System.Drawing.Size(149, 23);
            this._recentHeader.TabIndex = 6;
            this._recentHeader.Text = "Recent connections";
            // 
            // _recentClear
            // 
            this._recentClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this._recentClear.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._recentClear.Location = new System.Drawing.Point(244, 261);
            this._recentClear.Name = "_recentClear";
            this._recentClear.Size = new System.Drawing.Size(0, 13);
            this._recentClear.TabIndex = 7;
            this._recentClear.Click += new System.EventHandler(this.OnRecentClearClick);
            // 
            // _recentList
            // 
            this._recentList.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._recentList.Appearance.Options.UseBackColor = true;
            this._recentList.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._recentList.Cursor = System.Windows.Forms.Cursors.Hand;
            this._recentList.ItemHeight = 40;
            this._recentList.Location = new System.Drawing.Point(8, 287);
            this._recentList.Name = "_recentList";
            this._recentList.Size = new System.Drawing.Size(264, 168);
            this._recentList.TabIndex = 8;
            this._recentList.ToolTipController = this._recentTips;
            this._recentList.DrawItem += new DevExpress.XtraEditors.ListBoxDrawItemEventHandler(this.OnRecentDrawItem);
            this._recentList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnRecentKeyDown);
            this._recentList.MouseClick += new System.Windows.Forms.MouseEventHandler(this.OnRecentMouseClick);
            this._recentList.MouseLeave += new System.EventHandler(this.OnRecentMouseLeave);
            this._recentList.MouseMove += new System.Windows.Forms.MouseEventHandler(this.OnRecentMouseMove);
            // 
            // _recentTips
            // 
            this._recentTips.GetActiveObjectInfo += new DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventHandler(this.OnRecentTip);
            // 
            // _recentEmpty
            // 
            this._recentEmpty.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this._recentEmpty.Appearance.Options.UseForeColor = true;
            this._recentEmpty.Appearance.Options.UseTextOptions = true;
            this._recentEmpty.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this._recentEmpty.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this._recentEmpty.Location = new System.Drawing.Point(14, 310);
            this._recentEmpty.Name = "_recentEmpty";
            this._recentEmpty.Size = new System.Drawing.Size(252, 13);
            this._recentEmpty.TabIndex = 9;
            this._recentEmpty.Text = "The servers you connect to are listed here.";
            // 
            // _footer
            // 
            this._footer.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._footer.Appearance.Options.UseBackColor = true;
            this._footer.AutoSize = true;
            this._footer.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._footer.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._footer.Controls.Add(this._footerLine);
            this._footer.Controls.Add(this._copyright);
            this._footer.Controls.Add(this._version);
            this._footer.Controls.Add(this._gitHub);
            this._footer.Controls.Add(this._linkedIn);
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footer.Location = new System.Drawing.Point(0, 442);
            this._footer.Name = "_footer";
            this._footer.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this._footer.Size = new System.Drawing.Size(279, 58);
            this._footer.TabIndex = 4;
            // 
            // _footerLine
            // 
            this._footerLine.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(218)))), ((int)(((byte)(218)))));
            this._footerLine.Appearance.Options.UseBackColor = true;
            this._footerLine.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._footerLine.Dock = System.Windows.Forms.DockStyle.Top;
            this._footerLine.Location = new System.Drawing.Point(0, 0);
            this._footerLine.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this._footerLine.LookAndFeel.UseDefaultLookAndFeel = false;
            this._footerLine.Name = "_footerLine";
            this._footerLine.Size = new System.Drawing.Size(279, 1);
            this._footerLine.TabIndex = 0;
            // 
            // _copyright
            // 
            this._copyright.Appearance.ForeColor = System.Drawing.SystemColors.WindowText;
            this._copyright.Appearance.Options.UseForeColor = true;
            this._copyright.Location = new System.Drawing.Point(14, 12);
            this._copyright.Name = "_copyright";
            this._copyright.Size = new System.Drawing.Size(114, 13);
            this._copyright.TabIndex = 1;
            this._copyright.Text = "© Sergii Syrovatchenko";
            // 
            // _version
            // 
            this._version.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(99)))), ((int)(((byte)(156)))));
            this._version.Appearance.Options.UseForeColor = true;
            this._version.Cursor = System.Windows.Forms.Cursors.Hand;
            this._version.Location = new System.Drawing.Point(14, 32);
            this._version.Name = "_version";
            this._version.Size = new System.Drawing.Size(64, 13);
            this._version.TabIndex = 2;
            this._version.Text = "Version 0.0.0";
            this._version.Click += new System.EventHandler(this.OnVersionClick);
            // 
            // _gitHub
            // 
            this._gitHub.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this._gitHub.Cursor = System.Windows.Forms.Cursors.Hand;
            this._gitHub.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._gitHub.Location = new System.Drawing.Point(218, 7);
            this._gitHub.Name = "_gitHub";
            this._gitHub.Size = new System.Drawing.Size(24, 24);
            this._gitHub.TabIndex = 3;
            this._gitHub.Click += new System.EventHandler(this.OnGitHubClick);
            // 
            // _linkedIn
            // 
            this._linkedIn.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this._linkedIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this._linkedIn.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._linkedIn.Location = new System.Drawing.Point(242, 7);
            this._linkedIn.Name = "_linkedIn";
            this._linkedIn.Size = new System.Drawing.Size(24, 24);
            this._linkedIn.TabIndex = 4;
            this._linkedIn.Click += new System.EventHandler(this.OnLinkedInClick);
            // 
            // _startPanelEdge
            // 
            this._startPanelEdge.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(218)))), ((int)(((byte)(218)))));
            this._startPanelEdge.Appearance.Options.UseBackColor = true;
            this._startPanelEdge.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._startPanelEdge.Dock = System.Windows.Forms.DockStyle.Right;
            this._startPanelEdge.Location = new System.Drawing.Point(279, 0);
            this._startPanelEdge.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this._startPanelEdge.LookAndFeel.UseDefaultLookAndFeel = false;
            this._startPanelEdge.Name = "_startPanelEdge";
            this._startPanelEdge.Size = new System.Drawing.Size(1, 500);
            this._startPanelEdge.TabIndex = 10;
            // 
            // _gridTips
            // 
            this._gridTips.GetActiveObjectInfo += new DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventHandler(this.OnGridTip);
            // 
            // _gridPanel
            // 
            this._gridPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._gridPanel.Controls.Add(this.grid);
            this._gridPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridPanel.Location = new System.Drawing.Point(280, 0);
            this._gridPanel.Name = "_gridPanel";
            this._gridPanel.Padding = new System.Windows.Forms.Padding(1);
            this._gridPanel.Size = new System.Drawing.Size(520, 500);
            this._gridPanel.TabIndex = 1;
            // 
            // grid
            // 
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(1, 1);
            this.grid.MainView = this.view;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(518, 498);
            this.grid.TabIndex = 0;
            this.grid.ToolTipController = this._gridTips;
            this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.view});
            this.grid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnGridKeyDown);
            this.grid.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnGridMouseDown);
            this.grid.MouseUp += new System.Windows.Forms.MouseEventHandler(this.OnGridMouseUp);
            // 
            // view
            // 
            this.view.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.Commands,
            this.Server,
            this.Percent,
            this.Operation,
            this.CurrentSize,
            this.Session,
            this.BlockedBy,
            this.Blocks,
            this.Elapsed,
            this.TimeLeft,
            this.Databases,
            this.Indexes,
            this.PagesCount,
            this.SavedSpace,
            this.Errors,
            this.Version});
            this.view.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridFormatRule2.Column = this.Percent;
            gridFormatRule2.ColumnApplyTo = this.Elapsed;
            gridFormatRule2.Name = "Percent";
            formatConditionRuleDataBar2.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar2.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar2.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar2.PredefinedName = null;
            gridFormatRule2.Rule = formatConditionRuleDataBar2;
            this.view.FormatRules.Add(gridFormatRule2);
            this.view.GridControl = this.grid;
            this.view.Name = "view";
            this.view.OptionsBehavior.AutoPopulateColumns = false;
            this.view.OptionsBehavior.Editable = false;
            this.view.OptionsCustomization.AllowGroup = false;
            this.view.OptionsFind.AllowFindPanel = false;
            this.view.OptionsFind.FindFilterColumns = "Server;Operation;Databases;Version";
            this.view.OptionsFind.FindMode = DevExpress.XtraEditors.FindMode.Always;
            this.view.OptionsMenu.EnableGroupPanelMenu = false;
            this.view.OptionsMenu.ShowAutoFilterRowItem = false;
            this.view.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.view.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.view.OptionsSelection.EnableAppearanceHideSelection = false;
            this.view.OptionsView.ColumnAutoWidth = false;
            this.view.OptionsView.ShowGroupPanel = false;
            this.view.OptionsView.ShowIndicator = false;
            this.view.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.OnCustomDrawCell);
            this.view.CustomRowCellEdit += new DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventHandler(this.OnRowCellEdit);
            this.view.DoubleClick += new System.EventHandler(this.OnRowDoubleClick);
            // 
            // Commands
            // 
            this.Commands.Caption = " ";
            this.Commands.Name = "Commands";
            this.Commands.OptionsColumn.AllowMove = false;
            this.Commands.OptionsColumn.AllowShowHide = false;
            this.Commands.OptionsColumn.AllowSize = false;
            this.Commands.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.Commands.OptionsColumn.ShowCaption = false;
            this.Commands.OptionsColumn.ShowInCustomizationForm = false;
            this.Commands.OptionsFilter.AllowFilter = false;
            this.Commands.Visible = true;
            this.Commands.VisibleIndex = 0;
            this.Commands.Width = 56;
            // 
            // Server
            // 
            this.Server.Caption = "Server";
            this.Server.FieldName = "Server";
            this.Server.Name = "Server";
            this.Server.Visible = true;
            this.Server.VisibleIndex = 1;
            this.Server.Width = 124;
            // 
            // Percent
            // 
            this.Percent.FieldName = "Percent";
            this.Percent.Name = "Percent";
            this.Percent.OptionsColumn.ShowInCustomizationForm = false;
            // 
            // Operation
            // 
            this.Operation.Caption = "Action";
            this.Operation.FieldName = "Operation";
            this.Operation.Name = "Operation";
            this.Operation.Visible = true;
            this.Operation.VisibleIndex = 3;
            this.Operation.Width = 438;
            // 
            // CurrentSize
            // 
            this.CurrentSize.AppearanceCell.Options.UseTextOptions = true;
            this.CurrentSize.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.CurrentSize.Caption = "Size";
            this.CurrentSize.FieldName = "CurrentSize";
            this.CurrentSize.Name = "CurrentSize";
            this.CurrentSize.Visible = true;
            this.CurrentSize.VisibleIndex = 4;
            this.CurrentSize.Width = 80;
            // 
            // Session
            // 
            this.Session.AppearanceCell.Options.UseTextOptions = true;
            this.Session.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Session.Caption = "Session";
            this.Session.FieldName = "SessionId";
            this.Session.Name = "Session";
            this.Session.Visible = true;
            this.Session.VisibleIndex = 5;
            this.Session.Width = 95;
            // 
            // BlockedBy
            // 
            this.BlockedBy.AppearanceCell.Options.UseTextOptions = true;
            this.BlockedBy.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.BlockedBy.Caption = "Blocked By";
            this.BlockedBy.FieldName = "BlockedBy";
            this.BlockedBy.Name = "BlockedBy";
            this.BlockedBy.Visible = true;
            this.BlockedBy.VisibleIndex = 6;
            this.BlockedBy.Width = 111;
            // 
            // Blocks
            // 
            this.Blocks.AppearanceCell.Options.UseTextOptions = true;
            this.Blocks.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Blocks.Caption = "Blocks";
            this.Blocks.FieldName = "Blocks";
            this.Blocks.Name = "Blocks";
            this.Blocks.Visible = true;
            this.Blocks.VisibleIndex = 7;
            this.Blocks.Width = 95;
            // 
            // Elapsed
            // 
            this.Elapsed.AppearanceCell.Options.UseTextOptions = true;
            this.Elapsed.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Elapsed.Caption = "Progress";
            this.Elapsed.FieldName = "Elapsed";
            this.Elapsed.Name = "Elapsed";
            this.Elapsed.Visible = true;
            this.Elapsed.VisibleIndex = 2;
            this.Elapsed.Width = 90;
            // 
            // TimeLeft
            // 
            this.TimeLeft.AppearanceCell.Options.UseTextOptions = true;
            this.TimeLeft.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.TimeLeft.Caption = "Time Left";
            this.TimeLeft.FieldName = "TimeLeft";
            this.TimeLeft.Name = "TimeLeft";
            this.TimeLeft.Visible = true;
            this.TimeLeft.VisibleIndex = 13;
            this.TimeLeft.Width = 90;
            // 
            // Databases
            // 
            this.Databases.Caption = "Databases";
            this.Databases.FieldName = "Databases";
            this.Databases.Name = "Databases";
            this.Databases.Visible = true;
            this.Databases.VisibleIndex = 8;
            this.Databases.Width = 180;
            // 
            // Indexes
            // 
            this.Indexes.AppearanceCell.Options.UseTextOptions = true;
            this.Indexes.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Indexes.Caption = "Indexes";
            this.Indexes.FieldName = "Indexes";
            this.Indexes.Name = "Indexes";
            this.Indexes.Visible = true;
            this.Indexes.VisibleIndex = 9;
            this.Indexes.Width = 77;
            // 
            // PagesCount
            // 
            this.PagesCount.AppearanceCell.Options.UseTextOptions = true;
            this.PagesCount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.PagesCount.Caption = "Processed";
            this.PagesCount.FieldName = "PagesCount";
            this.PagesCount.Name = "PagesCount";
            this.PagesCount.Visible = true;
            this.PagesCount.VisibleIndex = 10;
            this.PagesCount.Width = 87;
            // 
            // SavedSpace
            // 
            this.SavedSpace.AppearanceCell.Options.UseTextOptions = true;
            this.SavedSpace.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.SavedSpace.Caption = "Saved";
            this.SavedSpace.FieldName = "PagesCountBefore";
            this.SavedSpace.Name = "SavedSpace";
            this.SavedSpace.Visible = true;
            this.SavedSpace.VisibleIndex = 11;
            this.SavedSpace.Width = 80;
            // 
            // Errors
            // 
            this.Errors.AppearanceCell.Options.UseTextOptions = true;
            this.Errors.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.Errors.Caption = "Errors";
            this.Errors.DisplayFormat.FormatString = "{0:#,0;;} ";
            this.Errors.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Errors.FieldName = "Errors";
            this.Errors.Name = "Errors";
            this.Errors.Visible = true;
            this.Errors.VisibleIndex = 12;
            this.Errors.Width = 64;
            // 
            // Version
            // 
            this.Version.Caption = "Version";
            this.Version.FieldName = "Version";
            this.Version.Name = "Version";
            this.Version.Visible = true;
            this.Version.VisibleIndex = 14;
            this.Version.Width = 225;
            // 
            // OverviewPage
            // 
            this.Controls.Add(this._gridPanel);
            this.Controls.Add(this._startPanel);
            this.Name = "OverviewPage";
            this.Size = new System.Drawing.Size(800, 500);
            ((System.ComponentModel.ISupportInitialize)(this._startPanel)).EndInit();
            this._startPanel.ResumeLayout(false);
            this._startPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._logo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._recentList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._footer)).EndInit();
            this._footer.ResumeLayout(false);
            this._footer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._footerLine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._startPanelEdge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridPanel)).EndInit();
            this._gridPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl _gridPanel;
        private DevExpress.XtraGrid.GridControl grid;
        private DevExpress.XtraGrid.Views.Grid.GridView view;
        private DevExpress.XtraGrid.Columns.GridColumn Commands;
        private DevExpress.XtraGrid.Columns.GridColumn Server;
        private DevExpress.XtraGrid.Columns.GridColumn Percent;
        private DevExpress.XtraGrid.Columns.GridColumn Operation;
        private DevExpress.XtraGrid.Columns.GridColumn CurrentSize;
        private DevExpress.XtraGrid.Columns.GridColumn Session;
        private DevExpress.XtraGrid.Columns.GridColumn BlockedBy;
        private DevExpress.XtraGrid.Columns.GridColumn Blocks;
        private DevExpress.XtraGrid.Columns.GridColumn Elapsed;
        private DevExpress.XtraGrid.Columns.GridColumn TimeLeft;
        private DevExpress.XtraGrid.Columns.GridColumn Databases;
        private DevExpress.XtraGrid.Columns.GridColumn Indexes;
        private DevExpress.XtraGrid.Columns.GridColumn PagesCount;
        private DevExpress.XtraGrid.Columns.GridColumn SavedSpace;
        private DevExpress.XtraGrid.Columns.GridColumn Errors;
        private DevExpress.XtraGrid.Columns.GridColumn Version;
        private DevExpress.XtraEditors.PanelControl _startPanel;
        private DevExpress.XtraEditors.PictureEdit _logo;
        private DevExpress.XtraEditors.LabelControl _logoTitle;
        private DevExpress.XtraEditors.LabelControl _logoSubtitle;
        private DevExpress.XtraEditors.SimpleButton _connectButton;
        private DevExpress.XtraEditors.SimpleButton _databasesButton;
    private DevExpress.XtraEditors.SimpleButton _settingsButton;
        private DevExpress.XtraEditors.LabelControl _version;
        private DevExpress.XtraEditors.LabelControl _copyright;
        private DevExpress.XtraEditors.LabelControl _gitHub;
        private DevExpress.XtraEditors.LabelControl _linkedIn;
        private DevExpress.XtraEditors.PanelControl _footer;
        private DevExpress.XtraEditors.PanelControl _footerLine;
        private DevExpress.XtraEditors.LabelControl _recentHeader;
        private DevExpress.XtraEditors.LabelControl _recentClear;
        private DevExpress.XtraEditors.ListBoxControl _recentList;
        private DevExpress.Utils.ToolTipController _recentTips;
        private DevExpress.Utils.ToolTipController _gridTips;
        private DevExpress.XtraEditors.LabelControl _recentEmpty;
        private DevExpress.XtraEditors.PanelControl _startPanelEdge;
    }
}
