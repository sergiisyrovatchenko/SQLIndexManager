namespace SQLIndexManager {
  partial class DatabasesView {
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
            DevExpress.XtraGrid.GridLevelNode gridLevelNode1 = new DevExpress.XtraGrid.GridLevelNode();
            DevExpress.XtraGrid.GridLevelNode gridLevelNode2 = new DevExpress.XtraGrid.GridLevelNode();
            DevExpress.XtraGrid.GridLevelNode gridLevelNode3 = new DevExpress.XtraGrid.GridLevelNode();
            DevExpress.XtraGrid.GridLevelNode gridLevelNode4 = new DevExpress.XtraGrid.GridLevelNode();
            DevExpress.XtraGrid.GridLevelNode gridLevelNode5 = new DevExpress.XtraGrid.GridLevelNode();
            DevExpress.XtraGrid.GridLevelNode gridLevelNode6 = new DevExpress.XtraGrid.GridLevelNode();
            DevExpress.XtraGrid.GridLevelNode gridLevelNode7 = new DevExpress.XtraGrid.GridLevelNode();
            DevExpress.XtraGrid.GridLevelNode gridLevelNode8 = new DevExpress.XtraGrid.GridLevelNode();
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
            this.viewObjects = new SQLIndexManager.DetailGridView();
            this.viewIndexes = new SQLIndexManager.DetailGridView();
            this.viewFiles = new SQLIndexManager.DetailGridView();
            this.viewBiggest = new SQLIndexManager.DetailGridView();
            this.grid = new SQLIndexManager.DetailGrid();
            this.tips = new DevExpress.Utils.ToolTipController(this.components);
            this.viewColumns = new SQLIndexManager.DetailGridView();
            this.viewObjectIndexes = new SQLIndexManager.DetailGridView();
            this.viewPartitions = new SQLIndexManager.DetailGridView();
            this.view = new SQLIndexManager.DetailGridView();
            this.DatabaseId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DatabaseName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.State = new DevExpress.XtraGrid.Columns.GridColumn();
            this.RecoveryModel = new DevExpress.XtraGrid.Columns.GridColumn();
            this.LogReuseWait = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TotalSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DataSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DataUsedSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.LogSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.LogUsedSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ReadSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.WrittenSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ReadRate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.WriteRate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ReadLatency = new DevExpress.XtraGrid.Columns.GridColumn();
            this.WriteLatency = new DevExpress.XtraGrid.Columns.GridColumn();
            this.FullBackupDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.FullBackupSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DiffBackupDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DiffBackupSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.LogBackupDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.LogBackupSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.IsReadOnly = new DevExpress.XtraGrid.Columns.GridColumn();
            this.IsAutoClose = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Durability = new DevExpress.XtraGrid.Columns.GridColumn();
            this.UserAccess = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectObjectId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectSchemaName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectObjectName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectObjectType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectIsSystem = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectIsPartitioned = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectStorageType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectIndexCount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectDataSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectIndexSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectUncompressedSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectUnusedSpace = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectTotalRows = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectTotalSeeks = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectTotalScans = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectTotalLookups = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectTotalUpdates = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectLastReadAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectLastWriteAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectCreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.objectIsUnused = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexTotalSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexSchemaName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexObjectName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIndexName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIndexType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIndexColumns = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIncludedColumns = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexUncompressedSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexUnusedSpace = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexTotalRows = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexPartitionCount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexTotalSeeks = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexTotalScans = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexTotalLookups = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexTotalUpdates = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexLastReadAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexLastWriteAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIsUnused = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIsPK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIsUnique = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIsDisabled = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIndexFillFactor = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexIndexFilter = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexFileGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexStatsUpdatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexStatsSampled = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexRowsSampled = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexSteps = new DevExpress.XtraGrid.Columns.GridColumn();
            this.indexModificationCounter = new DevExpress.XtraGrid.Columns.GridColumn();
            this.columnColumnId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.columnColumnName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.columnDataType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.columnIsNullable = new DevExpress.XtraGrid.Columns.GridColumn();
            this.columnIsIdentity = new DevExpress.XtraGrid.Columns.GridColumn();
            this.columnIsComputed = new DevExpress.XtraGrid.Columns.GridColumn();
            this.columnDefinition = new DevExpress.XtraGrid.Columns.GridColumn();
            this.columnCollation = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIndexName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIndexType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIndexColumns = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIncludedColumns = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectUncompressedSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectUnusedSpace = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectTotalRows = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectPartitionCount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectTotalSeeks = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectTotalScans = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectTotalLookups = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectTotalUpdates = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectLastReadAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectLastWriteAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIsUnused = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIsPK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIsUnique = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIsDisabled = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIndexFillFactor = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectIndexFilter = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectFileGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectStatsUpdatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectStatsSampled = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectRowsSampled = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectSteps = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ofObjectModificationCounter = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionIndexName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionIndexType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionPartitionNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionRange = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionTotalRows = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionUnusedSpace = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionDataCompression = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionFileGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionColumnName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionSchemeName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.partitionFunctionName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileFileName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileFileType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileFileGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileFileState = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileFileSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileUsedSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileFreeSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileReadSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileWrittenSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileReadRate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileWriteRate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileReadLatency = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileWriteLatency = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileGrowth = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileMaxSize = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileIsReadOnly = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fileFilePath = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.viewObjects)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewIndexes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewFiles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewBiggest)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewColumns)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewObjectIndexes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewPartitions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view)).BeginInit();
            this.SuspendLayout();
            // 
            // viewObjects
            // 
            this.viewObjects.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.viewObjects.Appearance.Empty.Options.UseBackColor = true;
            this.viewObjects.Appearance.SelectedRow.BackColor = System.Drawing.Color.Transparent;
            this.viewObjects.Appearance.SelectedRow.Options.UseBackColor = true;
            this.viewObjects.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.viewObjects.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.objectObjectId,
            this.objectIndexCount,
            this.objectSchemaName,
            this.objectObjectName,
            this.objectSize,
            this.objectDataSize,
            this.objectIndexSize,
            this.objectUncompressedSize,
            this.objectUnusedSpace,
            this.objectTotalRows,
            this.objectTotalSeeks,
            this.objectTotalScans,
            this.objectTotalLookups,
            this.objectTotalUpdates,
            this.objectLastReadAt,
            this.objectLastWriteAt,
            this.objectIsUnused,
            this.objectCreatedAt,
            this.objectModifiedAt,
            this.objectIsSystem,
            this.objectIsPartitioned,
            this.objectObjectType,
            this.objectStorageType});
            this.viewObjects.DetailVerticalIndent = 10;
            this.viewObjects.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.viewObjects.GridControl = this.grid;
            this.viewObjects.LevelIndent = 1;
            this.viewObjects.Name = "viewObjects";
            this.viewObjects.OptionsBehavior.Editable = false;
            this.viewObjects.OptionsClipboard.AllowCopy = DevExpress.Utils.DefaultBoolean.True;
            this.viewObjects.OptionsClipboard.CopyColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.viewObjects.OptionsCustomization.AllowGroup = false;
            this.viewObjects.OptionsDetail.AllowExpandEmptyDetails = true;
            this.viewObjects.OptionsDetail.EnableDetailToolTip = false;
            this.viewObjects.OptionsDetail.ShowDetailTabs = true;
            this.viewObjects.OptionsDetail.SmartDetailExpandButtonMode = DevExpress.XtraGrid.Views.Grid.DetailExpandButtonMode.AlwaysEnabled;
            this.viewObjects.OptionsFind.AllowFindPanel = false;
            this.viewObjects.OptionsMenu.EnableColumnMenu = false;
            this.viewObjects.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.viewObjects.OptionsSelection.EnableAppearanceHideSelection = false;
            this.viewObjects.OptionsView.ColumnAutoWidth = false;
            this.viewObjects.OptionsView.ShowGroupPanel = false;
            this.viewObjects.OptionsView.ShowIndicator = false;
            this.viewObjects.ViewCaption = "Objects";
            this.viewObjects.MasterRowGetRelationCount += new DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationCountEventHandler(this.OnGetObjectTabs);
            this.viewObjects.MasterRowGetRelationName += new DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationNameEventHandler(this.OnGetObjectTabName);
            this.viewObjects.MasterRowGetChildList += new DevExpress.XtraGrid.Views.Grid.MasterRowGetChildListEventHandler(this.OnGetObjectTabRows);
            this.viewObjects.MasterRowExpanded += new DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventHandler(this.OnObjectExpanded);
            this.viewObjects.DetailTabStyle += new System.EventHandler<DevExpress.XtraGrid.Views.Grid.DetailTabStyleEventArgs>(this.OnTabStyle);
            this.viewObjects.DoubleClick += new System.EventHandler(this.OnRowDoubleClick);
            // 
            // viewIndexes
            // 
            this.viewIndexes.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.viewIndexes.Appearance.Empty.Options.UseBackColor = true;
            this.viewIndexes.Appearance.SelectedRow.BackColor = System.Drawing.Color.Transparent;
            this.viewIndexes.Appearance.SelectedRow.Options.UseBackColor = true;
            this.viewIndexes.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.viewIndexes.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.indexTotalSize,
            this.indexFileGroupName,
            this.indexSchemaName,
            this.indexObjectName,
            this.indexIndexName,
            this.indexIndexColumns,
            this.indexIncludedColumns,
            this.indexIndexType,
            this.indexSize,
            this.indexUncompressedSize,
            this.indexUnusedSpace,
            this.indexTotalRows,
            this.indexPartitionCount,
            this.indexTotalSeeks,
            this.indexTotalScans,
            this.indexTotalLookups,
            this.indexTotalUpdates,
            this.indexLastReadAt,
            this.indexLastWriteAt,
            this.indexIsUnused,
            this.indexIsPK,
            this.indexIsUnique,
            this.indexIsDisabled,
            this.indexIndexFillFactor,
            this.indexIndexFilter,
            this.indexStatsUpdatedAt,
            this.indexStatsSampled,
            this.indexRowsSampled,
            this.indexSteps,
            this.indexModificationCounter});
            this.viewIndexes.DetailVerticalIndent = 10;
            this.viewIndexes.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.viewIndexes.GridControl = this.grid;
            this.viewIndexes.LevelIndent = 1;
            this.viewIndexes.Name = "viewIndexes";
            this.viewIndexes.OptionsBehavior.Editable = false;
            this.viewIndexes.OptionsClipboard.AllowCopy = DevExpress.Utils.DefaultBoolean.True;
            this.viewIndexes.OptionsClipboard.CopyColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.viewIndexes.OptionsCustomization.AllowGroup = false;
            this.viewIndexes.OptionsDetail.AllowExpandEmptyDetails = true;
            this.viewIndexes.OptionsDetail.EnableDetailToolTip = false;
            this.viewIndexes.OptionsDetail.ShowDetailTabs = true;
            this.viewIndexes.OptionsDetail.SmartDetailExpandButtonMode = DevExpress.XtraGrid.Views.Grid.DetailExpandButtonMode.AlwaysEnabled;
            this.viewIndexes.OptionsFind.AllowFindPanel = false;
            this.viewIndexes.OptionsMenu.EnableColumnMenu = false;
            this.viewIndexes.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.viewIndexes.OptionsSelection.EnableAppearanceHideSelection = false;
            this.viewIndexes.OptionsView.ColumnAutoWidth = false;
            this.viewIndexes.OptionsView.ShowGroupPanel = false;
            this.viewIndexes.OptionsView.ShowIndicator = false;
            this.viewIndexes.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.indexTotalSize, DevExpress.Data.ColumnSortOrder.Descending),
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.indexObjectName, DevExpress.Data.ColumnSortOrder.Ascending),
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.indexSize, DevExpress.Data.ColumnSortOrder.Descending)});
            this.viewIndexes.ViewCaption = "Indexes";
            this.viewIndexes.MasterRowGetRelationCount += new DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationCountEventHandler(this.OnGetIndexTabs);
            this.viewIndexes.MasterRowExpanded += new DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventHandler(this.OnIndexExpanded);
            this.viewIndexes.DetailTabStyle += new System.EventHandler<DevExpress.XtraGrid.Views.Grid.DetailTabStyleEventArgs>(this.OnTabStyle);
            this.viewIndexes.DoubleClick += new System.EventHandler(this.OnRowDoubleClick);
            this.viewIndexes.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.OnIndexChanged);
            // 
            // viewObjectIndexes
            // 
            this.viewObjectIndexes.Appearance.SelectedRow.BackColor = System.Drawing.Color.Transparent;
            this.viewObjectIndexes.Appearance.SelectedRow.Options.UseBackColor = true;
            this.viewObjectIndexes.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.viewObjectIndexes.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.ofObjectFileGroupName,
            this.ofObjectIndexName,
            this.ofObjectIndexColumns,
            this.ofObjectIncludedColumns,
            this.ofObjectIndexType,
            this.ofObjectSize,
            this.ofObjectUncompressedSize,
            this.ofObjectUnusedSpace,
            this.ofObjectTotalRows,
            this.ofObjectPartitionCount,
            this.ofObjectTotalSeeks,
            this.ofObjectTotalScans,
            this.ofObjectTotalLookups,
            this.ofObjectTotalUpdates,
            this.ofObjectLastReadAt,
            this.ofObjectLastWriteAt,
            this.ofObjectIsUnused,
            this.ofObjectIsPK,
            this.ofObjectIsUnique,
            this.ofObjectIsDisabled,
            this.ofObjectIndexFillFactor,
            this.ofObjectIndexFilter,
            this.ofObjectStatsUpdatedAt,
            this.ofObjectStatsSampled,
            this.ofObjectRowsSampled,
            this.ofObjectSteps,
            this.ofObjectModificationCounter});
            this.viewObjectIndexes.DetailRows = 10;
            this.viewObjectIndexes.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.viewObjectIndexes.GridControl = this.grid;
            this.viewObjectIndexes.Name = "viewObjectIndexes";
            this.viewObjectIndexes.OptionsBehavior.Editable = false;
            this.viewObjectIndexes.OptionsClipboard.AllowCopy = DevExpress.Utils.DefaultBoolean.True;
            this.viewObjectIndexes.OptionsClipboard.CopyColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.viewObjectIndexes.OptionsCustomization.AllowGroup = false;
            this.viewObjectIndexes.OptionsCustomization.AllowFilter = false;
            this.viewObjectIndexes.OptionsDetail.EnableMasterViewMode = false;
            this.viewObjectIndexes.OptionsFind.AllowFindPanel = false;
            this.viewObjectIndexes.OptionsMenu.EnableColumnMenu = false;
            this.viewObjectIndexes.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.viewObjectIndexes.OptionsSelection.EnableAppearanceHideSelection = false;
            this.viewObjectIndexes.OptionsView.ColumnAutoWidth = false;
            this.viewObjectIndexes.OptionsView.ShowGroupPanel = false;
            this.viewObjectIndexes.OptionsView.ShowIndicator = false;
            this.viewObjectIndexes.ViewCaption = "Indexes";
            this.viewObjectIndexes.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.ofObjectSize, DevExpress.Data.ColumnSortOrder.Descending)});
            // 
            // viewColumns
            // 
            this.viewColumns.Appearance.SelectedRow.BackColor = System.Drawing.Color.Transparent;
            this.viewColumns.Appearance.SelectedRow.Options.UseBackColor = true;
            this.viewColumns.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.viewColumns.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.columnColumnId,
            this.columnColumnName,
            this.columnDataType,
            this.columnIsIdentity,
            this.columnIsNullable,
            this.columnIsComputed,
            this.columnDefinition,
            this.columnCollation});
            this.viewColumns.DetailRows = 10;
            this.viewColumns.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.viewColumns.GridControl = this.grid;
            this.viewColumns.Name = "viewColumns";
            this.viewColumns.OptionsBehavior.Editable = false;
            this.viewColumns.OptionsClipboard.AllowCopy = DevExpress.Utils.DefaultBoolean.True;
            this.viewColumns.OptionsClipboard.CopyColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.viewColumns.OptionsCustomization.AllowGroup = false;
            this.viewColumns.OptionsCustomization.AllowFilter = false;
            this.viewColumns.OptionsDetail.EnableMasterViewMode = false;
            this.viewColumns.OptionsFind.AllowFindPanel = false;
            this.viewColumns.OptionsMenu.EnableColumnMenu = false;
            this.viewColumns.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.viewColumns.OptionsSelection.EnableAppearanceHideSelection = false;
            this.viewColumns.OptionsView.ColumnAutoWidth = false;
            this.viewColumns.OptionsView.ShowGroupPanel = false;
            this.viewColumns.OptionsView.ShowIndicator = false;
            this.viewColumns.ViewCaption = "Columns";
            // 
            // viewPartitions
            // 
            this.viewPartitions.Appearance.SelectedRow.BackColor = System.Drawing.Color.Transparent;
            this.viewPartitions.Appearance.SelectedRow.Options.UseBackColor = true;
            this.viewPartitions.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.viewPartitions.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.partitionFileGroupName,
            this.partitionIndexName,
            this.partitionIndexType,
            this.partitionPartitionNumber,
            this.partitionRange,
            this.partitionTotalRows,
            this.partitionSize,
            this.partitionUnusedSpace,
            this.partitionDataCompression,
            this.partitionColumnName,
            this.partitionSchemeName,
            this.partitionFunctionName});
            this.viewPartitions.DetailRows = 10;
            this.viewPartitions.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.viewPartitions.GridControl = this.grid;
            this.viewPartitions.Name = "viewPartitions";
            this.viewPartitions.OptionsBehavior.Editable = false;
            this.viewPartitions.OptionsClipboard.AllowCopy = DevExpress.Utils.DefaultBoolean.True;
            this.viewPartitions.OptionsClipboard.CopyColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.viewPartitions.OptionsCustomization.AllowGroup = false;
            this.viewPartitions.OptionsCustomization.AllowFilter = false;
            this.viewPartitions.OptionsDetail.EnableMasterViewMode = false;
            this.viewPartitions.OptionsFind.AllowFindPanel = false;
            this.viewPartitions.OptionsMenu.EnableColumnMenu = false;
            this.viewPartitions.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.viewPartitions.OptionsSelection.EnableAppearanceHideSelection = false;
            this.viewPartitions.OptionsView.ColumnAutoWidth = false;
            this.viewPartitions.OptionsView.ShowGroupPanel = false;
            this.viewPartitions.OptionsView.ShowIndicator = false;
            this.viewPartitions.ViewCaption = "Partitions";
            // 
            // viewFiles
            // 
            this.viewFiles.Appearance.SelectedRow.BackColor = System.Drawing.Color.Transparent;
            this.viewFiles.Appearance.SelectedRow.Options.UseBackColor = true;
            this.viewFiles.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.viewFiles.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.fileFileName,
            this.fileFileType,
            this.fileFileGroupName,
            this.fileFilePath,
            this.fileFileSize,
            this.fileUsedSize,
            this.fileFreeSize,
            this.fileFileState,
            this.fileReadSize,
            this.fileReadRate,
            this.fileWrittenSize,
            this.fileWriteRate,
            this.fileReadLatency,
            this.fileWriteLatency,
            this.fileGrowth,
            this.fileMaxSize,
            this.fileIsReadOnly});
            this.viewFiles.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.viewFiles.GridControl = this.grid;
            this.viewFiles.Name = "viewFiles";
            this.viewFiles.OptionsBehavior.Editable = false;
            this.viewFiles.OptionsClipboard.AllowCopy = DevExpress.Utils.DefaultBoolean.True;
            this.viewFiles.OptionsClipboard.CopyColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.viewFiles.OptionsCustomization.AllowGroup = false;
            this.viewFiles.OptionsCustomization.AllowFilter = false;
            this.viewFiles.OptionsDetail.EnableMasterViewMode = false;
            this.viewFiles.OptionsFind.AllowFindPanel = false;
            this.viewFiles.OptionsMenu.EnableColumnMenu = false;
            this.viewFiles.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.viewFiles.OptionsSelection.EnableAppearanceHideSelection = false;
            this.viewFiles.OptionsView.ColumnAutoWidth = false;
            this.viewFiles.OptionsView.ShowGroupPanel = false;
            this.viewFiles.OptionsView.ShowIndicator = false;
            this.viewFiles.ViewCaption = "Files";
            // 
            // viewBiggest
            // 
            this.viewBiggest.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.viewBiggest.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.viewBiggest.GridControl = this.grid;
            this.viewBiggest.HorzScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Never;
            this.viewBiggest.IsMap = true;
            this.viewBiggest.Name = "viewBiggest";
            this.viewBiggest.OptionsBehavior.AutoPopulateColumns = false;
            this.viewBiggest.OptionsBehavior.Editable = false;
            this.viewBiggest.OptionsCustomization.AllowGroup = false;
            this.viewBiggest.OptionsCustomization.AllowFilter = false;
            this.viewBiggest.OptionsDetail.EnableMasterViewMode = false;
            this.viewBiggest.OptionsFind.AllowFindPanel = false;
            this.viewBiggest.OptionsMenu.EnableColumnMenu = false;
            this.viewBiggest.OptionsView.ShowGroupPanel = false;
            this.viewBiggest.OptionsView.ShowIndicator = false;
            this.viewBiggest.VertScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Never;
            this.viewBiggest.ViewCaption = "Biggest";
            this.viewBiggest.Click += new System.EventHandler(this.OnTileClick);
            this.viewBiggest.DoubleClick += new System.EventHandler(this.OnTileDoubleClick);
            // 
            // grid
            // 
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            gridLevelNode1.LevelTemplate = this.viewFiles;
            gridLevelNode1.RelationName = "Files";
            gridLevelNode2.LevelTemplate = this.viewObjects;
            gridLevelNode2.RelationName = "Objects";
            gridLevelNode3.LevelTemplate = this.viewIndexes;
            gridLevelNode3.RelationName = "Indexes";
            gridLevelNode4.LevelTemplate = this.viewColumns;
            gridLevelNode4.RelationName = "Columns";
            gridLevelNode5.LevelTemplate = this.viewObjectIndexes;
            gridLevelNode5.RelationName = "Indexes";
            gridLevelNode6.LevelTemplate = this.viewPartitions;
            gridLevelNode6.RelationName = "Partitions";
            gridLevelNode7.LevelTemplate = this.viewPartitions;
            gridLevelNode7.RelationName = "Partitions";
            gridLevelNode8.LevelTemplate = this.viewBiggest;
            gridLevelNode8.RelationName = "Biggest";
            gridLevelNode2.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode4,
            gridLevelNode5,
            gridLevelNode6});
            gridLevelNode3.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode7});
            this.grid.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode1,
            gridLevelNode2,
            gridLevelNode3,
            gridLevelNode8});
            this.grid.Location = new System.Drawing.Point(1, 1);
            this.grid.MainView = this.view;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1188, 743);
            this.grid.TabIndex = 0;
            this.grid.ToolTipController = this.tips;
            this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewPartitions,
            this.viewObjectIndexes,
            this.viewColumns,
            this.view,
            this.viewObjects,
            this.viewIndexes,
            this.viewFiles,
            this.viewBiggest});
            // 
            // view
            // 
            this.view.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.view.Appearance.Empty.Options.UseBackColor = true;
            this.view.Appearance.SelectedRow.BackColor = System.Drawing.Color.Transparent;
            this.view.Appearance.SelectedRow.Options.UseBackColor = true;
            this.view.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.DatabaseId,
            this.DatabaseName,
            this.State,
            this.RecoveryModel,
            this.LogReuseWait,
            this.TotalSize,
            this.DataSize,
            this.DataUsedSize,
            this.LogSize,
            this.LogUsedSize,
            this.ReadSize,
            this.ReadRate,
            this.ReadLatency,
            this.WrittenSize,
            this.WriteRate,
            this.WriteLatency,
            this.FullBackupDate,
            this.FullBackupSize,
            this.DiffBackupDate,
            this.DiffBackupSize,
            this.LogBackupDate,
            this.LogBackupSize,
            this.IsReadOnly,
            this.IsAutoClose,
            this.Durability,
            this.UserAccess,
            this.CreatedAt});
            this.view.DetailVerticalIndent = 10;
            this.view.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridFormatRule1.Column = this.TotalSize;
            gridFormatRule1.ColumnApplyTo = this.TotalSize;
            gridFormatRule1.Name = "TotalSize";
            formatConditionRuleDataBar1.AllowNegativeAxis = false;
            formatConditionRuleDataBar1.DrawAxis = false;
            formatConditionRuleDataBar1.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar1.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            formatConditionRuleDataBar1.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar1.PredefinedName = null;
            formatConditionRuleDataBar1.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule1.Rule = formatConditionRuleDataBar1;
            gridFormatRule2.Column = this.DataSize;
            gridFormatRule2.ColumnApplyTo = this.DataSize;
            gridFormatRule2.Name = "DataSize";
            formatConditionRuleDataBar2.AllowNegativeAxis = false;
            formatConditionRuleDataBar2.DrawAxis = false;
            formatConditionRuleDataBar2.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar2.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            formatConditionRuleDataBar2.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar2.PredefinedName = null;
            formatConditionRuleDataBar2.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule2.Rule = formatConditionRuleDataBar2;
            gridFormatRule3.Column = this.DataUsedSize;
            gridFormatRule3.ColumnApplyTo = this.DataUsedSize;
            gridFormatRule3.Name = "DataUsedSize";
            formatConditionRuleDataBar3.AllowNegativeAxis = false;
            formatConditionRuleDataBar3.DrawAxis = false;
            formatConditionRuleDataBar3.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar3.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            formatConditionRuleDataBar3.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar3.PredefinedName = null;
            formatConditionRuleDataBar3.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule3.Rule = formatConditionRuleDataBar3;
            gridFormatRule4.Column = this.LogSize;
            gridFormatRule4.ColumnApplyTo = this.LogSize;
            gridFormatRule4.Name = "LogSize";
            formatConditionRuleDataBar4.AllowNegativeAxis = false;
            formatConditionRuleDataBar4.DrawAxis = false;
            formatConditionRuleDataBar4.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar4.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            formatConditionRuleDataBar4.MinimumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar4.PredefinedName = null;
            formatConditionRuleDataBar4.RightToLeft = DevExpress.Utils.DefaultBoolean.False;
            gridFormatRule4.Rule = formatConditionRuleDataBar4;
            gridFormatRule5.Column = this.LogUsedSize;
            gridFormatRule5.ColumnApplyTo = this.LogUsedSize;
            gridFormatRule5.Name = "LogUsedSize";
            formatConditionRuleDataBar5.AllowNegativeAxis = false;
            formatConditionRuleDataBar5.DrawAxis = false;
            formatConditionRuleDataBar5.MaximumType = DevExpress.XtraEditors.FormatConditionValueType.Number;
            formatConditionRuleDataBar5.Minimum = new decimal(new int[] {
            0,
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
            this.view.LevelIndent = 1;
            this.view.Name = "view";
            this.view.OptionsBehavior.Editable = false;
            this.view.OptionsClipboard.AllowCopy = DevExpress.Utils.DefaultBoolean.True;
            this.view.OptionsClipboard.CopyColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.view.OptionsCustomization.AllowGroup = false;
            this.view.OptionsDetail.AllowExpandEmptyDetails = true;
            this.view.OptionsDetail.EnableDetailToolTip = false;
            this.view.OptionsDetail.ShowDetailTabs = true;
            this.view.OptionsDetail.SmartDetailExpandButtonMode = DevExpress.XtraGrid.Views.Grid.DetailExpandButtonMode.AlwaysEnabled;
            this.view.OptionsFind.AllowFindPanel = false;
            this.view.OptionsFind.FindMode = DevExpress.XtraEditors.FindMode.Always;
            this.view.OptionsFind.FindNullPrompt = "";
            this.view.OptionsFind.ShowClearButton = false;
            this.view.OptionsFind.ShowCloseButton = false;
            this.view.OptionsFind.ShowFindButton = false;
            this.view.OptionsMenu.EnableGroupPanelMenu = false;
            this.view.OptionsMenu.ShowAddNewSummaryItem = DevExpress.Utils.DefaultBoolean.False;
            this.view.OptionsMenu.ShowAutoFilterRowItem = false;
            this.view.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.view.OptionsSelection.EnableAppearanceHideSelection = false;
            this.view.OptionsView.ColumnAutoWidth = false;
            this.view.OptionsView.ShowGroupPanel = false;
            this.view.OptionsView.ShowIndicator = false;
            this.view.MasterRowGetRelationCount += new DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationCountEventHandler(this.OnGetDatabaseTabs);
            this.view.MasterRowExpanded += new DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventHandler(this.OnDatabaseExpanded);
            this.view.DetailTabStyle += new System.EventHandler<DevExpress.XtraGrid.Views.Grid.DetailTabStyleEventArgs>(this.OnTabStyle);
            this.view.DoubleClick += new System.EventHandler(this.OnRowDoubleClick);
            this.view.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.TotalSize, DevExpress.Data.ColumnSortOrder.Descending)});
            // 
            // DatabaseId
            // 
            this.DatabaseId.Caption = "ID";
            this.DatabaseId.FieldName = "DatabaseId";
            this.DatabaseId.Name = "DatabaseId";
            this.DatabaseId.Visible = true;
            this.DatabaseId.VisibleIndex = 0;
            this.DatabaseId.Width = 50;
            // 
            // DatabaseName
            // 
            this.DatabaseName.Caption = "Database";
            this.DatabaseName.FieldName = "DatabaseName";
            this.DatabaseName.Name = "DatabaseName";
            this.DatabaseName.OptionsColumn.AllowShowHide = false;
            this.DatabaseName.Visible = true;
            this.DatabaseName.VisibleIndex = 1;
            this.DatabaseName.Width = 150;
            // 
            // State
            // 
            this.State.AppearanceCell.Options.UseTextOptions = true;
            this.State.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.State.Caption = "State";
            this.State.FieldName = "State";
            this.State.Name = "State";
            this.State.Visible = true;
            this.State.VisibleIndex = 2;
            this.State.Width = 80;
            // 
            // RecoveryModel
            // 
            this.RecoveryModel.AppearanceCell.Options.UseTextOptions = true;
            this.RecoveryModel.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.RecoveryModel.Caption = "Recovery";
            this.RecoveryModel.FieldName = "RecoveryModel";
            this.RecoveryModel.Name = "RecoveryModel";
            this.RecoveryModel.Visible = true;
            this.RecoveryModel.VisibleIndex = 3;
            this.RecoveryModel.Width = 80;
            // 
            // LogReuseWait
            // 
            this.LogReuseWait.AppearanceCell.Options.UseTextOptions = true;
            this.LogReuseWait.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.LogReuseWait.Caption = "Log Reuse Wait";
            this.LogReuseWait.FieldName = "LogReuseWait";
            this.LogReuseWait.Name = "LogReuseWait";
            this.LogReuseWait.Visible = true;
            this.LogReuseWait.VisibleIndex = 4;
            this.LogReuseWait.Width = 110;
            // 
            // TotalSize
            // 
            this.TotalSize.Caption = "Total Size";
            this.TotalSize.FieldName = "TotalSize";
            this.TotalSize.Name = "TotalSize";
            this.TotalSize.Visible = true;
            this.TotalSize.VisibleIndex = 5;
            this.TotalSize.Width = 95;
            // 
            // DataSize
            // 
            this.DataSize.Caption = "Data Size";
            this.DataSize.FieldName = "DataSize";
            this.DataSize.Name = "DataSize";
            this.DataSize.Visible = true;
            this.DataSize.VisibleIndex = 6;
            this.DataSize.Width = 95;
            // 
            // DataUsedSize
            // 
            this.DataUsedSize.Caption = "Data Used";
            this.DataUsedSize.FieldName = "DataUsedSize";
            this.DataUsedSize.Name = "DataUsedSize";
            this.DataUsedSize.Visible = true;
            this.DataUsedSize.VisibleIndex = 7;
            this.DataUsedSize.Width = 95;
            // 
            // LogSize
            // 
            this.LogSize.Caption = "Log Size";
            this.LogSize.FieldName = "LogSize";
            this.LogSize.Name = "LogSize";
            this.LogSize.Visible = true;
            this.LogSize.VisibleIndex = 8;
            this.LogSize.Width = 95;
            // 
            // LogUsedSize
            // 
            this.LogUsedSize.Caption = "Log Used";
            this.LogUsedSize.FieldName = "LogUsedSize";
            this.LogUsedSize.Name = "LogUsedSize";
            this.LogUsedSize.Visible = true;
            this.LogUsedSize.VisibleIndex = 9;
            this.LogUsedSize.Width = 95;
            // 
            // ReadSize
            // 
            this.ReadSize.Caption = "Read";
            this.ReadSize.FieldName = "ReadSize";
            this.ReadSize.Name = "ReadSize";
            this.ReadSize.Visible = true;
            this.ReadSize.VisibleIndex = 10;
            this.ReadSize.Width = 90;
            // 
            // WrittenSize
            // 
            this.WrittenSize.Caption = "Written";
            this.WrittenSize.FieldName = "WrittenSize";
            this.WrittenSize.Name = "WrittenSize";
            this.WrittenSize.Visible = true;
            this.WrittenSize.VisibleIndex = 13;
            this.WrittenSize.Width = 90;
            // 
            // ReadRate
            // 
            this.ReadRate.Caption = "Read/s";
            this.ReadRate.FieldName = "ReadRate";
            this.ReadRate.Name = "ReadRate";
            this.ReadRate.Visible = true;
            this.ReadRate.VisibleIndex = 11;
            this.ReadRate.Width = 85;
            // 
            // WriteRate
            // 
            this.WriteRate.Caption = "Write/s";
            this.WriteRate.FieldName = "WriteRate";
            this.WriteRate.Name = "WriteRate";
            this.WriteRate.Visible = true;
            this.WriteRate.VisibleIndex = 14;
            this.WriteRate.Width = 85;
            // 
            // ReadLatency
            // 
            this.ReadLatency.Caption = "Read Latency";
            this.ReadLatency.FieldName = "ReadLatency";
            this.ReadLatency.Name = "ReadLatency";
            this.ReadLatency.Visible = true;
            this.ReadLatency.VisibleIndex = 12;
            this.ReadLatency.Width = 85;
            // 
            // WriteLatency
            // 
            this.WriteLatency.Caption = "Write Latency";
            this.WriteLatency.FieldName = "WriteLatency";
            this.WriteLatency.Name = "WriteLatency";
            this.WriteLatency.Visible = true;
            this.WriteLatency.VisibleIndex = 15;
            this.WriteLatency.Width = 85;
            // 
            // FullBackupDate
            // 
            this.FullBackupDate.AppearanceCell.Options.UseTextOptions = true;
            this.FullBackupDate.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.FullBackupDate.Caption = "Full Backup";
            this.FullBackupDate.FieldName = "FullBackupDate";
            this.FullBackupDate.Name = "FullBackupDate";
            this.FullBackupDate.Visible = true;
            this.FullBackupDate.VisibleIndex = 16;
            this.FullBackupDate.Width = 110;
            // 
            // FullBackupSize
            // 
            this.FullBackupSize.Caption = "Full Backup Size";
            this.FullBackupSize.FieldName = "FullBackupSize";
            this.FullBackupSize.Name = "FullBackupSize";
            this.FullBackupSize.Visible = true;
            this.FullBackupSize.VisibleIndex = 17;
            this.FullBackupSize.Width = 100;
            // 
            // DiffBackupDate
            // 
            this.DiffBackupDate.AppearanceCell.Options.UseTextOptions = true;
            this.DiffBackupDate.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DiffBackupDate.Caption = "Diff Backup";
            this.DiffBackupDate.FieldName = "DiffBackupDate";
            this.DiffBackupDate.Name = "DiffBackupDate";
            this.DiffBackupDate.Visible = true;
            this.DiffBackupDate.VisibleIndex = 18;
            this.DiffBackupDate.Width = 110;
            // 
            // DiffBackupSize
            // 
            this.DiffBackupSize.Caption = "Diff Backup Size";
            this.DiffBackupSize.FieldName = "DiffBackupSize";
            this.DiffBackupSize.Name = "DiffBackupSize";
            this.DiffBackupSize.Visible = true;
            this.DiffBackupSize.VisibleIndex = 19;
            this.DiffBackupSize.Width = 100;
            // 
            // LogBackupDate
            // 
            this.LogBackupDate.AppearanceCell.Options.UseTextOptions = true;
            this.LogBackupDate.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.LogBackupDate.Caption = "Log Backup";
            this.LogBackupDate.FieldName = "LogBackupDate";
            this.LogBackupDate.Name = "LogBackupDate";
            this.LogBackupDate.Visible = true;
            this.LogBackupDate.VisibleIndex = 20;
            this.LogBackupDate.Width = 110;
            // 
            // LogBackupSize
            // 
            this.LogBackupSize.Caption = "Log Backup Size";
            this.LogBackupSize.FieldName = "LogBackupSize";
            this.LogBackupSize.Name = "LogBackupSize";
            this.LogBackupSize.Visible = true;
            this.LogBackupSize.VisibleIndex = 21;
            this.LogBackupSize.Width = 100;
            // 
            // IsReadOnly
            // 
            this.IsReadOnly.Caption = "Read Only";
            this.IsReadOnly.FieldName = "IsReadOnly";
            this.IsReadOnly.Name = "IsReadOnly";
            this.IsReadOnly.Visible = true;
            this.IsReadOnly.VisibleIndex = 22;
            this.IsReadOnly.Width = 70;
            // 
            // IsAutoClose
            // 
            this.IsAutoClose.Caption = "Auto Close";
            this.IsAutoClose.FieldName = "IsAutoClose";
            this.IsAutoClose.Name = "IsAutoClose";
            this.IsAutoClose.Visible = true;
            this.IsAutoClose.VisibleIndex = 23;
            this.IsAutoClose.Width = 75;
            // 
            // Durability
            // 
            this.Durability.AppearanceCell.Options.UseTextOptions = true;
            this.Durability.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Durability.Caption = "Durability";
            this.Durability.FieldName = "Durability";
            this.Durability.Name = "Durability";
            this.Durability.Visible = true;
            this.Durability.VisibleIndex = 24;
            this.Durability.Width = 80;
            // 
            // UserAccess
            // 
            this.UserAccess.AppearanceCell.Options.UseTextOptions = true;
            this.UserAccess.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.UserAccess.Caption = "User Access";
            this.UserAccess.FieldName = "UserAccess";
            this.UserAccess.Name = "UserAccess";
            this.UserAccess.Visible = true;
            this.UserAccess.VisibleIndex = 25;
            this.UserAccess.Width = 80;
            // 
            // CreatedAt
            // 
            this.CreatedAt.AppearanceCell.Options.UseTextOptions = true;
            this.CreatedAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CreatedAt.Caption = "Create Date";
            this.CreatedAt.FieldName = "CreatedAt";
            this.CreatedAt.Name = "CreatedAt";
            this.CreatedAt.Visible = true;
            this.CreatedAt.VisibleIndex = 26;
            this.CreatedAt.Width = 110;
            // 
            // objectObjectId
            // 
            this.objectObjectId.Caption = "ID";
            this.objectObjectId.FieldName = "ObjectId";
            this.objectObjectId.Name = "objectObjectId";
            this.objectObjectId.Visible = true;
            this.objectObjectId.VisibleIndex = 0;
            this.objectObjectId.Width = 85;
            // 
            // objectSchemaName
            // 
            this.objectSchemaName.Caption = "Schema";
            this.objectSchemaName.FieldName = "SchemaName";
            this.objectSchemaName.Name = "objectSchemaName";
            this.objectSchemaName.Visible = true;
            this.objectSchemaName.VisibleIndex = 2;
            this.objectSchemaName.Width = 60;
            // 
            // objectObjectName
            // 
            this.objectObjectName.Caption = "Object";
            this.objectObjectName.FieldName = "ObjectName";
            this.objectObjectName.Name = "objectObjectName";
            this.objectObjectName.Visible = true;
            this.objectObjectName.VisibleIndex = 3;
            this.objectObjectName.Width = 200;
            // 
            // objectObjectType
            // 
            this.objectObjectType.AppearanceCell.Options.UseTextOptions = true;
            this.objectObjectType.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.objectObjectType.Caption = "Type";
            this.objectObjectType.FieldName = "ObjectType";
            this.objectObjectType.Name = "objectObjectType";
            this.objectObjectType.Visible = true;
            this.objectObjectType.VisibleIndex = 21;
            this.objectObjectType.Width = 50;
            // 
            // objectIsSystem
            // 
            this.objectIsSystem.Caption = "System";
            this.objectIsSystem.FieldName = "IsSystem";
            this.objectIsSystem.Name = "objectIsSystem";
            this.objectIsSystem.Visible = true;
            this.objectIsSystem.VisibleIndex = 19;
            this.objectIsSystem.Width = 50;
            // 
            // objectIsPartitioned
            // 
            this.objectIsPartitioned.Caption = "Partitioned";
            this.objectIsPartitioned.FieldName = "IsPartitioned";
            this.objectIsPartitioned.Name = "objectIsPartitioned";
            this.objectIsPartitioned.Visible = true;
            this.objectIsPartitioned.VisibleIndex = 20;
            this.objectIsPartitioned.Width = 70;
            // 
            // objectStorageType
            // 
            this.objectStorageType.AppearanceCell.Options.UseTextOptions = true;
            this.objectStorageType.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.objectStorageType.Caption = "Storage";
            this.objectStorageType.FieldName = "StorageType";
            this.objectStorageType.Name = "objectStorageType";
            this.objectStorageType.Visible = true;
            this.objectStorageType.VisibleIndex = 22;
            this.objectStorageType.Width = 55;
            // 
            // objectIndexCount
            // 
            this.objectIndexCount.AppearanceCell.Options.UseTextOptions = true;
            this.objectIndexCount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.objectIndexCount.Caption = "Indexes";
            this.objectIndexCount.FieldName = "IndexCount";
            this.objectIndexCount.Name = "objectIndexCount";
            this.objectIndexCount.Visible = true;
            this.objectIndexCount.VisibleIndex = 1;
            this.objectIndexCount.Width = 55;
            // 
            // objectSize
            // 
            this.objectSize.Caption = "Total Size";
            this.objectSize.FieldName = "Size";
            this.objectSize.Name = "objectSize";
            this.objectSize.Visible = true;
            this.objectSize.VisibleIndex = 4;
            this.objectSize.Width = 95;
            // 
            // objectDataSize
            // 
            this.objectDataSize.Caption = "Data Size";
            this.objectDataSize.FieldName = "DataSize";
            this.objectDataSize.Name = "objectDataSize";
            this.objectDataSize.Visible = true;
            this.objectDataSize.VisibleIndex = 5;
            this.objectDataSize.Width = 95;
            // 
            // objectIndexSize
            // 
            this.objectIndexSize.Caption = "Index Size";
            this.objectIndexSize.FieldName = "IndexSize";
            this.objectIndexSize.Name = "objectIndexSize";
            this.objectIndexSize.Visible = true;
            this.objectIndexSize.VisibleIndex = 6;
            this.objectIndexSize.Width = 90;
            // 
            // objectUncompressedSize
            // 
            this.objectUncompressedSize.Caption = "Uncompressed";
            this.objectUncompressedSize.FieldName = "UncompressedSize";
            this.objectUncompressedSize.Name = "objectUncompressedSize";
            this.objectUncompressedSize.Visible = true;
            this.objectUncompressedSize.VisibleIndex = 7;
            this.objectUncompressedSize.Width = 95;
            // 
            // objectUnusedSpace
            // 
            this.objectUnusedSpace.Caption = "Unused Space";
            this.objectUnusedSpace.FieldName = "UnusedSpace";
            this.objectUnusedSpace.Name = "objectUnusedSpace";
            this.objectUnusedSpace.Visible = true;
            this.objectUnusedSpace.VisibleIndex = 8;
            this.objectUnusedSpace.Width = 90;
            // 
            // objectTotalRows
            // 
            this.objectTotalRows.Caption = "Rows";
            this.objectTotalRows.FieldName = "TotalRows";
            this.objectTotalRows.Name = "objectTotalRows";
            this.objectTotalRows.Visible = true;
            this.objectTotalRows.VisibleIndex = 9;
            this.objectTotalRows.Width = 100;
            // 
            // objectTotalSeeks
            // 
            this.objectTotalSeeks.Caption = "Seeks";
            this.objectTotalSeeks.FieldName = "TotalSeeks";
            this.objectTotalSeeks.Name = "objectTotalSeeks";
            this.objectTotalSeeks.Visible = true;
            this.objectTotalSeeks.VisibleIndex = 10;
            this.objectTotalSeeks.Width = 90;
            // 
            // objectTotalScans
            // 
            this.objectTotalScans.Caption = "Scans";
            this.objectTotalScans.FieldName = "TotalScans";
            this.objectTotalScans.Name = "objectTotalScans";
            this.objectTotalScans.Visible = true;
            this.objectTotalScans.VisibleIndex = 11;
            this.objectTotalScans.Width = 90;
            // 
            // objectTotalLookups
            // 
            this.objectTotalLookups.Caption = "Lookups";
            this.objectTotalLookups.FieldName = "TotalLookups";
            this.objectTotalLookups.Name = "objectTotalLookups";
            this.objectTotalLookups.Visible = true;
            this.objectTotalLookups.VisibleIndex = 12;
            this.objectTotalLookups.Width = 90;
            // 
            // objectTotalUpdates
            // 
            this.objectTotalUpdates.Caption = "Updates";
            this.objectTotalUpdates.FieldName = "TotalUpdates";
            this.objectTotalUpdates.Name = "objectTotalUpdates";
            this.objectTotalUpdates.Visible = true;
            this.objectTotalUpdates.VisibleIndex = 13;
            this.objectTotalUpdates.Width = 90;
            // 
            // objectLastReadAt
            // 
            this.objectLastReadAt.AppearanceCell.Options.UseTextOptions = true;
            this.objectLastReadAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.objectLastReadAt.Caption = "Last Read";
            this.objectLastReadAt.FieldName = "LastReadAt";
            this.objectLastReadAt.Name = "objectLastReadAt";
            this.objectLastReadAt.Visible = true;
            this.objectLastReadAt.VisibleIndex = 14;
            this.objectLastReadAt.Width = 110;
            // 
            // objectLastWriteAt
            // 
            this.objectLastWriteAt.AppearanceCell.Options.UseTextOptions = true;
            this.objectLastWriteAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.objectLastWriteAt.Caption = "Last Write";
            this.objectLastWriteAt.FieldName = "LastWriteAt";
            this.objectLastWriteAt.Name = "objectLastWriteAt";
            this.objectLastWriteAt.Visible = true;
            this.objectLastWriteAt.VisibleIndex = 15;
            this.objectLastWriteAt.Width = 110;
            // 
            // objectCreatedAt
            // 
            this.objectCreatedAt.AppearanceCell.Options.UseTextOptions = true;
            this.objectCreatedAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.objectCreatedAt.Caption = "Create Date";
            this.objectCreatedAt.FieldName = "CreatedAt";
            this.objectCreatedAt.Name = "objectCreatedAt";
            this.objectCreatedAt.Visible = true;
            this.objectCreatedAt.VisibleIndex = 17;
            this.objectCreatedAt.Width = 110;
            // 
            // objectModifiedAt
            // 
            this.objectModifiedAt.AppearanceCell.Options.UseTextOptions = true;
            this.objectModifiedAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.objectModifiedAt.Caption = "Modify Date";
            this.objectModifiedAt.FieldName = "ModifiedAt";
            this.objectModifiedAt.Name = "objectModifiedAt";
            this.objectModifiedAt.Visible = true;
            this.objectModifiedAt.VisibleIndex = 18;
            this.objectModifiedAt.Width = 110;
            // 
            // objectIsUnused
            // 
            this.objectIsUnused.Caption = "Unused";
            this.objectIsUnused.FieldName = "IsUnused";
            this.objectIsUnused.Name = "objectIsUnused";
            this.objectIsUnused.Visible = true;
            this.objectIsUnused.VisibleIndex = 16;
            this.objectIsUnused.Width = 55;
            // 
            // indexTotalSize
            // 
            this.indexTotalSize.Caption = "Total Size";
            this.indexTotalSize.FieldName = "TotalSize";
            this.indexTotalSize.Name = "indexTotalSize";
            this.indexTotalSize.Visible = true;
            this.indexTotalSize.VisibleIndex = 0;
            this.indexTotalSize.Width = 95;
            // 
            // indexSchemaName
            // 
            this.indexSchemaName.Caption = "Schema";
            this.indexSchemaName.FieldName = "SchemaName";
            this.indexSchemaName.Name = "indexSchemaName";
            this.indexSchemaName.Visible = true;
            this.indexSchemaName.VisibleIndex = 2;
            this.indexSchemaName.Width = 60;
            // 
            // indexObjectName
            // 
            this.indexObjectName.Caption = "Object";
            this.indexObjectName.FieldName = "ObjectName";
            this.indexObjectName.Name = "indexObjectName";
            this.indexObjectName.Visible = true;
            this.indexObjectName.VisibleIndex = 3;
            this.indexObjectName.Width = 160;
            // 
            // indexIndexName
            // 
            this.indexIndexName.Caption = "Index";
            this.indexIndexName.FieldName = "IndexName";
            this.indexIndexName.Name = "indexIndexName";
            this.indexIndexName.Visible = true;
            this.indexIndexName.VisibleIndex = 4;
            this.indexIndexName.Width = 220;
            // 
            // indexIndexType
            // 
            this.indexIndexType.Caption = "Type";
            this.indexIndexType.FieldName = "IndexType";
            this.indexIndexType.Name = "indexIndexType";
            this.indexIndexType.Visible = true;
            this.indexIndexType.VisibleIndex = 7;
            this.indexIndexType.Width = 100;
            // 
            // indexIndexColumns
            // 
            this.indexIndexColumns.Caption = "Key Columns";
            this.indexIndexColumns.FieldName = "IndexColumns";
            this.indexIndexColumns.Name = "indexIndexColumns";
            this.indexIndexColumns.Visible = true;
            this.indexIndexColumns.VisibleIndex = 5;
            this.indexIndexColumns.Width = 160;
            // 
            // indexIncludedColumns
            // 
            this.indexIncludedColumns.Caption = "Included Columns";
            this.indexIncludedColumns.FieldName = "IncludedColumns";
            this.indexIncludedColumns.Name = "indexIncludedColumns";
            this.indexIncludedColumns.Visible = true;
            this.indexIncludedColumns.VisibleIndex = 6;
            this.indexIncludedColumns.Width = 150;
            // 
            // indexSize
            // 
            this.indexSize.Caption = "Index Size";
            this.indexSize.FieldName = "Size";
            this.indexSize.Name = "indexSize";
            this.indexSize.Visible = true;
            this.indexSize.VisibleIndex = 8;
            this.indexSize.Width = 90;
            // 
            // indexUncompressedSize
            // 
            this.indexUncompressedSize.Caption = "Uncompressed";
            this.indexUncompressedSize.FieldName = "UncompressedSize";
            this.indexUncompressedSize.Name = "indexUncompressedSize";
            this.indexUncompressedSize.Visible = true;
            this.indexUncompressedSize.VisibleIndex = 9;
            this.indexUncompressedSize.Width = 95;
            // 
            // indexUnusedSpace
            // 
            this.indexUnusedSpace.Caption = "Unused Space";
            this.indexUnusedSpace.FieldName = "UnusedSpace";
            this.indexUnusedSpace.Name = "indexUnusedSpace";
            this.indexUnusedSpace.Visible = true;
            this.indexUnusedSpace.VisibleIndex = 10;
            this.indexUnusedSpace.Width = 90;
            // 
            // indexTotalRows
            // 
            this.indexTotalRows.Caption = "Rows";
            this.indexTotalRows.FieldName = "TotalRows";
            this.indexTotalRows.Name = "indexTotalRows";
            this.indexTotalRows.Visible = true;
            this.indexTotalRows.VisibleIndex = 11;
            this.indexTotalRows.Width = 100;
            // 
            // indexPartitionCount
            // 
            this.indexPartitionCount.AppearanceCell.Options.UseTextOptions = true;
            this.indexPartitionCount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.indexPartitionCount.Caption = "Partitions";
            this.indexPartitionCount.FieldName = "PartitionCount";
            this.indexPartitionCount.Name = "indexPartitionCount";
            this.indexPartitionCount.Visible = true;
            this.indexPartitionCount.VisibleIndex = 12;
            this.indexPartitionCount.Width = 60;
            // 
            // indexTotalSeeks
            // 
            this.indexTotalSeeks.Caption = "Seeks";
            this.indexTotalSeeks.FieldName = "TotalSeeks";
            this.indexTotalSeeks.Name = "indexTotalSeeks";
            this.indexTotalSeeks.Visible = true;
            this.indexTotalSeeks.VisibleIndex = 13;
            this.indexTotalSeeks.Width = 90;
            // 
            // indexTotalScans
            // 
            this.indexTotalScans.Caption = "Scans";
            this.indexTotalScans.FieldName = "TotalScans";
            this.indexTotalScans.Name = "indexTotalScans";
            this.indexTotalScans.Visible = true;
            this.indexTotalScans.VisibleIndex = 14;
            this.indexTotalScans.Width = 90;
            // 
            // indexTotalLookups
            // 
            this.indexTotalLookups.Caption = "Lookups";
            this.indexTotalLookups.FieldName = "TotalLookups";
            this.indexTotalLookups.Name = "indexTotalLookups";
            this.indexTotalLookups.Visible = true;
            this.indexTotalLookups.VisibleIndex = 15;
            this.indexTotalLookups.Width = 90;
            // 
            // indexTotalUpdates
            // 
            this.indexTotalUpdates.Caption = "Updates";
            this.indexTotalUpdates.FieldName = "TotalUpdates";
            this.indexTotalUpdates.Name = "indexTotalUpdates";
            this.indexTotalUpdates.Visible = true;
            this.indexTotalUpdates.VisibleIndex = 16;
            this.indexTotalUpdates.Width = 90;
            // 
            // indexLastReadAt
            // 
            this.indexLastReadAt.AppearanceCell.Options.UseTextOptions = true;
            this.indexLastReadAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.indexLastReadAt.Caption = "Last Read";
            this.indexLastReadAt.FieldName = "LastReadAt";
            this.indexLastReadAt.Name = "indexLastReadAt";
            this.indexLastReadAt.Visible = true;
            this.indexLastReadAt.VisibleIndex = 17;
            this.indexLastReadAt.Width = 110;
            // 
            // indexLastWriteAt
            // 
            this.indexLastWriteAt.AppearanceCell.Options.UseTextOptions = true;
            this.indexLastWriteAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.indexLastWriteAt.Caption = "Last Write";
            this.indexLastWriteAt.FieldName = "LastWriteAt";
            this.indexLastWriteAt.Name = "indexLastWriteAt";
            this.indexLastWriteAt.Visible = true;
            this.indexLastWriteAt.VisibleIndex = 18;
            this.indexLastWriteAt.Width = 110;
            // 
            // indexIsUnused
            // 
            this.indexIsUnused.Caption = "Unused";
            this.indexIsUnused.FieldName = "IsUnused";
            this.indexIsUnused.Name = "indexIsUnused";
            this.indexIsUnused.Visible = true;
            this.indexIsUnused.VisibleIndex = 19;
            this.indexIsUnused.Width = 55;
            // 
            // indexIsPK
            // 
            this.indexIsPK.Caption = "PK";
            this.indexIsPK.FieldName = "IsPK";
            this.indexIsPK.Name = "indexIsPK";
            this.indexIsPK.Visible = true;
            this.indexIsPK.VisibleIndex = 20;
            this.indexIsPK.Width = 40;
            // 
            // indexIsUnique
            // 
            this.indexIsUnique.Caption = "Unique";
            this.indexIsUnique.FieldName = "IsUnique";
            this.indexIsUnique.Name = "indexIsUnique";
            this.indexIsUnique.Visible = true;
            this.indexIsUnique.VisibleIndex = 21;
            this.indexIsUnique.Width = 50;
            // 
            // indexIsDisabled
            // 
            this.indexIsDisabled.Caption = "Disabled";
            this.indexIsDisabled.FieldName = "IsDisabled";
            this.indexIsDisabled.Name = "indexIsDisabled";
            this.indexIsDisabled.Visible = true;
            this.indexIsDisabled.VisibleIndex = 22;
            this.indexIsDisabled.Width = 55;
            // 
            // indexIndexFillFactor
            // 
            this.indexIndexFillFactor.AppearanceCell.Options.UseTextOptions = true;
            this.indexIndexFillFactor.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.indexIndexFillFactor.Caption = "Fill Factor";
            this.indexIndexFillFactor.FieldName = "IndexFillFactor";
            this.indexIndexFillFactor.Name = "indexIndexFillFactor";
            this.indexIndexFillFactor.Visible = true;
            this.indexIndexFillFactor.VisibleIndex = 23;
            this.indexIndexFillFactor.Width = 50;
            // 
            // indexIndexFilter
            // 
            this.indexIndexFilter.Caption = "Filter";
            this.indexIndexFilter.FieldName = "IndexFilter";
            this.indexIndexFilter.Name = "indexIndexFilter";
            this.indexIndexFilter.Visible = true;
            this.indexIndexFilter.VisibleIndex = 24;
            this.indexIndexFilter.Width = 80;
            // 
            // indexFileGroupName
            // 
            this.indexFileGroupName.AppearanceCell.Options.UseTextOptions = true;
            this.indexFileGroupName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.indexFileGroupName.Caption = "File Group";
            this.indexFileGroupName.FieldName = "FileGroupName";
            this.indexFileGroupName.Name = "indexFileGroupName";
            this.indexFileGroupName.Visible = true;
            this.indexFileGroupName.VisibleIndex = 1;
            this.indexFileGroupName.Width = 75;
            // 
            // indexStatsUpdatedAt
            // 
            this.indexStatsUpdatedAt.AppearanceCell.Options.UseTextOptions = true;
            this.indexStatsUpdatedAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.indexStatsUpdatedAt.Caption = "Statistics";
            this.indexStatsUpdatedAt.FieldName = "StatsUpdatedAt";
            this.indexStatsUpdatedAt.Name = "indexStatsUpdatedAt";
            this.indexStatsUpdatedAt.Visible = true;
            this.indexStatsUpdatedAt.VisibleIndex = 25;
            this.indexStatsUpdatedAt.Width = 110;
            // 
            // indexStatsSampled
            // 
            this.indexStatsSampled.AppearanceCell.Options.UseTextOptions = true;
            this.indexStatsSampled.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.indexStatsSampled.Caption = "Sampled";
            this.indexStatsSampled.FieldName = "StatsSampled";
            this.indexStatsSampled.Name = "indexStatsSampled";
            this.indexStatsSampled.Visible = true;
            this.indexStatsSampled.VisibleIndex = 26;
            this.indexStatsSampled.Width = 60;
            // 
            // indexRowsSampled
            // 
            this.indexRowsSampled.Caption = "Rows Sampled";
            this.indexRowsSampled.FieldName = "RowsSampled";
            this.indexRowsSampled.Name = "indexRowsSampled";
            this.indexRowsSampled.Visible = true;
            this.indexRowsSampled.VisibleIndex = 27;
            this.indexRowsSampled.Width = 90;
            // 
            // indexSteps
            // 
            this.indexSteps.AppearanceCell.Options.UseTextOptions = true;
            this.indexSteps.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.indexSteps.Caption = "Steps";
            this.indexSteps.FieldName = "Steps";
            this.indexSteps.Name = "indexSteps";
            this.indexSteps.Visible = true;
            this.indexSteps.VisibleIndex = 28;
            this.indexSteps.Width = 50;
            // 
            // indexModificationCounter
            // 
            this.indexModificationCounter.Caption = "Modifications";
            this.indexModificationCounter.FieldName = "ModificationCounter";
            this.indexModificationCounter.Name = "indexModificationCounter";
            this.indexModificationCounter.Visible = true;
            this.indexModificationCounter.VisibleIndex = 29;
            this.indexModificationCounter.Width = 85;
            // 
            // columnColumnId
            // 
            this.columnColumnId.Caption = "ID";
            this.columnColumnId.FieldName = "ColumnId";
            this.columnColumnId.Name = "columnColumnId";
            this.columnColumnId.Visible = true;
            this.columnColumnId.VisibleIndex = 0;
            this.columnColumnId.Width = 40;
            // 
            // columnColumnName
            // 
            this.columnColumnName.Caption = "Column";
            this.columnColumnName.FieldName = "ColumnName";
            this.columnColumnName.Name = "columnColumnName";
            this.columnColumnName.Visible = true;
            this.columnColumnName.VisibleIndex = 1;
            this.columnColumnName.Width = 110;
            // 
            // columnDataType
            // 
            this.columnDataType.Caption = "Type";
            this.columnDataType.FieldName = "DataType";
            this.columnDataType.Name = "columnDataType";
            this.columnDataType.Visible = true;
            this.columnDataType.VisibleIndex = 2;
            this.columnDataType.Width = 130;
            // 
            // columnIsNullable
            // 
            this.columnIsNullable.Caption = "Nullable";
            this.columnIsNullable.FieldName = "IsNullable";
            this.columnIsNullable.Name = "columnIsNullable";
            this.columnIsNullable.Visible = true;
            this.columnIsNullable.VisibleIndex = 4;
            this.columnIsNullable.Width = 65;
            // 
            // columnIsIdentity
            // 
            this.columnIsIdentity.Caption = "Identity";
            this.columnIsIdentity.FieldName = "IsIdentity";
            this.columnIsIdentity.Name = "columnIsIdentity";
            this.columnIsIdentity.Visible = true;
            this.columnIsIdentity.VisibleIndex = 3;
            this.columnIsIdentity.Width = 65;
            // 
            // columnIsComputed
            // 
            this.columnIsComputed.Caption = "Computed";
            this.columnIsComputed.FieldName = "IsComputed";
            this.columnIsComputed.Name = "columnIsComputed";
            this.columnIsComputed.Visible = true;
            this.columnIsComputed.VisibleIndex = 5;
            this.columnIsComputed.Width = 65;
            // 
            // columnDefinition
            // 
            this.columnDefinition.Caption = "Default";
            this.columnDefinition.FieldName = "Definition";
            this.columnDefinition.Name = "columnDefinition";
            this.columnDefinition.Visible = true;
            this.columnDefinition.VisibleIndex = 6;
            this.columnDefinition.Width = 100;
            // 
            // columnCollation
            // 
            this.columnCollation.Caption = "Collation";
            this.columnCollation.FieldName = "Collation";
            this.columnCollation.Name = "columnCollation";
            this.columnCollation.Visible = true;
            this.columnCollation.VisibleIndex = 7;
            this.columnCollation.Width = 150;
            // 
            // ofObjectIndexName
            // 
            this.ofObjectIndexName.Caption = "Index";
            this.ofObjectIndexName.FieldName = "IndexName";
            this.ofObjectIndexName.Name = "ofObjectIndexName";
            this.ofObjectIndexName.Visible = true;
            this.ofObjectIndexName.VisibleIndex = 1;
            this.ofObjectIndexName.Width = 220;
            // 
            // ofObjectIndexType
            // 
            this.ofObjectIndexType.Caption = "Type";
            this.ofObjectIndexType.FieldName = "IndexType";
            this.ofObjectIndexType.Name = "ofObjectIndexType";
            this.ofObjectIndexType.Visible = true;
            this.ofObjectIndexType.VisibleIndex = 4;
            this.ofObjectIndexType.Width = 100;
            // 
            // ofObjectIndexColumns
            // 
            this.ofObjectIndexColumns.Caption = "Key Columns";
            this.ofObjectIndexColumns.FieldName = "IndexColumns";
            this.ofObjectIndexColumns.Name = "ofObjectIndexColumns";
            this.ofObjectIndexColumns.Visible = true;
            this.ofObjectIndexColumns.VisibleIndex = 2;
            this.ofObjectIndexColumns.Width = 160;
            // 
            // ofObjectIncludedColumns
            // 
            this.ofObjectIncludedColumns.Caption = "Included Columns";
            this.ofObjectIncludedColumns.FieldName = "IncludedColumns";
            this.ofObjectIncludedColumns.Name = "ofObjectIncludedColumns";
            this.ofObjectIncludedColumns.Visible = true;
            this.ofObjectIncludedColumns.VisibleIndex = 3;
            this.ofObjectIncludedColumns.Width = 150;
            // 
            // ofObjectSize
            // 
            this.ofObjectSize.Caption = "Index Size";
            this.ofObjectSize.FieldName = "Size";
            this.ofObjectSize.Name = "ofObjectSize";
            this.ofObjectSize.Visible = true;
            this.ofObjectSize.VisibleIndex = 5;
            this.ofObjectSize.Width = 90;
            // 
            // ofObjectUncompressedSize
            // 
            this.ofObjectUncompressedSize.Caption = "Uncompressed";
            this.ofObjectUncompressedSize.FieldName = "UncompressedSize";
            this.ofObjectUncompressedSize.Name = "ofObjectUncompressedSize";
            this.ofObjectUncompressedSize.Visible = true;
            this.ofObjectUncompressedSize.VisibleIndex = 6;
            this.ofObjectUncompressedSize.Width = 95;
            // 
            // ofObjectUnusedSpace
            // 
            this.ofObjectUnusedSpace.Caption = "Unused Space";
            this.ofObjectUnusedSpace.FieldName = "UnusedSpace";
            this.ofObjectUnusedSpace.Name = "ofObjectUnusedSpace";
            this.ofObjectUnusedSpace.Visible = true;
            this.ofObjectUnusedSpace.VisibleIndex = 7;
            this.ofObjectUnusedSpace.Width = 90;
            // 
            // ofObjectTotalRows
            // 
            this.ofObjectTotalRows.Caption = "Rows";
            this.ofObjectTotalRows.FieldName = "TotalRows";
            this.ofObjectTotalRows.Name = "ofObjectTotalRows";
            this.ofObjectTotalRows.Visible = true;
            this.ofObjectTotalRows.VisibleIndex = 8;
            this.ofObjectTotalRows.Width = 100;
            // 
            // ofObjectPartitionCount
            // 
            this.ofObjectPartitionCount.AppearanceCell.Options.UseTextOptions = true;
            this.ofObjectPartitionCount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ofObjectPartitionCount.Caption = "Partitions";
            this.ofObjectPartitionCount.FieldName = "PartitionCount";
            this.ofObjectPartitionCount.Name = "ofObjectPartitionCount";
            this.ofObjectPartitionCount.Visible = true;
            this.ofObjectPartitionCount.VisibleIndex = 9;
            this.ofObjectPartitionCount.Width = 60;
            // 
            // ofObjectTotalSeeks
            // 
            this.ofObjectTotalSeeks.Caption = "Seeks";
            this.ofObjectTotalSeeks.FieldName = "TotalSeeks";
            this.ofObjectTotalSeeks.Name = "ofObjectTotalSeeks";
            this.ofObjectTotalSeeks.Visible = true;
            this.ofObjectTotalSeeks.VisibleIndex = 10;
            this.ofObjectTotalSeeks.Width = 90;
            // 
            // ofObjectTotalScans
            // 
            this.ofObjectTotalScans.Caption = "Scans";
            this.ofObjectTotalScans.FieldName = "TotalScans";
            this.ofObjectTotalScans.Name = "ofObjectTotalScans";
            this.ofObjectTotalScans.Visible = true;
            this.ofObjectTotalScans.VisibleIndex = 11;
            this.ofObjectTotalScans.Width = 90;
            // 
            // ofObjectTotalLookups
            // 
            this.ofObjectTotalLookups.Caption = "Lookups";
            this.ofObjectTotalLookups.FieldName = "TotalLookups";
            this.ofObjectTotalLookups.Name = "ofObjectTotalLookups";
            this.ofObjectTotalLookups.Visible = true;
            this.ofObjectTotalLookups.VisibleIndex = 12;
            this.ofObjectTotalLookups.Width = 90;
            // 
            // ofObjectTotalUpdates
            // 
            this.ofObjectTotalUpdates.Caption = "Updates";
            this.ofObjectTotalUpdates.FieldName = "TotalUpdates";
            this.ofObjectTotalUpdates.Name = "ofObjectTotalUpdates";
            this.ofObjectTotalUpdates.Visible = true;
            this.ofObjectTotalUpdates.VisibleIndex = 13;
            this.ofObjectTotalUpdates.Width = 90;
            // 
            // ofObjectLastReadAt
            // 
            this.ofObjectLastReadAt.AppearanceCell.Options.UseTextOptions = true;
            this.ofObjectLastReadAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ofObjectLastReadAt.Caption = "Last Read";
            this.ofObjectLastReadAt.FieldName = "LastReadAt";
            this.ofObjectLastReadAt.Name = "ofObjectLastReadAt";
            this.ofObjectLastReadAt.Visible = true;
            this.ofObjectLastReadAt.VisibleIndex = 14;
            this.ofObjectLastReadAt.Width = 110;
            // 
            // ofObjectLastWriteAt
            // 
            this.ofObjectLastWriteAt.AppearanceCell.Options.UseTextOptions = true;
            this.ofObjectLastWriteAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ofObjectLastWriteAt.Caption = "Last Write";
            this.ofObjectLastWriteAt.FieldName = "LastWriteAt";
            this.ofObjectLastWriteAt.Name = "ofObjectLastWriteAt";
            this.ofObjectLastWriteAt.Visible = true;
            this.ofObjectLastWriteAt.VisibleIndex = 15;
            this.ofObjectLastWriteAt.Width = 110;
            // 
            // ofObjectIsUnused
            // 
            this.ofObjectIsUnused.Caption = "Unused";
            this.ofObjectIsUnused.FieldName = "IsUnused";
            this.ofObjectIsUnused.Name = "ofObjectIsUnused";
            this.ofObjectIsUnused.Visible = true;
            this.ofObjectIsUnused.VisibleIndex = 16;
            this.ofObjectIsUnused.Width = 55;
            // 
            // ofObjectIsPK
            // 
            this.ofObjectIsPK.Caption = "PK";
            this.ofObjectIsPK.FieldName = "IsPK";
            this.ofObjectIsPK.Name = "ofObjectIsPK";
            this.ofObjectIsPK.Visible = true;
            this.ofObjectIsPK.VisibleIndex = 17;
            this.ofObjectIsPK.Width = 40;
            // 
            // ofObjectIsUnique
            // 
            this.ofObjectIsUnique.Caption = "Unique";
            this.ofObjectIsUnique.FieldName = "IsUnique";
            this.ofObjectIsUnique.Name = "ofObjectIsUnique";
            this.ofObjectIsUnique.Visible = true;
            this.ofObjectIsUnique.VisibleIndex = 18;
            this.ofObjectIsUnique.Width = 50;
            // 
            // ofObjectIsDisabled
            // 
            this.ofObjectIsDisabled.Caption = "Disabled";
            this.ofObjectIsDisabled.FieldName = "IsDisabled";
            this.ofObjectIsDisabled.Name = "ofObjectIsDisabled";
            this.ofObjectIsDisabled.Visible = true;
            this.ofObjectIsDisabled.VisibleIndex = 19;
            this.ofObjectIsDisabled.Width = 55;
            // 
            // ofObjectIndexFillFactor
            // 
            this.ofObjectIndexFillFactor.AppearanceCell.Options.UseTextOptions = true;
            this.ofObjectIndexFillFactor.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ofObjectIndexFillFactor.Caption = "Fill Factor";
            this.ofObjectIndexFillFactor.FieldName = "IndexFillFactor";
            this.ofObjectIndexFillFactor.Name = "ofObjectIndexFillFactor";
            this.ofObjectIndexFillFactor.Visible = true;
            this.ofObjectIndexFillFactor.VisibleIndex = 20;
            this.ofObjectIndexFillFactor.Width = 50;
            // 
            // ofObjectIndexFilter
            // 
            this.ofObjectIndexFilter.Caption = "Filter";
            this.ofObjectIndexFilter.FieldName = "IndexFilter";
            this.ofObjectIndexFilter.Name = "ofObjectIndexFilter";
            this.ofObjectIndexFilter.Visible = true;
            this.ofObjectIndexFilter.VisibleIndex = 21;
            this.ofObjectIndexFilter.Width = 80;
            // 
            // ofObjectFileGroupName
            // 
            this.ofObjectFileGroupName.AppearanceCell.Options.UseTextOptions = true;
            this.ofObjectFileGroupName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ofObjectFileGroupName.Caption = "File Group";
            this.ofObjectFileGroupName.FieldName = "FileGroupName";
            this.ofObjectFileGroupName.Name = "ofObjectFileGroupName";
            this.ofObjectFileGroupName.Visible = true;
            this.ofObjectFileGroupName.VisibleIndex = 0;
            this.ofObjectFileGroupName.Width = 75;
            // 
            // ofObjectStatsUpdatedAt
            // 
            this.ofObjectStatsUpdatedAt.AppearanceCell.Options.UseTextOptions = true;
            this.ofObjectStatsUpdatedAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ofObjectStatsUpdatedAt.Caption = "Statistics";
            this.ofObjectStatsUpdatedAt.FieldName = "StatsUpdatedAt";
            this.ofObjectStatsUpdatedAt.Name = "ofObjectStatsUpdatedAt";
            this.ofObjectStatsUpdatedAt.Visible = true;
            this.ofObjectStatsUpdatedAt.VisibleIndex = 22;
            this.ofObjectStatsUpdatedAt.Width = 110;
            // 
            // ofObjectStatsSampled
            // 
            this.ofObjectStatsSampled.AppearanceCell.Options.UseTextOptions = true;
            this.ofObjectStatsSampled.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ofObjectStatsSampled.Caption = "Sampled";
            this.ofObjectStatsSampled.FieldName = "StatsSampled";
            this.ofObjectStatsSampled.Name = "ofObjectStatsSampled";
            this.ofObjectStatsSampled.Visible = true;
            this.ofObjectStatsSampled.VisibleIndex = 23;
            this.ofObjectStatsSampled.Width = 60;
            // 
            // ofObjectRowsSampled
            // 
            this.ofObjectRowsSampled.Caption = "Rows Sampled";
            this.ofObjectRowsSampled.FieldName = "RowsSampled";
            this.ofObjectRowsSampled.Name = "ofObjectRowsSampled";
            this.ofObjectRowsSampled.Visible = true;
            this.ofObjectRowsSampled.VisibleIndex = 24;
            this.ofObjectRowsSampled.Width = 90;
            // 
            // ofObjectSteps
            // 
            this.ofObjectSteps.AppearanceCell.Options.UseTextOptions = true;
            this.ofObjectSteps.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ofObjectSteps.Caption = "Steps";
            this.ofObjectSteps.FieldName = "Steps";
            this.ofObjectSteps.Name = "ofObjectSteps";
            this.ofObjectSteps.Visible = true;
            this.ofObjectSteps.VisibleIndex = 25;
            this.ofObjectSteps.Width = 50;
            // 
            // ofObjectModificationCounter
            // 
            this.ofObjectModificationCounter.Caption = "Modifications";
            this.ofObjectModificationCounter.FieldName = "ModificationCounter";
            this.ofObjectModificationCounter.Name = "ofObjectModificationCounter";
            this.ofObjectModificationCounter.Visible = true;
            this.ofObjectModificationCounter.VisibleIndex = 26;
            this.ofObjectModificationCounter.Width = 85;
            // 
            // partitionIndexName
            // 
            this.partitionIndexName.Caption = "Index";
            this.partitionIndexName.FieldName = "IndexName";
            this.partitionIndexName.Name = "partitionIndexName";
            this.partitionIndexName.Visible = true;
            this.partitionIndexName.VisibleIndex = 1;
            this.partitionIndexName.Width = 220;
            // 
            // partitionIndexType
            // 
            this.partitionIndexType.Caption = "Type";
            this.partitionIndexType.FieldName = "IndexType";
            this.partitionIndexType.Name = "partitionIndexType";
            this.partitionIndexType.Visible = true;
            this.partitionIndexType.VisibleIndex = 2;
            this.partitionIndexType.Width = 110;
            // 
            // partitionPartitionNumber
            // 
            this.partitionPartitionNumber.AppearanceCell.Options.UseTextOptions = true;
            this.partitionPartitionNumber.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.partitionPartitionNumber.Caption = "Partition";
            this.partitionPartitionNumber.FieldName = "PartitionNumber";
            this.partitionPartitionNumber.Name = "partitionPartitionNumber";
            this.partitionPartitionNumber.Visible = true;
            this.partitionPartitionNumber.VisibleIndex = 3;
            this.partitionPartitionNumber.Width = 55;
            // 
            // partitionRange
            // 
            this.partitionRange.Caption = "Range";
            this.partitionRange.FieldName = "Range";
            this.partitionRange.Name = "partitionRange";
            this.partitionRange.Visible = true;
            this.partitionRange.VisibleIndex = 4;
            this.partitionRange.Width = 200;
            // 
            // partitionTotalRows
            // 
            this.partitionTotalRows.Caption = "Rows";
            this.partitionTotalRows.FieldName = "TotalRows";
            this.partitionTotalRows.Name = "partitionTotalRows";
            this.partitionTotalRows.Visible = true;
            this.partitionTotalRows.VisibleIndex = 5;
            this.partitionTotalRows.Width = 100;
            // 
            // partitionSize
            // 
            this.partitionSize.Caption = "Size";
            this.partitionSize.FieldName = "Size";
            this.partitionSize.Name = "partitionSize";
            this.partitionSize.Visible = true;
            this.partitionSize.VisibleIndex = 6;
            this.partitionSize.Width = 95;
            // 
            // partitionUnusedSpace
            // 
            this.partitionUnusedSpace.Caption = "Unused Space";
            this.partitionUnusedSpace.FieldName = "UnusedSpace";
            this.partitionUnusedSpace.Name = "partitionUnusedSpace";
            this.partitionUnusedSpace.Visible = true;
            this.partitionUnusedSpace.VisibleIndex = 7;
            this.partitionUnusedSpace.Width = 90;
            // 
            // partitionDataCompression
            // 
            this.partitionDataCompression.AppearanceCell.Options.UseTextOptions = true;
            this.partitionDataCompression.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.partitionDataCompression.Caption = "Compression";
            this.partitionDataCompression.FieldName = "DataCompression";
            this.partitionDataCompression.Name = "partitionDataCompression";
            this.partitionDataCompression.Visible = true;
            this.partitionDataCompression.VisibleIndex = 8;
            this.partitionDataCompression.Width = 80;
            // 
            // partitionFileGroupName
            // 
            this.partitionFileGroupName.AppearanceCell.Options.UseTextOptions = true;
            this.partitionFileGroupName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.partitionFileGroupName.Caption = "File Group";
            this.partitionFileGroupName.FieldName = "FileGroupName";
            this.partitionFileGroupName.Name = "partitionFileGroupName";
            this.partitionFileGroupName.Visible = true;
            this.partitionFileGroupName.VisibleIndex = 0;
            this.partitionFileGroupName.Width = 75;
            // 
            // partitionColumnName
            // 
            this.partitionColumnName.AppearanceCell.Options.UseTextOptions = true;
            this.partitionColumnName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.partitionColumnName.Caption = "Partition Column";
            this.partitionColumnName.FieldName = "ColumnName";
            this.partitionColumnName.Name = "partitionColumnName";
            this.partitionColumnName.Visible = true;
            this.partitionColumnName.VisibleIndex = 9;
            this.partitionColumnName.Width = 100;
            // 
            // partitionSchemeName
            // 
            this.partitionSchemeName.AppearanceCell.Options.UseTextOptions = true;
            this.partitionSchemeName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.partitionSchemeName.Caption = "Scheme";
            this.partitionSchemeName.FieldName = "SchemeName";
            this.partitionSchemeName.Name = "partitionSchemeName";
            this.partitionSchemeName.Visible = true;
            this.partitionSchemeName.VisibleIndex = 10;
            this.partitionSchemeName.Width = 100;
            // 
            // partitionFunctionName
            // 
            this.partitionFunctionName.AppearanceCell.Options.UseTextOptions = true;
            this.partitionFunctionName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.partitionFunctionName.Caption = "Function";
            this.partitionFunctionName.FieldName = "FunctionName";
            this.partitionFunctionName.Name = "partitionFunctionName";
            this.partitionFunctionName.Visible = true;
            this.partitionFunctionName.VisibleIndex = 11;
            this.partitionFunctionName.Width = 100;
            // 
            // fileFileName
            // 
            this.fileFileName.Caption = "Name";
            this.fileFileName.FieldName = "FileName";
            this.fileFileName.Name = "fileFileName";
            this.fileFileName.Visible = true;
            this.fileFileName.VisibleIndex = 0;
            this.fileFileName.Width = 94;
            // 
            // fileFileType
            // 
            this.fileFileType.AppearanceCell.Options.UseTextOptions = true;
            this.fileFileType.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.fileFileType.Caption = "Type";
            this.fileFileType.FieldName = "FileType";
            this.fileFileType.Name = "fileFileType";
            this.fileFileType.Visible = true;
            this.fileFileType.VisibleIndex = 1;
            this.fileFileType.Width = 50;
            // 
            // fileFileGroupName
            // 
            this.fileFileGroupName.AppearanceCell.Options.UseTextOptions = true;
            this.fileFileGroupName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.fileFileGroupName.Caption = "File Group";
            this.fileFileGroupName.FieldName = "FileGroupName";
            this.fileFileGroupName.Name = "fileFileGroupName";
            this.fileFileGroupName.Visible = true;
            this.fileFileGroupName.VisibleIndex = 2;
            this.fileFileGroupName.Width = 75;
            // 
            // fileFileState
            // 
            this.fileFileState.AppearanceCell.Options.UseTextOptions = true;
            this.fileFileState.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.fileFileState.Caption = "State";
            this.fileFileState.FieldName = "FileState";
            this.fileFileState.Name = "fileFileState";
            this.fileFileState.Visible = true;
            this.fileFileState.VisibleIndex = 7;
            this.fileFileState.Width = 69;
            // 
            // fileFileSize
            // 
            this.fileFileSize.Caption = "Size";
            this.fileFileSize.FieldName = "FileSize";
            this.fileFileSize.Name = "fileFileSize";
            this.fileFileSize.Visible = true;
            this.fileFileSize.VisibleIndex = 4;
            this.fileFileSize.Width = 95;
            // 
            // fileUsedSize
            // 
            this.fileUsedSize.Caption = "Used";
            this.fileUsedSize.FieldName = "UsedSize";
            this.fileUsedSize.Name = "fileUsedSize";
            this.fileUsedSize.Visible = true;
            this.fileUsedSize.VisibleIndex = 5;
            this.fileUsedSize.Width = 95;
            // 
            // fileFreeSize
            // 
            this.fileFreeSize.Caption = "Free";
            this.fileFreeSize.FieldName = "FreeSize";
            this.fileFreeSize.Name = "fileFreeSize";
            this.fileFreeSize.Visible = true;
            this.fileFreeSize.VisibleIndex = 6;
            this.fileFreeSize.Width = 95;
            // 
            // fileReadSize
            // 
            this.fileReadSize.Caption = "Read";
            this.fileReadSize.FieldName = "ReadSize";
            this.fileReadSize.Name = "fileReadSize";
            this.fileReadSize.Visible = true;
            this.fileReadSize.VisibleIndex = 8;
            this.fileReadSize.Width = 90;
            // 
            // fileWrittenSize
            // 
            this.fileWrittenSize.Caption = "Written";
            this.fileWrittenSize.FieldName = "WrittenSize";
            this.fileWrittenSize.Name = "fileWrittenSize";
            this.fileWrittenSize.Visible = true;
            this.fileWrittenSize.VisibleIndex = 10;
            this.fileWrittenSize.Width = 90;
            // 
            // fileReadRate
            // 
            this.fileReadRate.Caption = "Read/s";
            this.fileReadRate.FieldName = "ReadRate";
            this.fileReadRate.Name = "fileReadRate";
            this.fileReadRate.Visible = true;
            this.fileReadRate.VisibleIndex = 9;
            this.fileReadRate.Width = 85;
            // 
            // fileWriteRate
            // 
            this.fileWriteRate.Caption = "Write/s";
            this.fileWriteRate.FieldName = "WriteRate";
            this.fileWriteRate.Name = "fileWriteRate";
            this.fileWriteRate.Visible = true;
            this.fileWriteRate.VisibleIndex = 11;
            this.fileWriteRate.Width = 85;
            // 
            // fileReadLatency
            // 
            this.fileReadLatency.Caption = "Read Latency";
            this.fileReadLatency.FieldName = "ReadLatency";
            this.fileReadLatency.Name = "fileReadLatency";
            this.fileReadLatency.Visible = true;
            this.fileReadLatency.VisibleIndex = 12;
            this.fileReadLatency.Width = 85;
            // 
            // fileWriteLatency
            // 
            this.fileWriteLatency.Caption = "Write Latency";
            this.fileWriteLatency.FieldName = "WriteLatency";
            this.fileWriteLatency.Name = "fileWriteLatency";
            this.fileWriteLatency.Visible = true;
            this.fileWriteLatency.VisibleIndex = 13;
            this.fileWriteLatency.Width = 85;
            // 
            // fileGrowth
            // 
            this.fileGrowth.AppearanceCell.Options.UseTextOptions = true;
            this.fileGrowth.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.fileGrowth.Caption = "Growth";
            this.fileGrowth.FieldName = "Growth";
            this.fileGrowth.Name = "fileGrowth";
            this.fileGrowth.Visible = true;
            this.fileGrowth.VisibleIndex = 14;
            this.fileGrowth.Width = 80;
            // 
            // fileMaxSize
            // 
            this.fileMaxSize.AppearanceCell.Options.UseTextOptions = true;
            this.fileMaxSize.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.fileMaxSize.Caption = "Max Size";
            this.fileMaxSize.FieldName = "MaxSize";
            this.fileMaxSize.Name = "fileMaxSize";
            this.fileMaxSize.Visible = true;
            this.fileMaxSize.VisibleIndex = 15;
            this.fileMaxSize.Width = 90;
            // 
            // fileIsReadOnly
            // 
            this.fileIsReadOnly.Caption = "Read Only";
            this.fileIsReadOnly.FieldName = "IsReadOnly";
            this.fileIsReadOnly.Name = "fileIsReadOnly";
            this.fileIsReadOnly.Visible = true;
            this.fileIsReadOnly.VisibleIndex = 16;
            this.fileIsReadOnly.Width = 65;
            // 
            // fileFilePath
            // 
            this.fileFilePath.Caption = "Path";
            this.fileFilePath.FieldName = "FilePath";
            this.fileFilePath.Name = "fileFilePath";
            this.fileFilePath.Visible = true;
            this.fileFilePath.VisibleIndex = 3;
            this.fileFilePath.Width = 230;
            // 
            // tips
            // 
            this.tips.GetActiveObjectInfo += new DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventHandler(this.OnGetTip);
            // 
            // DatabasesView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grid);
            this.Name = "DatabasesView";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Size = new System.Drawing.Size(1190, 745);
            ((System.ComponentModel.ISupportInitialize)(this.viewObjects)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewIndexes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewFiles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewBiggest)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewColumns)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewObjectIndexes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewPartitions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view)).EndInit();
            this.ResumeLayout(false);

    }

    #endregion

    private DetailGrid grid;
    private DevExpress.Utils.ToolTipController tips;
    private DetailGridView view;
    private DetailGridView viewObjects;
    private DetailGridView viewIndexes;
    private DetailGridView viewFiles;
    private DetailGridView viewBiggest;
    private DetailGridView viewPartitions;
    private DetailGridView viewObjectIndexes;
    private DetailGridView viewColumns;
    private DevExpress.XtraGrid.Columns.GridColumn DatabaseId;
    private DevExpress.XtraGrid.Columns.GridColumn DatabaseName;
    private DevExpress.XtraGrid.Columns.GridColumn State;
    private DevExpress.XtraGrid.Columns.GridColumn RecoveryModel;
    private DevExpress.XtraGrid.Columns.GridColumn LogReuseWait;
    private DevExpress.XtraGrid.Columns.GridColumn TotalSize;
    private DevExpress.XtraGrid.Columns.GridColumn DataSize;
    private DevExpress.XtraGrid.Columns.GridColumn DataUsedSize;
    private DevExpress.XtraGrid.Columns.GridColumn LogSize;
    private DevExpress.XtraGrid.Columns.GridColumn LogUsedSize;
    private DevExpress.XtraGrid.Columns.GridColumn ReadSize;
    private DevExpress.XtraGrid.Columns.GridColumn WrittenSize;
    private DevExpress.XtraGrid.Columns.GridColumn ReadRate;
    private DevExpress.XtraGrid.Columns.GridColumn WriteRate;
    private DevExpress.XtraGrid.Columns.GridColumn ReadLatency;
    private DevExpress.XtraGrid.Columns.GridColumn WriteLatency;
    private DevExpress.XtraGrid.Columns.GridColumn FullBackupDate;
    private DevExpress.XtraGrid.Columns.GridColumn FullBackupSize;
    private DevExpress.XtraGrid.Columns.GridColumn DiffBackupDate;
    private DevExpress.XtraGrid.Columns.GridColumn DiffBackupSize;
    private DevExpress.XtraGrid.Columns.GridColumn LogBackupDate;
    private DevExpress.XtraGrid.Columns.GridColumn LogBackupSize;
    private DevExpress.XtraGrid.Columns.GridColumn IsReadOnly;
    private DevExpress.XtraGrid.Columns.GridColumn IsAutoClose;
    private DevExpress.XtraGrid.Columns.GridColumn Durability;
    private DevExpress.XtraGrid.Columns.GridColumn UserAccess;
    private DevExpress.XtraGrid.Columns.GridColumn CreatedAt;
    private DevExpress.XtraGrid.Columns.GridColumn objectObjectId;
    private DevExpress.XtraGrid.Columns.GridColumn objectSchemaName;
    private DevExpress.XtraGrid.Columns.GridColumn objectObjectName;
    private DevExpress.XtraGrid.Columns.GridColumn objectObjectType;
    private DevExpress.XtraGrid.Columns.GridColumn objectIsSystem;
    private DevExpress.XtraGrid.Columns.GridColumn objectIsPartitioned;
    private DevExpress.XtraGrid.Columns.GridColumn objectStorageType;
    private DevExpress.XtraGrid.Columns.GridColumn objectIndexCount;
    private DevExpress.XtraGrid.Columns.GridColumn objectSize;
    private DevExpress.XtraGrid.Columns.GridColumn objectDataSize;
    private DevExpress.XtraGrid.Columns.GridColumn objectIndexSize;
    private DevExpress.XtraGrid.Columns.GridColumn objectUncompressedSize;
    private DevExpress.XtraGrid.Columns.GridColumn objectUnusedSpace;
    private DevExpress.XtraGrid.Columns.GridColumn objectTotalRows;
    private DevExpress.XtraGrid.Columns.GridColumn objectTotalSeeks;
    private DevExpress.XtraGrid.Columns.GridColumn objectTotalScans;
    private DevExpress.XtraGrid.Columns.GridColumn objectTotalLookups;
    private DevExpress.XtraGrid.Columns.GridColumn objectTotalUpdates;
    private DevExpress.XtraGrid.Columns.GridColumn objectLastReadAt;
    private DevExpress.XtraGrid.Columns.GridColumn objectLastWriteAt;
    private DevExpress.XtraGrid.Columns.GridColumn objectCreatedAt;
    private DevExpress.XtraGrid.Columns.GridColumn objectModifiedAt;
    private DevExpress.XtraGrid.Columns.GridColumn objectIsUnused;
    private DevExpress.XtraGrid.Columns.GridColumn indexTotalSize;
    private DevExpress.XtraGrid.Columns.GridColumn indexSchemaName;
    private DevExpress.XtraGrid.Columns.GridColumn indexObjectName;
    private DevExpress.XtraGrid.Columns.GridColumn indexIndexName;
    private DevExpress.XtraGrid.Columns.GridColumn indexIndexType;
    private DevExpress.XtraGrid.Columns.GridColumn indexIndexColumns;
    private DevExpress.XtraGrid.Columns.GridColumn indexIncludedColumns;
    private DevExpress.XtraGrid.Columns.GridColumn indexSize;
    private DevExpress.XtraGrid.Columns.GridColumn indexUncompressedSize;
    private DevExpress.XtraGrid.Columns.GridColumn indexUnusedSpace;
    private DevExpress.XtraGrid.Columns.GridColumn indexTotalRows;
    private DevExpress.XtraGrid.Columns.GridColumn indexPartitionCount;
    private DevExpress.XtraGrid.Columns.GridColumn indexTotalSeeks;
    private DevExpress.XtraGrid.Columns.GridColumn indexTotalScans;
    private DevExpress.XtraGrid.Columns.GridColumn indexTotalLookups;
    private DevExpress.XtraGrid.Columns.GridColumn indexTotalUpdates;
    private DevExpress.XtraGrid.Columns.GridColumn indexLastReadAt;
    private DevExpress.XtraGrid.Columns.GridColumn indexLastWriteAt;
    private DevExpress.XtraGrid.Columns.GridColumn indexIsUnused;
    private DevExpress.XtraGrid.Columns.GridColumn indexIsPK;
    private DevExpress.XtraGrid.Columns.GridColumn indexIsUnique;
    private DevExpress.XtraGrid.Columns.GridColumn indexIsDisabled;
    private DevExpress.XtraGrid.Columns.GridColumn indexIndexFillFactor;
    private DevExpress.XtraGrid.Columns.GridColumn indexIndexFilter;
    private DevExpress.XtraGrid.Columns.GridColumn indexFileGroupName;
    private DevExpress.XtraGrid.Columns.GridColumn indexStatsUpdatedAt;
    private DevExpress.XtraGrid.Columns.GridColumn indexStatsSampled;
    private DevExpress.XtraGrid.Columns.GridColumn indexRowsSampled;
    private DevExpress.XtraGrid.Columns.GridColumn indexSteps;
    private DevExpress.XtraGrid.Columns.GridColumn indexModificationCounter;
    private DevExpress.XtraGrid.Columns.GridColumn columnColumnId;
    private DevExpress.XtraGrid.Columns.GridColumn columnColumnName;
    private DevExpress.XtraGrid.Columns.GridColumn columnDataType;
    private DevExpress.XtraGrid.Columns.GridColumn columnIsNullable;
    private DevExpress.XtraGrid.Columns.GridColumn columnIsIdentity;
    private DevExpress.XtraGrid.Columns.GridColumn columnIsComputed;
    private DevExpress.XtraGrid.Columns.GridColumn columnDefinition;
    private DevExpress.XtraGrid.Columns.GridColumn columnCollation;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIndexName;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIndexType;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIndexColumns;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIncludedColumns;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectSize;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectUncompressedSize;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectUnusedSpace;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectTotalRows;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectPartitionCount;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectTotalSeeks;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectTotalScans;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectTotalLookups;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectTotalUpdates;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectLastReadAt;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectLastWriteAt;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIsUnused;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIsPK;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIsUnique;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIsDisabled;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIndexFillFactor;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectIndexFilter;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectFileGroupName;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectStatsUpdatedAt;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectStatsSampled;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectRowsSampled;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectSteps;
    private DevExpress.XtraGrid.Columns.GridColumn ofObjectModificationCounter;
    private DevExpress.XtraGrid.Columns.GridColumn partitionIndexName;
    private DevExpress.XtraGrid.Columns.GridColumn partitionIndexType;
    private DevExpress.XtraGrid.Columns.GridColumn partitionPartitionNumber;
    private DevExpress.XtraGrid.Columns.GridColumn partitionRange;
    private DevExpress.XtraGrid.Columns.GridColumn partitionTotalRows;
    private DevExpress.XtraGrid.Columns.GridColumn partitionSize;
    private DevExpress.XtraGrid.Columns.GridColumn partitionUnusedSpace;
    private DevExpress.XtraGrid.Columns.GridColumn partitionDataCompression;
    private DevExpress.XtraGrid.Columns.GridColumn partitionFileGroupName;
    private DevExpress.XtraGrid.Columns.GridColumn partitionColumnName;
    private DevExpress.XtraGrid.Columns.GridColumn partitionSchemeName;
    private DevExpress.XtraGrid.Columns.GridColumn partitionFunctionName;
    private DevExpress.XtraGrid.Columns.GridColumn fileFileName;
    private DevExpress.XtraGrid.Columns.GridColumn fileFileType;
    private DevExpress.XtraGrid.Columns.GridColumn fileFileGroupName;
    private DevExpress.XtraGrid.Columns.GridColumn fileFileState;
    private DevExpress.XtraGrid.Columns.GridColumn fileFileSize;
    private DevExpress.XtraGrid.Columns.GridColumn fileUsedSize;
    private DevExpress.XtraGrid.Columns.GridColumn fileFreeSize;
    private DevExpress.XtraGrid.Columns.GridColumn fileReadSize;
    private DevExpress.XtraGrid.Columns.GridColumn fileWrittenSize;
    private DevExpress.XtraGrid.Columns.GridColumn fileReadRate;
    private DevExpress.XtraGrid.Columns.GridColumn fileWriteRate;
    private DevExpress.XtraGrid.Columns.GridColumn fileReadLatency;
    private DevExpress.XtraGrid.Columns.GridColumn fileWriteLatency;
    private DevExpress.XtraGrid.Columns.GridColumn fileGrowth;
    private DevExpress.XtraGrid.Columns.GridColumn fileMaxSize;
    private DevExpress.XtraGrid.Columns.GridColumn fileIsReadOnly;
    private DevExpress.XtraGrid.Columns.GridColumn fileFilePath;
  }
}
