namespace SQLIndexManager {
  partial class ServerView {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
      if (disposing) {
        Release();
        components?.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraGrid.Columns.GridColumn Fragmentation;
            DevExpress.XtraGrid.Columns.GridColumn PagesCount;
            DevExpress.XtraGrid.Columns.GridColumn RowsCount;
            DevExpress.XtraGrid.Columns.GridColumn SchemaName;
            DevExpress.XtraGrid.Columns.GridColumn ObjectName;
            DevExpress.XtraGrid.Columns.GridColumn FileGroupName;
            DevExpress.XtraGrid.Columns.GridColumn IndexName;
            DevExpress.XtraGrid.Columns.GridColumn IndexType;
            DevExpress.XtraGrid.Columns.GridColumn PartitionNumber;
            DevExpress.XtraGrid.Columns.GridColumn IndexStats;
            DevExpress.XtraGrid.Columns.GridColumn TotalUpdates;
            DevExpress.XtraGrid.Columns.GridColumn LastUsage;
            DevExpress.XtraGrid.Columns.GridColumn FixType;
            DevExpress.XtraGrid.Columns.GridColumn Progress;
            DevExpress.XtraGrid.Columns.GridColumn UnusedPagesCount;
            DevExpress.XtraGrid.Columns.GridColumn Compression;
            DevExpress.XtraGrid.Columns.GridColumn DatabaseName;
            DevExpress.XtraGrid.Columns.GridColumn SavedSpace;
            DevExpress.XtraGrid.Columns.GridColumn FillFactor;
            DevExpress.XtraGrid.Columns.GridColumn IsPK;
            DevExpress.XtraGrid.Columns.GridColumn IsUnique;
            DevExpress.XtraGrid.Columns.GridColumn IsFiltered;
            DevExpress.XtraGrid.Columns.GridColumn IsPartitioned;
            DevExpress.XtraGrid.Columns.GridColumn TotalSeeks;
            DevExpress.XtraGrid.Columns.GridColumn TotalScans;
            DevExpress.XtraGrid.Columns.GridColumn TotalLookups;
            DevExpress.XtraGrid.Columns.GridColumn IndexColumns;
            DevExpress.XtraGrid.Columns.GridColumn IncludedColumns;
            DevExpress.XtraGrid.Columns.GridColumn Warning;
            DevExpress.XtraGrid.Columns.GridColumn PageSpaceUsed;
            DevExpress.XtraGrid.Columns.GridColumn Duration;
            DevExpress.XtraGrid.Columns.GridColumn Error;
            DevExpress.XtraGrid.Columns.GridColumn CreateDate;
            DevExpress.XtraGrid.Columns.GridColumn ModifyDate;
            DevExpress.XtraGrid.Columns.GridColumn LastRead;
            DevExpress.XtraGrid.Columns.GridColumn LastWrite;
            DevExpress.XtraGrid.Columns.GridColumn StatsSampled;
            DevExpress.XtraGrid.Columns.GridColumn IsNoRecompute;
            DevExpress.XtraGrid.Columns.GridColumn RowsSampled;
            DevExpress.XtraGrid.GridFormatRule gridFormatRule2 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar1 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule3 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar2 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule4 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar3 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule5 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar4 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule6 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar5 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule7 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar6 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule8 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar7 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule9 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar8 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule10 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar9 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule11 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar10 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule12 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar11 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule13 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleDataBar formatConditionRuleDataBar12 = new DevExpress.XtraEditors.FormatConditionRuleDataBar();
            this.popupIndexOperation = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.textProgress = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.grid = new DevExpress.XtraGrid.GridControl();
            this.view = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridToolTipController = new DevExpress.Utils.ToolTipController(this.components);
            Fragmentation = new DevExpress.XtraGrid.Columns.GridColumn();
            PagesCount = new DevExpress.XtraGrid.Columns.GridColumn();
            RowsCount = new DevExpress.XtraGrid.Columns.GridColumn();
            SchemaName = new DevExpress.XtraGrid.Columns.GridColumn();
            ObjectName = new DevExpress.XtraGrid.Columns.GridColumn();
            FileGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            IndexName = new DevExpress.XtraGrid.Columns.GridColumn();
            IndexType = new DevExpress.XtraGrid.Columns.GridColumn();
            PartitionNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            IndexStats = new DevExpress.XtraGrid.Columns.GridColumn();
            TotalUpdates = new DevExpress.XtraGrid.Columns.GridColumn();
            LastUsage = new DevExpress.XtraGrid.Columns.GridColumn();
            FixType = new DevExpress.XtraGrid.Columns.GridColumn();
            Progress = new DevExpress.XtraGrid.Columns.GridColumn();
            UnusedPagesCount = new DevExpress.XtraGrid.Columns.GridColumn();
            Compression = new DevExpress.XtraGrid.Columns.GridColumn();
            DatabaseName = new DevExpress.XtraGrid.Columns.GridColumn();
            SavedSpace = new DevExpress.XtraGrid.Columns.GridColumn();
            FillFactor = new DevExpress.XtraGrid.Columns.GridColumn();
            IsPK = new DevExpress.XtraGrid.Columns.GridColumn();
            IsUnique = new DevExpress.XtraGrid.Columns.GridColumn();
            IsFiltered = new DevExpress.XtraGrid.Columns.GridColumn();
            IsPartitioned = new DevExpress.XtraGrid.Columns.GridColumn();
            TotalSeeks = new DevExpress.XtraGrid.Columns.GridColumn();
            TotalScans = new DevExpress.XtraGrid.Columns.GridColumn();
            TotalLookups = new DevExpress.XtraGrid.Columns.GridColumn();
            IndexColumns = new DevExpress.XtraGrid.Columns.GridColumn();
            IncludedColumns = new DevExpress.XtraGrid.Columns.GridColumn();
            Warning = new DevExpress.XtraGrid.Columns.GridColumn();
            PageSpaceUsed = new DevExpress.XtraGrid.Columns.GridColumn();
            Duration = new DevExpress.XtraGrid.Columns.GridColumn();
            Error = new DevExpress.XtraGrid.Columns.GridColumn();
            CreateDate = new DevExpress.XtraGrid.Columns.GridColumn();
            ModifyDate = new DevExpress.XtraGrid.Columns.GridColumn();
            LastRead = new DevExpress.XtraGrid.Columns.GridColumn();
            LastWrite = new DevExpress.XtraGrid.Columns.GridColumn();
            StatsSampled = new DevExpress.XtraGrid.Columns.GridColumn();
            IsNoRecompute = new DevExpress.XtraGrid.Columns.GridColumn();
            RowsSampled = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.popupIndexOperation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textProgress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view)).BeginInit();
            this.SuspendLayout();
            // 
            // Fragmentation
            // 
            Fragmentation.Caption = "Fragmentation";
            Fragmentation.FieldName = "Fragmentation";
            Fragmentation.MaxWidth = 103;
            Fragmentation.MinWidth = 103;
            Fragmentation.Name = "Fragmentation";
            Fragmentation.OptionsColumn.AllowEdit = false;
            Fragmentation.OptionsColumn.AllowFocus = false;
            Fragmentation.OptionsColumn.AllowShowHide = false;
            Fragmentation.OptionsColumn.AllowSize = false;
            Fragmentation.OptionsFilter.AllowAutoFilter = false;
            Fragmentation.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            Fragmentation.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            Fragmentation.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            Fragmentation.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            Fragmentation.UnboundType = DevExpress.Data.UnboundColumnType.String;
            Fragmentation.Visible = true;
            Fragmentation.VisibleIndex = 8;
            Fragmentation.Width = 103;
            // 
            // PagesCount
            // 
            PagesCount.Caption = "Index Size";
            PagesCount.FieldName = "PagesCount";
            PagesCount.MaxWidth = 90;
            PagesCount.MinWidth = 90;
            PagesCount.Name = "PagesCount";
            PagesCount.OptionsColumn.AllowEdit = false;
            PagesCount.OptionsColumn.AllowFocus = false;
            PagesCount.OptionsColumn.AllowShowHide = false;
            PagesCount.OptionsColumn.AllowSize = false;
            PagesCount.OptionsFilter.AllowAutoFilter = false;
            PagesCount.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            PagesCount.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            PagesCount.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            PagesCount.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            PagesCount.Visible = true;
            PagesCount.VisibleIndex = 9;
            PagesCount.Width = 90;
            // 
            // RowsCount
            // 
            RowsCount.Caption = "Rows";
            RowsCount.FieldName = "RowsCount";
            RowsCount.MaxWidth = 100;
            RowsCount.MinWidth = 100;
            RowsCount.Name = "RowsCount";
            RowsCount.OptionsColumn.AllowEdit = false;
            RowsCount.OptionsColumn.AllowFocus = false;
            RowsCount.OptionsColumn.AllowSize = false;
            RowsCount.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            RowsCount.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            RowsCount.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            RowsCount.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            RowsCount.Visible = true;
            RowsCount.VisibleIndex = 11;
            RowsCount.Width = 100;
            // 
            // SchemaName
            // 
            SchemaName.Caption = "Schema";
            SchemaName.FieldName = "SchemaName";
            SchemaName.MaxWidth = 250;
            SchemaName.MinWidth = 60;
            SchemaName.Name = "SchemaName";
            SchemaName.OptionsColumn.AllowEdit = false;
            SchemaName.OptionsColumn.AllowFocus = false;
            SchemaName.OptionsColumn.AllowShowHide = false;
            SchemaName.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            SchemaName.Visible = true;
            SchemaName.VisibleIndex = 3;
            SchemaName.Width = 60;
            // 
            // ObjectName
            // 
            ObjectName.Caption = "Object";
            ObjectName.FieldName = "ObjectName";
            ObjectName.MaxWidth = 700;
            ObjectName.MinWidth = 120;
            ObjectName.Name = "ObjectName";
            ObjectName.OptionsColumn.AllowEdit = false;
            ObjectName.OptionsColumn.AllowFocus = false;
            ObjectName.OptionsColumn.AllowShowHide = false;
            ObjectName.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            ObjectName.Visible = true;
            ObjectName.VisibleIndex = 4;
            ObjectName.Width = 155;
            // 
            // FileGroupName
            // 
            FileGroupName.Caption = "File Group";
            FileGroupName.FieldName = "FileGroupName";
            FileGroupName.MaxWidth = 200;
            FileGroupName.MinWidth = 78;
            FileGroupName.Name = "FileGroupName";
            FileGroupName.OptionsColumn.AllowEdit = false;
            FileGroupName.OptionsColumn.AllowFocus = false;
            FileGroupName.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            FileGroupName.Width = 78;
            // 
            // IndexName
            // 
            IndexName.Caption = "Index";
            IndexName.FieldName = "IndexName";
            IndexName.MaxWidth = 800;
            IndexName.MinWidth = 150;
            IndexName.Name = "IndexName";
            IndexName.OptionsColumn.AllowEdit = false;
            IndexName.OptionsColumn.AllowFocus = false;
            IndexName.OptionsColumn.AllowShowHide = false;
            IndexName.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            IndexName.Visible = true;
            IndexName.VisibleIndex = 5;
            IndexName.Width = 210;
            // 
            // IndexType
            // 
            IndexType.Caption = "Type";
            IndexType.FieldName = "IndexType";
            IndexType.MaxWidth = 250;
            IndexType.MinWidth = 80;
            IndexType.Name = "IndexType";
            IndexType.OptionsColumn.AllowEdit = false;
            IndexType.OptionsColumn.AllowFocus = false;
            IndexType.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            IndexType.Visible = true;
            IndexType.VisibleIndex = 6;
            IndexType.Width = 100;
            // 
            // PartitionNumber
            // 
            PartitionNumber.AppearanceCell.Options.UseTextOptions = true;
            PartitionNumber.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            PartitionNumber.Caption = "Partition";
            PartitionNumber.FieldName = "PartitionNumber";
            PartitionNumber.MaxWidth = 60;
            PartitionNumber.MinWidth = 60;
            PartitionNumber.Name = "PartitionNumber";
            PartitionNumber.OptionsColumn.AllowEdit = false;
            PartitionNumber.OptionsColumn.AllowFocus = false;
            PartitionNumber.OptionsColumn.AllowShowHide = false;
            PartitionNumber.OptionsColumn.AllowSize = false;
            PartitionNumber.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            PartitionNumber.Visible = true;
            PartitionNumber.VisibleIndex = 7;
            PartitionNumber.Width = 60;
            // 
            // IndexStats
            // 
            IndexStats.AppearanceCell.Options.UseTextOptions = true;
            IndexStats.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            IndexStats.Caption = "Statistics";
            IndexStats.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            IndexStats.FieldName = "IndexStats";
            IndexStats.MaxWidth = 104;
            IndexStats.MinWidth = 104;
            IndexStats.Name = "IndexStats";
            IndexStats.OptionsColumn.AllowEdit = false;
            IndexStats.OptionsColumn.AllowFocus = false;
            IndexStats.OptionsColumn.AllowSize = false;
            IndexStats.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.DateSmart;
            IndexStats.Visible = true;
            IndexStats.VisibleIndex = 12;
            IndexStats.Width = 104;
            // 
            // TotalUpdates
            // 
            TotalUpdates.Caption = "Updates";
            TotalUpdates.FieldName = "TotalUpdates";
            TotalUpdates.MaxWidth = 90;
            TotalUpdates.MinWidth = 90;
            TotalUpdates.Name = "TotalUpdates";
            TotalUpdates.OptionsColumn.AllowEdit = false;
            TotalUpdates.OptionsColumn.AllowFocus = false;
            TotalUpdates.OptionsColumn.AllowSize = false;
            TotalUpdates.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            TotalUpdates.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            TotalUpdates.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            TotalUpdates.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            TotalUpdates.Visible = true;
            TotalUpdates.VisibleIndex = 16;
            TotalUpdates.Width = 90;
            // 
            // LastUsage
            // 
            LastUsage.AppearanceCell.Options.UseTextOptions = true;
            LastUsage.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            LastUsage.Caption = "Last Usage";
            LastUsage.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            LastUsage.FieldName = "LastUsage";
            LastUsage.MaxWidth = 104;
            LastUsage.MinWidth = 104;
            LastUsage.Name = "LastUsage";
            LastUsage.OptionsColumn.AllowEdit = false;
            LastUsage.OptionsColumn.AllowFocus = false;
            LastUsage.OptionsColumn.AllowSize = false;
            LastUsage.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.DateSmart;
            LastUsage.Visible = true;
            LastUsage.VisibleIndex = 17;
            LastUsage.Width = 104;
            // 
            // FixType
            // 
            FixType.Caption = "Fix";
            FixType.ColumnEdit = this.popupIndexOperation;
            FixType.FieldName = "FixType";
            FixType.MaxWidth = 220;
            FixType.MinWidth = 90;
            FixType.Name = "FixType";
            FixType.OptionsColumn.AllowIncrementalSearch = false;
            FixType.OptionsColumn.AllowShowHide = false;
            FixType.OptionsColumn.ShowInExpressionEditor = false;
            FixType.OptionsColumn.TabStop = false;
            FixType.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            FixType.Visible = true;
            FixType.VisibleIndex = 1;
            FixType.Width = 90;
            // 
            // popupIndexOperation
            // 
            this.popupIndexOperation.AllowFocused = false;
            this.popupIndexOperation.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.popupIndexOperation.AutoHeight = false;
            this.popupIndexOperation.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.popupIndexOperation.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Icon", "Icon", 24),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name", "Name", 246)});
            this.popupIndexOperation.DisplayMember = "Name";
            this.popupIndexOperation.DropDownItemHeight = 20;
            this.popupIndexOperation.DropDownRows = 9;
            this.popupIndexOperation.HideSelection = false;
            this.popupIndexOperation.ImmediatePopup = true;
            this.popupIndexOperation.KeyMember = "Fix";
            this.popupIndexOperation.Name = "popupIndexOperation";
            this.popupIndexOperation.PopupFormMinSize = new System.Drawing.Size(270, 0);
            this.popupIndexOperation.PopupSizeable = false;
            this.popupIndexOperation.ShowFooter = false;
            this.popupIndexOperation.ShowHeader = false;
            this.popupIndexOperation.ShowLines = false;
            this.popupIndexOperation.ShowPopupShadow = false;
            this.popupIndexOperation.ValueMember = "Fix";
            this.popupIndexOperation.BeforePopup += new System.EventHandler(this.FixedOpPopup);
            this.popupIndexOperation.EditValueChanged += new System.EventHandler(this.FixedOpPopupValueChanged);
            // 
            // textProgress
            // 
            this.textProgress.Name = "textProgress";
            // 
            // Progress
            // 
            Progress.ColumnEdit = this.textProgress;
            Progress.FieldName = "Progress";
            Progress.MaxWidth = 25;
            Progress.MinWidth = 25;
            Progress.Name = "Progress";
            Progress.OptionsColumn.AllowEdit = false;
            Progress.OptionsColumn.AllowFocus = false;
            Progress.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            Progress.OptionsColumn.AllowIncrementalSearch = false;
            Progress.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            Progress.OptionsColumn.AllowMove = false;
            Progress.OptionsColumn.AllowShowHide = false;
            Progress.OptionsColumn.AllowSize = false;
            Progress.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            Progress.OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.False;
            Progress.OptionsColumn.ShowCaption = false;
            Progress.OptionsColumn.ShowInCustomizationForm = false;
            Progress.OptionsColumn.ShowInExpressionEditor = false;
            Progress.OptionsColumn.TabStop = false;
            Progress.OptionsFilter.AllowAutoFilter = false;
            Progress.OptionsFilter.AllowFilter = false;
            Progress.Width = 25;
            // 
            // UnusedPagesCount
            // 
            UnusedPagesCount.Caption = "Unused Space";
            UnusedPagesCount.FieldName = "UnusedPagesCount";
            UnusedPagesCount.MaxWidth = 90;
            UnusedPagesCount.MinWidth = 90;
            UnusedPagesCount.Name = "UnusedPagesCount";
            UnusedPagesCount.OptionsColumn.AllowEdit = false;
            UnusedPagesCount.OptionsColumn.AllowFocus = false;
            UnusedPagesCount.OptionsColumn.AllowSize = false;
            UnusedPagesCount.OptionsFilter.AllowAutoFilter = false;
            UnusedPagesCount.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            UnusedPagesCount.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            UnusedPagesCount.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            UnusedPagesCount.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            UnusedPagesCount.Visible = true;
            UnusedPagesCount.VisibleIndex = 10;
            UnusedPagesCount.Width = 90;
            // 
            // Compression
            // 
            Compression.Caption = "Compression";
            Compression.FieldName = "DataCompression";
            Compression.MaxWidth = 120;
            Compression.MinWidth = 78;
            Compression.Name = "Compression";
            Compression.OptionsColumn.AllowEdit = false;
            Compression.OptionsColumn.AllowFocus = false;
            Compression.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            Compression.Visible = true;
            Compression.VisibleIndex = 13;
            Compression.Width = 78;
            // 
            // DatabaseName
            // 
            DatabaseName.Caption = "Database";
            DatabaseName.FieldName = "DatabaseName";
            DatabaseName.MaxWidth = 250;
            DatabaseName.MinWidth = 100;
            DatabaseName.Name = "DatabaseName";
            DatabaseName.OptionsColumn.AllowEdit = false;
            DatabaseName.OptionsColumn.AllowFocus = false;
            DatabaseName.OptionsColumn.AllowShowHide = false;
            DatabaseName.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            DatabaseName.Visible = true;
            DatabaseName.VisibleIndex = 2;
            DatabaseName.Width = 100;
            // 
            // SavedSpace
            // 
            SavedSpace.Caption = "Saved Space";
            SavedSpace.FieldName = "PagesCountBefore";
            SavedSpace.MaxWidth = 90;
            SavedSpace.MinWidth = 90;
            SavedSpace.Name = "SavedSpace";
            SavedSpace.OptionsColumn.AllowEdit = false;
            SavedSpace.OptionsColumn.AllowFocus = false;
            SavedSpace.OptionsColumn.AllowShowHide = false;
            SavedSpace.OptionsColumn.AllowSize = false;
            SavedSpace.OptionsColumn.ShowInCustomizationForm = false;
            SavedSpace.OptionsFilter.AllowAutoFilter = false;
            SavedSpace.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            SavedSpace.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            SavedSpace.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            SavedSpace.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            SavedSpace.Width = 90;
            // 
            // FillFactor
            // 
            FillFactor.AppearanceCell.Options.UseTextOptions = true;
            FillFactor.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            FillFactor.Caption = "Fill Factor";
            FillFactor.FieldName = "FillFactor";
            FillFactor.MaxWidth = 60;
            FillFactor.MinWidth = 60;
            FillFactor.Name = "FillFactor";
            FillFactor.OptionsColumn.AllowEdit = false;
            FillFactor.OptionsColumn.AllowFocus = false;
            FillFactor.OptionsColumn.AllowSize = false;
            FillFactor.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            FillFactor.Width = 60;
            // 
            // IsPK
            // 
            IsPK.Caption = "PK";
            IsPK.FieldName = "IsPK";
            IsPK.MaxWidth = 40;
            IsPK.MinWidth = 40;
            IsPK.Name = "IsPK";
            IsPK.OptionsColumn.AllowEdit = false;
            IsPK.OptionsColumn.AllowFocus = false;
            IsPK.OptionsColumn.AllowSize = false;
            IsPK.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            IsPK.Width = 40;
            // 
            // IsUnique
            // 
            IsUnique.Caption = "Unique";
            IsUnique.FieldName = "IsUnique";
            IsUnique.MaxWidth = 50;
            IsUnique.MinWidth = 50;
            IsUnique.Name = "IsUnique";
            IsUnique.OptionsColumn.AllowEdit = false;
            IsUnique.OptionsColumn.AllowFocus = false;
            IsUnique.OptionsColumn.AllowSize = false;
            IsUnique.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            IsUnique.Width = 50;
            // 
            // IsFiltered
            // 
            IsFiltered.Caption = "Filtered";
            IsFiltered.FieldName = "IsFiltered";
            IsFiltered.MaxWidth = 50;
            IsFiltered.MinWidth = 50;
            IsFiltered.Name = "IsFiltered";
            IsFiltered.OptionsColumn.AllowEdit = false;
            IsFiltered.OptionsColumn.AllowFocus = false;
            IsFiltered.OptionsColumn.AllowSize = false;
            IsFiltered.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            IsFiltered.Width = 50;
            // 
            // IsPartitioned
            // 
            IsPartitioned.Caption = "Partitioned";
            IsPartitioned.FieldName = "IsPartitioned";
            IsPartitioned.MaxWidth = 70;
            IsPartitioned.MinWidth = 70;
            IsPartitioned.Name = "IsPartitioned";
            IsPartitioned.OptionsColumn.AllowEdit = false;
            IsPartitioned.OptionsColumn.AllowFocus = false;
            IsPartitioned.OptionsColumn.AllowSize = false;
            IsPartitioned.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            IsPartitioned.Width = 70;
            // 
            // TotalSeeks
            // 
            TotalSeeks.Caption = "Seeks";
            TotalSeeks.FieldName = "TotalSeeks";
            TotalSeeks.MaxWidth = 90;
            TotalSeeks.MinWidth = 90;
            TotalSeeks.Name = "TotalSeeks";
            TotalSeeks.OptionsColumn.AllowEdit = false;
            TotalSeeks.OptionsColumn.AllowFocus = false;
            TotalSeeks.OptionsColumn.AllowSize = false;
            TotalSeeks.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            TotalSeeks.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            TotalSeeks.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            TotalSeeks.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            TotalSeeks.Visible = true;
            TotalSeeks.VisibleIndex = 15;
            TotalSeeks.Width = 90;
            // 
            // TotalScans
            // 
            TotalScans.Caption = "Scans";
            TotalScans.FieldName = "TotalScans";
            TotalScans.MaxWidth = 90;
            TotalScans.MinWidth = 90;
            TotalScans.Name = "TotalScans";
            TotalScans.OptionsColumn.AllowEdit = false;
            TotalScans.OptionsColumn.AllowFocus = false;
            TotalScans.OptionsColumn.AllowSize = false;
            TotalScans.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            TotalScans.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            TotalScans.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            TotalScans.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            TotalScans.Visible = true;
            TotalScans.VisibleIndex = 14;
            TotalScans.Width = 90;
            // 
            // TotalLookups
            // 
            TotalLookups.Caption = "Lookups";
            TotalLookups.FieldName = "TotalLookups";
            TotalLookups.MaxWidth = 95;
            TotalLookups.MinWidth = 95;
            TotalLookups.Name = "TotalLookups";
            TotalLookups.OptionsColumn.AllowEdit = false;
            TotalLookups.OptionsColumn.AllowFocus = false;
            TotalLookups.OptionsColumn.AllowSize = false;
            TotalLookups.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            TotalLookups.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            TotalLookups.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            TotalLookups.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            TotalLookups.Width = 95;
            // 
            // IndexColumns
            // 
            IndexColumns.Caption = "Index Columns";
            IndexColumns.FieldName = "IndexColumns";
            IndexColumns.MaxWidth = 1000;
            IndexColumns.MinWidth = 150;
            IndexColumns.Name = "IndexColumns";
            IndexColumns.OptionsColumn.AllowEdit = false;
            IndexColumns.OptionsColumn.AllowFocus = false;
            IndexColumns.OptionsFilter.AllowFilter = false;
            IndexColumns.Width = 150;
            // 
            // IncludedColumns
            // 
            IncludedColumns.Caption = "Included Columns";
            IncludedColumns.FieldName = "IncludedColumns";
            IncludedColumns.MaxWidth = 1000;
            IncludedColumns.MinWidth = 150;
            IncludedColumns.Name = "IncludedColumns";
            IncludedColumns.OptionsColumn.AllowEdit = false;
            IncludedColumns.OptionsColumn.AllowFocus = false;
            IncludedColumns.OptionsFilter.AllowFilter = false;
            IncludedColumns.Width = 150;
            // 
            // Warning
            // 
            Warning.AppearanceCell.Options.UseTextOptions = true;
            Warning.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            Warning.Caption = "Warning";
            Warning.FieldName = "Warning";
            Warning.MaxWidth = 90;
            Warning.MinWidth = 90;
            Warning.Name = "Warning";
            Warning.OptionsColumn.AllowEdit = false;
            Warning.OptionsColumn.AllowFocus = false;
            Warning.OptionsColumn.AllowSize = false;
            Warning.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            Warning.Width = 90;
            // 
            // PageSpaceUsed
            // 
            PageSpaceUsed.Caption = "Page Space Used";
            PageSpaceUsed.FieldName = "PageSpaceUsed";
            PageSpaceUsed.MaxWidth = 103;
            PageSpaceUsed.MinWidth = 103;
            PageSpaceUsed.Name = "PageSpaceUsed";
            PageSpaceUsed.OptionsColumn.AllowEdit = false;
            PageSpaceUsed.OptionsColumn.AllowFocus = false;
            PageSpaceUsed.OptionsColumn.AllowSize = false;
            PageSpaceUsed.OptionsFilter.AllowAutoFilter = false;
            PageSpaceUsed.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            PageSpaceUsed.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            PageSpaceUsed.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            PageSpaceUsed.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            PageSpaceUsed.UnboundType = DevExpress.Data.UnboundColumnType.String;
            PageSpaceUsed.Width = 103;
            // 
            // Duration
            // 
            Duration.AppearanceCell.Options.UseTextOptions = true;
            Duration.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            Duration.Caption = "Duration";
            Duration.FieldName = "Duration";
            Duration.MaxWidth = 73;
            Duration.MinWidth = 73;
            Duration.Name = "Duration";
            Duration.OptionsColumn.AllowEdit = false;
            Duration.OptionsColumn.AllowFocus = false;
            Duration.OptionsColumn.AllowIncrementalSearch = false;
            Duration.OptionsColumn.AllowMove = false;
            Duration.OptionsColumn.AllowShowHide = false;
            Duration.OptionsColumn.AllowSize = false;
            Duration.OptionsColumn.ReadOnly = true;
            Duration.OptionsColumn.ShowInCustomizationForm = false;
            Duration.OptionsColumn.ShowInExpressionEditor = false;
            Duration.OptionsColumn.TabStop = false;
            Duration.OptionsFilter.AllowAutoFilter = false;
            Duration.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            Duration.Width = 73;
            // 
            // Error
            // 
            Error.Caption = "Error Message";
            Error.FieldName = "Error";
            Error.MaxWidth = 300;
            Error.MinWidth = 120;
            Error.Name = "Error";
            Error.OptionsColumn.AllowEdit = false;
            Error.OptionsColumn.AllowFocus = false;
            Error.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            Error.Width = 120;
            // 
            // CreateDate
            // 
            CreateDate.AppearanceCell.Options.UseTextOptions = true;
            CreateDate.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            CreateDate.Caption = "Create Date";
            CreateDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            CreateDate.FieldName = "CreateDate";
            CreateDate.MaxWidth = 105;
            CreateDate.MinWidth = 105;
            CreateDate.Name = "CreateDate";
            CreateDate.OptionsColumn.AllowEdit = false;
            CreateDate.OptionsColumn.AllowFocus = false;
            CreateDate.OptionsColumn.AllowSize = false;
            CreateDate.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.DateSmart;
            CreateDate.Width = 105;
            // 
            // ModifyDate
            // 
            ModifyDate.AppearanceCell.Options.UseTextOptions = true;
            ModifyDate.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            ModifyDate.Caption = "Modify Date";
            ModifyDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            ModifyDate.FieldName = "ModifyDate";
            ModifyDate.MaxWidth = 105;
            ModifyDate.MinWidth = 105;
            ModifyDate.Name = "ModifyDate";
            ModifyDate.OptionsColumn.AllowEdit = false;
            ModifyDate.OptionsColumn.AllowFocus = false;
            ModifyDate.OptionsColumn.AllowSize = false;
            ModifyDate.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.DateSmart;
            ModifyDate.Width = 105;
            // 
            // LastRead
            // 
            LastRead.AppearanceCell.Options.UseTextOptions = true;
            LastRead.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            LastRead.Caption = "Last Read";
            LastRead.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            LastRead.FieldName = "LastRead";
            LastRead.MaxWidth = 105;
            LastRead.MinWidth = 105;
            LastRead.Name = "LastRead";
            LastRead.OptionsColumn.AllowEdit = false;
            LastRead.OptionsColumn.AllowFocus = false;
            LastRead.OptionsColumn.AllowSize = false;
            LastRead.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.DateSmart;
            LastRead.Width = 105;
            // 
            // LastWrite
            // 
            LastWrite.AppearanceCell.Options.UseTextOptions = true;
            LastWrite.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            LastWrite.Caption = "Last Write";
            LastWrite.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            LastWrite.FieldName = "LastWrite";
            LastWrite.MaxWidth = 105;
            LastWrite.MinWidth = 105;
            LastWrite.Name = "LastWrite";
            LastWrite.OptionsColumn.AllowEdit = false;
            LastWrite.OptionsColumn.AllowFocus = false;
            LastWrite.OptionsColumn.AllowSize = false;
            LastWrite.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.DateSmart;
            LastWrite.Width = 105;
            // 
            // StatsSampled
            // 
            StatsSampled.Caption = "Stats Sampled";
            StatsSampled.FieldName = "StatsSampled";
            StatsSampled.MaxWidth = 90;
            StatsSampled.MinWidth = 90;
            StatsSampled.Name = "StatsSampled";
            StatsSampled.OptionsColumn.AllowEdit = false;
            StatsSampled.OptionsColumn.AllowFocus = false;
            StatsSampled.OptionsColumn.AllowSize = false;
            StatsSampled.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            StatsSampled.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            StatsSampled.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            StatsSampled.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            StatsSampled.Width = 90;
            // 
            // IsNoRecompute
            // 
            IsNoRecompute.Caption = "No Recompute";
            IsNoRecompute.FieldName = "IsNoRecompute";
            IsNoRecompute.MaxWidth = 90;
            IsNoRecompute.MinWidth = 90;
            IsNoRecompute.Name = "IsNoRecompute";
            IsNoRecompute.OptionsColumn.AllowEdit = false;
            IsNoRecompute.OptionsColumn.AllowFocus = false;
            IsNoRecompute.OptionsColumn.AllowSize = false;
            IsNoRecompute.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            IsNoRecompute.Width = 90;
            // 
            // RowsSampled
            // 
            RowsSampled.Caption = "Rows Sampled";
            RowsSampled.FieldName = "RowsSampled";
            RowsSampled.MaxWidth = 100;
            RowsSampled.MinWidth = 100;
            RowsSampled.Name = "RowsSampled";
            RowsSampled.OptionsColumn.AllowEdit = false;
            RowsSampled.OptionsColumn.AllowFocus = false;
            RowsSampled.OptionsColumn.AllowSize = false;
            RowsSampled.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.Excel;
            RowsSampled.OptionsFilter.PopupExcelFilterDefaultTab = DevExpress.XtraGrid.Columns.ExcelFilterDefaultTab.Values;
            RowsSampled.OptionsFilter.PopupExcelFilterEnumFilters = DevExpress.XtraGrid.Columns.ExcelFilterEnumFilters.EqualityFilters;
            RowsSampled.OptionsFilter.PopupExcelFilterNumericValuesTabFilterType = DevExpress.XtraGrid.Columns.ExcelFilterNumericValuesTabFilterType.Range;
            RowsSampled.Width = 100;
            // 
            // grid
            // 
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.MainView = this.view;
            this.grid.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.grid.Name = "grid";
            this.grid.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.popupIndexOperation,
            this.textProgress});
            this.grid.Size = new System.Drawing.Size(1190, 717);
            this.grid.TabIndex = 2;
            this.grid.ToolTipController = this.gridToolTipController;
            this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.view});
            // 
            // view
            // 
            this.view.Appearance.SelectedRow.BackColor = System.Drawing.Color.Transparent;
            this.view.Appearance.SelectedRow.Options.UseBackColor = true;
            this.view.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            Progress,
            Duration,
            FixType,
            DatabaseName,
            SchemaName,
            ObjectName,
            IndexName,
            IndexType,
            PartitionNumber,
            PageSpaceUsed,
            Fragmentation,
            PagesCount,
            SavedSpace,
            UnusedPagesCount,
            RowsCount,
            IndexStats,
            Compression,
            TotalScans,
            TotalSeeks,
            TotalUpdates,
            LastUsage,
            FileGroupName,
            FillFactor,
            IsPK,
            IsUnique,
            IsFiltered,
            IsPartitioned,
            TotalLookups,
            IndexColumns,
            IncludedColumns,
            Warning,
            Error,
            CreateDate,
            ModifyDate,
            LastRead,
            LastWrite,
            IsNoRecompute,
            StatsSampled,
            RowsSampled});
            this.view.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridFormatRule2.Column = Fragmentation;
            gridFormatRule2.ColumnApplyTo = Fragmentation;
            gridFormatRule2.Name = "Fragmentation";
            formatConditionRuleDataBar1.AllowNegativeAxis = false;
            formatConditionRuleDataBar1.DrawAxis = false;
            formatConditionRuleDataBar1.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar1.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            formatConditionRuleDataBar1.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar1.PredefinedName = null;
            formatConditionRuleDataBar1.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule2.Rule = formatConditionRuleDataBar1;
            gridFormatRule3.Column = PagesCount;
            gridFormatRule3.ColumnApplyTo = PagesCount;
            gridFormatRule3.Name = "PagesCount";
            formatConditionRuleDataBar2.AllowNegativeAxis = false;
            formatConditionRuleDataBar2.DrawAxis = false;
            formatConditionRuleDataBar2.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar2.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Percent;
            formatConditionRuleDataBar2.Minimum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            formatConditionRuleDataBar2.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar2.PredefinedName = null;
            formatConditionRuleDataBar2.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule3.Rule = formatConditionRuleDataBar2;
            gridFormatRule4.Column = UnusedPagesCount;
            gridFormatRule4.ColumnApplyTo = UnusedPagesCount;
            gridFormatRule4.Name = "UnusedPagesCount";
            formatConditionRuleDataBar3.AllowNegativeAxis = false;
            formatConditionRuleDataBar3.DrawAxis = false;
            formatConditionRuleDataBar3.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar3.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Percent;
            formatConditionRuleDataBar3.Minimum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            formatConditionRuleDataBar3.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar3.PredefinedName = null;
            formatConditionRuleDataBar3.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule4.Rule = formatConditionRuleDataBar3;
            gridFormatRule5.Column = RowsCount;
            gridFormatRule5.ColumnApplyTo = RowsCount;
            gridFormatRule5.Name = "RowsCount";
            formatConditionRuleDataBar4.AllowNegativeAxis = false;
            formatConditionRuleDataBar4.DrawAxis = false;
            formatConditionRuleDataBar4.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar4.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Percent;
            formatConditionRuleDataBar4.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar4.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar4.PredefinedName = null;
            formatConditionRuleDataBar4.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule5.Rule = formatConditionRuleDataBar4;
            gridFormatRule6.Column = SavedSpace;
            gridFormatRule6.ColumnApplyTo = SavedSpace;
            gridFormatRule6.Name = "SavedSpace";
            formatConditionRuleDataBar5.AllowNegativeAxis = false;
            formatConditionRuleDataBar5.DrawAxis = false;
            formatConditionRuleDataBar5.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar5.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Percent;
            formatConditionRuleDataBar5.Minimum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            formatConditionRuleDataBar5.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar5.PredefinedName = null;
            formatConditionRuleDataBar5.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule6.Rule = formatConditionRuleDataBar5;
            gridFormatRule7.Column = PageSpaceUsed;
            gridFormatRule7.ColumnApplyTo = PageSpaceUsed;
            gridFormatRule7.Name = "PageSpaceUsed";
            formatConditionRuleDataBar6.AllowNegativeAxis = false;
            formatConditionRuleDataBar6.DrawAxis = false;
            formatConditionRuleDataBar6.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar6.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar6.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            formatConditionRuleDataBar6.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar6.PredefinedName = null;
            formatConditionRuleDataBar6.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule7.Rule = formatConditionRuleDataBar6;
            gridFormatRule8.Column = Duration;
            gridFormatRule8.ColumnApplyTo = Duration;
            gridFormatRule8.Name = "Duration";
            formatConditionRuleDataBar7.AllowNegativeAxis = false;
            formatConditionRuleDataBar7.DrawAxis = false;
            formatConditionRuleDataBar7.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar7.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Percent;
            formatConditionRuleDataBar7.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            formatConditionRuleDataBar7.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar7.PredefinedName = null;
            formatConditionRuleDataBar7.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule8.Rule = formatConditionRuleDataBar7;
            gridFormatRule9.Column = TotalUpdates;
            gridFormatRule9.ColumnApplyTo = TotalUpdates;
            gridFormatRule9.Name = "TotalUpdates";
            formatConditionRuleDataBar8.AllowNegativeAxis = false;
            formatConditionRuleDataBar8.DrawAxis = false;
            formatConditionRuleDataBar8.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar8.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Percent;
            formatConditionRuleDataBar8.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            formatConditionRuleDataBar8.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar8.PredefinedName = null;
            formatConditionRuleDataBar8.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule9.Rule = formatConditionRuleDataBar8;
            gridFormatRule10.Column = TotalSeeks;
            gridFormatRule10.ColumnApplyTo = TotalSeeks;
            gridFormatRule10.Name = "TotalSeeks";
            formatConditionRuleDataBar9.AllowNegativeAxis = false;
            formatConditionRuleDataBar9.DrawAxis = false;
            formatConditionRuleDataBar9.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar9.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Percent;
            formatConditionRuleDataBar9.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            formatConditionRuleDataBar9.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar9.PredefinedName = null;
            formatConditionRuleDataBar9.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule10.Rule = formatConditionRuleDataBar9;
            gridFormatRule11.Column = TotalScans;
            gridFormatRule11.ColumnApplyTo = TotalScans;
            gridFormatRule11.Name = "TotalScans";
            formatConditionRuleDataBar10.AllowNegativeAxis = false;
            formatConditionRuleDataBar10.DrawAxis = false;
            formatConditionRuleDataBar10.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar10.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Percent;
            formatConditionRuleDataBar10.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            formatConditionRuleDataBar10.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar10.PredefinedName = null;
            formatConditionRuleDataBar10.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule11.Rule = formatConditionRuleDataBar10;
            gridFormatRule12.Column = TotalLookups;
            gridFormatRule12.ColumnApplyTo = TotalLookups;
            gridFormatRule12.Name = "TotalLookups";
            formatConditionRuleDataBar11.AllowNegativeAxis = false;
            formatConditionRuleDataBar11.DrawAxis = false;
            formatConditionRuleDataBar11.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar11.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Percent;
            formatConditionRuleDataBar11.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            formatConditionRuleDataBar11.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar11.PredefinedName = null;
            formatConditionRuleDataBar11.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule12.Rule = formatConditionRuleDataBar11;
            gridFormatRule13.Column = StatsSampled;
            gridFormatRule13.ColumnApplyTo = StatsSampled;
            gridFormatRule13.Name = "StatsSampled";
            formatConditionRuleDataBar12.AllowNegativeAxis = false;
            formatConditionRuleDataBar12.DrawAxis = false;
            formatConditionRuleDataBar12.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            formatConditionRuleDataBar12.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar12.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            formatConditionRuleDataBar12.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar12.PredefinedName = null;
            formatConditionRuleDataBar12.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule13.Rule = formatConditionRuleDataBar12;
            this.view.FormatRules.Add(gridFormatRule2);
            this.view.FormatRules.Add(gridFormatRule3);
            this.view.FormatRules.Add(gridFormatRule4);
            this.view.FormatRules.Add(gridFormatRule5);
            this.view.FormatRules.Add(gridFormatRule6);
            this.view.FormatRules.Add(gridFormatRule7);
            this.view.FormatRules.Add(gridFormatRule8);
            this.view.FormatRules.Add(gridFormatRule9);
            this.view.FormatRules.Add(gridFormatRule10);
            this.view.FormatRules.Add(gridFormatRule11);
            this.view.FormatRules.Add(gridFormatRule12);
            this.view.FormatRules.Add(gridFormatRule13);
            this.view.GridControl = this.grid;
            this.view.Name = "view";
            this.view.OptionsClipboard.AllowCopy = DevExpress.Utils.DefaultBoolean.True;
            this.view.OptionsClipboard.CopyColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.view.OptionsCustomization.AllowGroup = false;
            this.view.OptionsFind.AllowFindPanel = false;
            this.view.OptionsFind.FindFilterColumns = "DatabaseName;SchemaName;ObjectName;IndexName;FileGroupName;IndexColumns;IncludedC" +
    "olumns";
            this.view.OptionsFind.FindMode = DevExpress.XtraEditors.FindMode.Always;
            this.view.OptionsFind.FindNullPrompt = "";
            this.view.OptionsFind.ShowClearButton = false;
            this.view.OptionsFind.ShowCloseButton = false;
            this.view.OptionsFind.ShowFindButton = false;
            this.view.OptionsLayout.Columns.AddNewColumns = false;
            this.view.OptionsLayout.StoreDataSettings = false;
            this.view.OptionsLayout.StoreVisualOptions = false;
            this.view.OptionsMenu.EnableGroupPanelMenu = false;
            this.view.OptionsMenu.ShowAddNewSummaryItem = DevExpress.Utils.DefaultBoolean.False;
            this.view.OptionsMenu.ShowAutoFilterRowItem = false;
            this.view.OptionsSelection.CheckBoxSelectorColumnWidth = 35;
            this.view.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.view.OptionsSelection.EnableAppearanceHideSelection = false;
            this.view.OptionsSelection.MultiSelect = true;
            this.view.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.view.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;
            this.view.OptionsSelection.ShowCheckBoxSelectorInGroupRow = DevExpress.Utils.DefaultBoolean.True;
            this.view.OptionsSelection.ShowCheckBoxSelectorInPrintExport = DevExpress.Utils.DefaultBoolean.False;
            this.view.OptionsSelection.UseIndicatorForSelection = false;
            this.view.OptionsView.ColumnAutoWidth = false;
            this.view.OptionsView.ShowGroupPanel = false;
            this.view.OptionsView.ShowIndicator = false;
            this.view.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.GridCustomDrawCell);
            this.view.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.GridRowCellClick);
            this.view.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.GridPopupMenuShowing);
            // 
            // gridToolTipController
            //
            this.gridToolTipController.AutoPopDelay = 60000;
            this.gridToolTipController.ToolTipAnchor = DevExpress.Utils.ToolTipAnchor.Object;
            this.gridToolTipController.ToolTipLocation = DevExpress.Utils.ToolTipLocation.TopCenter;
            this.gridToolTipController.GetActiveObjectInfo += new DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventHandler(this.GetActiveObjectInfo);
            // 
            // ServerView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grid);
            this.Name = "ServerView";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Size = new System.Drawing.Size(1190, 745);
            ((System.ComponentModel.ISupportInitialize)(this.popupIndexOperation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textProgress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    #endregion

    private DevExpress.XtraGrid.GridControl grid;
    private DevExpress.XtraGrid.Views.Grid.GridView view;
    private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit popupIndexOperation;
    private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit textProgress;
    private DevExpress.Utils.ToolTipController gridToolTipController;
  }
}
