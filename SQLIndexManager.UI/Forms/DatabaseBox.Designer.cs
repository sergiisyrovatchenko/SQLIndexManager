namespace SQLIndexManager {
  partial class DatabaseBox {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }

      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
            DevExpress.XtraLayout.LayoutControlGroup layoutControl;
            DevExpress.XtraGrid.GridFormatRule gridFormatRule1 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar1 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule2 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar2 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule3 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar3 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule4 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar4 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule5 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar5 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
            this.searchControl1item = new DevExpress.XtraLayout.LayoutControlItem();
            this.searchControl1 = new DevExpress.XtraEditors.SearchControl();
            this.grid = new DevExpress.XtraGrid.GridControl();
            this.view = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.DatabaseName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.RecoveryModel = new DevExpress.XtraGrid.Columns.GridColumn();
            this.LogReuseWait = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CreateDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TotalSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DataSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DataFreeSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.LogSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.LogFreeSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DatabaseBoxlayoutControl1ConvertedLayout = new DevExpress.XtraLayout.LayoutControl();
            this.buttonRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.buttonOK = new DevExpress.XtraEditors.SimpleButton();
            this.buttonCancel = new DevExpress.XtraEditors.SimpleButton();
            this.griditem = new DevExpress.XtraLayout.LayoutControlItem();
            this.buttonRefreshitem = new DevExpress.XtraLayout.LayoutControlItem();
            this.buttonOKitem = new DevExpress.XtraLayout.LayoutControlItem();
            this.buttonCancelitem = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControl = new DevExpress.XtraLayout.LayoutControlGroup();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(layoutControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchControl1item)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchControl1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DatabaseBoxlayoutControl1ConvertedLayout)).BeginInit();
            this.DatabaseBoxlayoutControl1ConvertedLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.griditem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.buttonRefreshitem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.buttonOKitem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.buttonCancelitem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(emptySpaceItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.AllowCustomizeChildren = false;
            layoutControl.AllowHide = false;
            layoutControl.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            layoutControl.GroupBordersVisible = false;
            layoutControl.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.searchControl1item,
            this.griditem,
            this.buttonRefreshitem,
            this.buttonOKitem,
            this.buttonCancelitem,
            emptySpaceItem1});
            layoutControl.Name = "Root";
            layoutControl.Padding = new DevExpress.XtraLayout.Utils.Padding(10, 10, 5, 8);
            layoutControl.ShowInCustomizationForm = false;
            layoutControl.Size = new System.Drawing.Size(1048, 448);
            layoutControl.TextVisible = false;
            // 
            // searchControl1item
            // 
            this.searchControl1item.Control = this.searchControl1;
            this.searchControl1item.Location = new System.Drawing.Point(75, 409);
            this.searchControl1item.MaxSize = new System.Drawing.Size(223, 26);
            this.searchControl1item.MinSize = new System.Drawing.Size(223, 26);
            this.searchControl1item.Name = "searchControl1item";
            this.searchControl1item.Size = new System.Drawing.Size(223, 26);
            this.searchControl1item.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.searchControl1item.TextVisible = false;
            // 
            // searchControl1
            // 
            this.searchControl1.Client = this.grid;
            this.searchControl1.Location = new System.Drawing.Point(87, 416);
            this.searchControl1.Name = "searchControl1";
            this.searchControl1.Properties.AutoHeight = false;
            this.searchControl1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Repository.ClearButton(),
            new DevExpress.XtraEditors.Repository.SearchButton()});
            this.searchControl1.Properties.Client = this.grid;
            this.searchControl1.Size = new System.Drawing.Size(219, 22);
            this.searchControl1.StyleController = this.DatabaseBoxlayoutControl1ConvertedLayout;
            this.searchControl1.TabIndex = 4;
            // 
            // grid
            // 
            this.grid.Location = new System.Drawing.Point(12, 7);
            this.grid.MainView = this.view;
            this.grid.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1024, 399);
            this.grid.TabIndex = 0;
            this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.view});
            // 
            // view
            // 
            this.view.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Transparent;
            this.view.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.view.Appearance.SelectedRow.BackColor = System.Drawing.Color.Transparent;
            this.view.Appearance.SelectedRow.Options.UseBackColor = true;
            this.view.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.DatabaseName,
            this.RecoveryModel,
            this.LogReuseWait,
            this.CreateDate,
            this.TotalSize,
            this.DataSize,
            this.DataFreeSize,
            this.LogSize,
            this.LogFreeSize});
            this.view.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridFormatRule1.Column = this.DataSize;
            gridFormatRule1.ColumnApplyTo = this.DataSize;
            gridFormatRule1.Name = "DataSize";
            formatConditionRuleDataBar1.AllowNegativeAxis = false;
            formatConditionRuleDataBar1.DrawAxis = false;
            formatConditionRuleDataBar1.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            formatConditionRuleDataBar1.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar1.PredefinedName = null;
            formatConditionRuleDataBar1.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule1.Rule = formatConditionRuleDataBar1;
            gridFormatRule2.Column = this.DataFreeSize;
            gridFormatRule2.ColumnApplyTo = this.DataFreeSize;
            gridFormatRule2.Name = "DataFreeSize";
            formatConditionRuleDataBar2.AllowNegativeAxis = false;
            formatConditionRuleDataBar2.DrawAxis = false;
            formatConditionRuleDataBar2.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            formatConditionRuleDataBar2.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar2.PredefinedName = null;
            formatConditionRuleDataBar2.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule2.Rule = formatConditionRuleDataBar2;
            gridFormatRule3.Column = this.LogSize;
            gridFormatRule3.ColumnApplyTo = this.LogSize;
            gridFormatRule3.Name = "LogSize";
            formatConditionRuleDataBar3.AllowNegativeAxis = false;
            formatConditionRuleDataBar3.DrawAxis = false;
            formatConditionRuleDataBar3.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar3.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            formatConditionRuleDataBar3.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar3.PredefinedName = null;
            formatConditionRuleDataBar3.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule3.Rule = formatConditionRuleDataBar3;
            gridFormatRule4.Column = this.LogFreeSize;
            gridFormatRule4.ColumnApplyTo = this.LogFreeSize;
            gridFormatRule4.Name = "LogFreeSize";
            formatConditionRuleDataBar4.AllowNegativeAxis = false;
            formatConditionRuleDataBar4.DrawAxis = false;
            formatConditionRuleDataBar4.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar4.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            formatConditionRuleDataBar4.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar4.PredefinedName = null;
            formatConditionRuleDataBar4.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule4.Rule = formatConditionRuleDataBar4;
            gridFormatRule5.Column = this.TotalSize;
            gridFormatRule5.ColumnApplyTo = this.TotalSize;
            gridFormatRule5.Name = "TotalSize";
            formatConditionRuleDataBar5.AllowNegativeAxis = false;
            formatConditionRuleDataBar5.DrawAxis = false;
            formatConditionRuleDataBar5.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar5.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            formatConditionRuleDataBar5.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar5.PredefinedName = null;
            formatConditionRuleDataBar5.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule5.Rule = formatConditionRuleDataBar5;
            this.view.FormatRules.Add(gridFormatRule1);
            this.view.FormatRules.Add(gridFormatRule2);
            this.view.FormatRules.Add(gridFormatRule3);
            this.view.FormatRules.Add(gridFormatRule4);
            this.view.FormatRules.Add(gridFormatRule5);
            this.view.GridControl = this.grid;
            this.view.Name = "view";
            this.view.OptionsBehavior.Editable = false;
            this.view.OptionsCustomization.AllowColumnMoving = false;
            this.view.OptionsCustomization.AllowColumnResizing = false;
            this.view.OptionsCustomization.AllowFilter = false;
            this.view.OptionsCustomization.AllowGroup = false;
            this.view.OptionsCustomization.AllowQuickHideColumns = false;
            this.view.OptionsFilter.AllowFilterEditor = false;
            this.view.OptionsFind.AllowFindPanel = false;
            this.view.OptionsFind.FindFilterColumns = "DatabaseName";
            this.view.OptionsFind.FindMode = DevExpress.XtraEditors.FindMode.Always;
            this.view.OptionsFind.FindNullPrompt = "";
            this.view.OptionsFind.ShowClearButton = false;
            this.view.OptionsFind.ShowCloseButton = false;
            this.view.OptionsFind.ShowFindButton = false;
            this.view.OptionsMenu.EnableColumnMenu = false;
            this.view.OptionsSelection.CheckBoxSelectorColumnWidth = 35;
            this.view.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.view.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.view.OptionsSelection.EnableAppearanceHideSelection = false;
            this.view.OptionsSelection.MultiSelect = true;
            this.view.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.view.OptionsSelection.UseIndicatorForSelection = false;
            this.view.OptionsView.ShowGroupPanel = false;
            this.view.OptionsView.ShowIndicator = false;
            this.view.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.TotalSize, DevExpress.Data.ColumnSortOrder.Descending)});
            // 
            // DatabaseName
            // 
            this.DatabaseName.Caption = "Database";
            this.DatabaseName.FieldName = "DatabaseName";
            this.DatabaseName.Name = "DatabaseName";
            this.DatabaseName.Visible = true;
            this.DatabaseName.VisibleIndex = 1;
            this.DatabaseName.Width = 231;
            // 
            // RecoveryModel
            // 
            this.RecoveryModel.Caption = "Recovery Model";
            this.RecoveryModel.FieldName = "RecoveryModel";
            this.RecoveryModel.MaxWidth = 105;
            this.RecoveryModel.MinWidth = 105;
            this.RecoveryModel.Name = "RecoveryModel";
            this.RecoveryModel.Visible = true;
            this.RecoveryModel.VisibleIndex = 2;
            this.RecoveryModel.Width = 105;
            // 
            // LogReuseWait
            // 
            this.LogReuseWait.Caption = "Log Reuse Wait";
            this.LogReuseWait.FieldName = "LogReuseWait";
            this.LogReuseWait.MaxWidth = 110;
            this.LogReuseWait.MinWidth = 110;
            this.LogReuseWait.Name = "LogReuseWait";
            this.LogReuseWait.Visible = true;
            this.LogReuseWait.VisibleIndex = 3;
            this.LogReuseWait.Width = 110;
            // 
            // CreateDate
            // 
            this.CreateDate.AppearanceCell.Options.UseTextOptions = true;
            this.CreateDate.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CreateDate.Caption = "Create Date";
            this.CreateDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.CreateDate.FieldName = "CreateDate";
            this.CreateDate.MaxWidth = 95;
            this.CreateDate.MinWidth = 95;
            this.CreateDate.Name = "CreateDate";
            this.CreateDate.Visible = true;
            this.CreateDate.VisibleIndex = 4;
            this.CreateDate.Width = 95;
            // 
            // TotalSize
            // 
            this.TotalSize.Caption = "Total Size";
            this.TotalSize.FieldName = "TotalSize";
            this.TotalSize.MaxWidth = 100;
            this.TotalSize.MinWidth = 100;
            this.TotalSize.Name = "TotalSize";
            this.TotalSize.Visible = true;
            this.TotalSize.VisibleIndex = 5;
            this.TotalSize.Width = 100;
            // 
            // DataSize
            // 
            this.DataSize.Caption = "Data Size";
            this.DataSize.FieldName = "DataSize";
            this.DataSize.MaxWidth = 100;
            this.DataSize.MinWidth = 100;
            this.DataSize.Name = "DataSize";
            this.DataSize.Visible = true;
            this.DataSize.VisibleIndex = 6;
            this.DataSize.Width = 100;
            // 
            // DataFreeSize
            // 
            this.DataFreeSize.Caption = "Free Size";
            this.DataFreeSize.FieldName = "DataFreeSize";
            this.DataFreeSize.MaxWidth = 90;
            this.DataFreeSize.MinWidth = 90;
            this.DataFreeSize.Name = "DataFreeSize";
            this.DataFreeSize.Visible = true;
            this.DataFreeSize.VisibleIndex = 7;
            this.DataFreeSize.Width = 90;
            // 
            // LogSize
            // 
            this.LogSize.Caption = "Log Size";
            this.LogSize.FieldName = "LogSize";
            this.LogSize.MaxWidth = 100;
            this.LogSize.MinWidth = 100;
            this.LogSize.Name = "LogSize";
            this.LogSize.Visible = true;
            this.LogSize.VisibleIndex = 8;
            this.LogSize.Width = 100;
            // 
            // LogFreeSize
            // 
            this.LogFreeSize.Caption = "Free Size";
            this.LogFreeSize.FieldName = "LogFreeSize";
            this.LogFreeSize.MaxWidth = 90;
            this.LogFreeSize.MinWidth = 90;
            this.LogFreeSize.Name = "LogFreeSize";
            this.LogFreeSize.Visible = true;
            this.LogFreeSize.VisibleIndex = 9;
            this.LogFreeSize.Width = 90;
            // 
            // DatabaseBoxlayoutControl1ConvertedLayout
            // 
            this.DatabaseBoxlayoutControl1ConvertedLayout.Controls.Add(this.searchControl1);
            this.DatabaseBoxlayoutControl1ConvertedLayout.Controls.Add(this.grid);
            this.DatabaseBoxlayoutControl1ConvertedLayout.Controls.Add(this.buttonRefresh);
            this.DatabaseBoxlayoutControl1ConvertedLayout.Controls.Add(this.buttonOK);
            this.DatabaseBoxlayoutControl1ConvertedLayout.Controls.Add(this.buttonCancel);
            this.DatabaseBoxlayoutControl1ConvertedLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DatabaseBoxlayoutControl1ConvertedLayout.Location = new System.Drawing.Point(0, 0);
            this.DatabaseBoxlayoutControl1ConvertedLayout.Name = "DatabaseBoxlayoutControl1ConvertedLayout";
            this.DatabaseBoxlayoutControl1ConvertedLayout.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(968, 152, 650, 400);
            this.DatabaseBoxlayoutControl1ConvertedLayout.Root = layoutControl;
            this.DatabaseBoxlayoutControl1ConvertedLayout.Size = new System.Drawing.Size(1048, 448);
            this.DatabaseBoxlayoutControl1ConvertedLayout.TabIndex = 5;
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.AllowFocus = false;
            this.buttonRefresh.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.buttonRefresh.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.buttonRefresh.Location = new System.Drawing.Point(12, 416);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(71, 22);
            this.buttonRefresh.StyleController = this.DatabaseBoxlayoutControl1ConvertedLayout;
            this.buttonRefresh.TabIndex = 1;
            this.buttonRefresh.Text = "Refresh";
            this.buttonRefresh.Click += new System.EventHandler(this.ButtonRefreshClick);
            // 
            // buttonOK
            // 
            this.buttonOK.AllowFocus = false;
            this.buttonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonOK.Enabled = false;
            this.buttonOK.Location = new System.Drawing.Point(880, 416);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(76, 22);
            this.buttonOK.StyleController = this.DatabaseBoxlayoutControl1ConvertedLayout;
            this.buttonOK.TabIndex = 2;
            this.buttonOK.Text = "OK";
            // 
            // buttonCancel
            // 
            this.buttonCancel.AllowFocus = false;
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(960, 416);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(76, 22);
            this.buttonCancel.StyleController = this.DatabaseBoxlayoutControl1ConvertedLayout;
            this.buttonCancel.TabIndex = 3;
            this.buttonCancel.Text = "Cancel";
            // 
            // griditem
            // 
            this.griditem.Control = this.grid;
            this.griditem.Location = new System.Drawing.Point(0, 0);
            this.griditem.Name = "griditem";
            this.griditem.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 8);
            this.griditem.Size = new System.Drawing.Size(1028, 409);
            this.griditem.TextVisible = false;
            // 
            // buttonRefreshitem
            // 
            this.buttonRefreshitem.Control = this.buttonRefresh;
            this.buttonRefreshitem.Location = new System.Drawing.Point(0, 409);
            this.buttonRefreshitem.MaxSize = new System.Drawing.Size(75, 26);
            this.buttonRefreshitem.MinSize = new System.Drawing.Size(75, 26);
            this.buttonRefreshitem.Name = "buttonRefreshitem";
            this.buttonRefreshitem.Size = new System.Drawing.Size(75, 26);
            this.buttonRefreshitem.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.buttonRefreshitem.TextVisible = false;
            // 
            // buttonOKitem
            // 
            this.buttonOKitem.Control = this.buttonOK;
            this.buttonOKitem.Location = new System.Drawing.Point(868, 409);
            this.buttonOKitem.MaxSize = new System.Drawing.Size(80, 26);
            this.buttonOKitem.MinSize = new System.Drawing.Size(80, 26);
            this.buttonOKitem.Name = "buttonOKitem";
            this.buttonOKitem.Size = new System.Drawing.Size(80, 26);
            this.buttonOKitem.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.buttonOKitem.TextVisible = false;
            // 
            // buttonCancelitem
            // 
            this.buttonCancelitem.Control = this.buttonCancel;
            this.buttonCancelitem.Location = new System.Drawing.Point(948, 409);
            this.buttonCancelitem.MaxSize = new System.Drawing.Size(80, 26);
            this.buttonCancelitem.MinSize = new System.Drawing.Size(80, 26);
            this.buttonCancelitem.Name = "buttonCancelitem";
            this.buttonCancelitem.Size = new System.Drawing.Size(80, 26);
            this.buttonCancelitem.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.buttonCancelitem.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.Location = new System.Drawing.Point(298, 409);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.ShowInCustomizationForm = false;
            emptySpaceItem1.Size = new System.Drawing.Size(570, 26);
            // 
            // DatabaseBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 448);
            this.Controls.Add(this.DatabaseBoxlayoutControl1ConvertedLayout);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.None;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1050, 480);
            this.Name = "DatabaseBox";
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select Databases";
            ((System.ComponentModel.ISupportInitialize)(layoutControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchControl1item)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchControl1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DatabaseBoxlayoutControl1ConvertedLayout)).EndInit();
            this.DatabaseBoxlayoutControl1ConvertedLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.griditem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.buttonRefreshitem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.buttonOKitem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.buttonCancelitem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(emptySpaceItem1)).EndInit();
            this.ResumeLayout(false);

    }

    #endregion

    private DevExpress.XtraEditors.SimpleButton buttonCancel;
    private DevExpress.XtraEditors.SimpleButton buttonOK;
    private DevExpress.XtraEditors.SimpleButton buttonRefresh;
    private DevExpress.XtraGrid.GridControl grid;
    private DevExpress.XtraGrid.Views.Grid.GridView view;
    private DevExpress.XtraGrid.Columns.GridColumn DataSize;
    private DevExpress.XtraGrid.Columns.GridColumn LogSize;
    private DevExpress.XtraGrid.Columns.GridColumn DatabaseName;
    private DevExpress.XtraGrid.Columns.GridColumn RecoveryModel;
    private DevExpress.XtraGrid.Columns.GridColumn LogReuseWait;
    private DevExpress.XtraEditors.SearchControl searchControl1;
    private DevExpress.XtraGrid.Columns.GridColumn LogFreeSize;
    private DevExpress.XtraGrid.Columns.GridColumn DataFreeSize;
    private DevExpress.XtraLayout.LayoutControl DatabaseBoxlayoutControl1ConvertedLayout;
    private DevExpress.XtraLayout.LayoutControlItem searchControl1item;
    private DevExpress.XtraLayout.LayoutControlItem griditem;
    private DevExpress.XtraLayout.LayoutControlItem buttonRefreshitem;
    private DevExpress.XtraLayout.LayoutControlItem buttonOKitem;
    private DevExpress.XtraLayout.LayoutControlItem buttonCancelitem;
    private DevExpress.XtraGrid.Columns.GridColumn CreateDate;
    private DevExpress.XtraGrid.Columns.GridColumn TotalSize;
  }
}