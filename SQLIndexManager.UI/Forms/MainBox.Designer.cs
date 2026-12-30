using DevExpress.XtraBars;

namespace SQLIndexManager {
  partial class MainBox {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.barManager = new DevExpress.XtraBars.BarManager(this.components);
            this.statusBar = new DevExpress.XtraBars.Bar();
            this.barDockTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockRight = new DevExpress.XtraBars.BarDockControl();
            this.buttonNewConnection = new DevExpress.XtraBars.BarButtonItem();
            this.buttonOptions = new DevExpress.XtraBars.BarButtonItem();
            this.buttonLog = new DevExpress.XtraBars.BarButtonItem();
            this.buttonUpdate = new DevExpress.XtraBars.BarButtonItem();
            this.buttonDatabases = new DevExpress.XtraBars.BarButtonItem();
            this.buttonRefreshIndex = new DevExpress.XtraBars.BarButtonItem();
            this.buttonFix = new DevExpress.XtraBars.BarButtonItem();
            this.buttonRun = new DevExpress.XtraBars.BarButtonItem();
            this.buttonCopyFix = new DevExpress.XtraBars.BarButtonItem();
            this.buttonSaveFix = new DevExpress.XtraBars.BarButtonItem();
            this.buttonAutoScroll = new DevExpress.XtraBars.BarButtonItem();
            this.popupFix = new DevExpress.XtraBars.PopupMenu(this.components);
            this.boxSearch = new DevExpress.XtraBars.BarEditItem();
            this.boxSearchControl = new DevExpress.XtraEditors.Repository.RepositoryItemSearchControl();
            this.labelInfo = new DevExpress.XtraBars.BarStaticItem();
            this.labelServerInfo = new DevExpress.XtraBars.BarStaticItem();
            this.labelElapsedTime = new DevExpress.XtraBars.BarStaticItem();
            this.labelSavedSpace = new DevExpress.XtraBars.BarStaticItem();
            this.labelIndexesSize = new DevExpress.XtraBars.BarStaticItem();
            this.labelIndexes = new DevExpress.XtraBars.BarStaticItem();
            this.labelErrors = new DevExpress.XtraBars.BarStaticItem();
            this.labelDatabases = new DevExpress.XtraBars.BarStaticItem();
            this.tabs = new DevExpress.XtraBars.TabFormControl();
            this.pageOverview = new DevExpress.XtraBars.TabFormPage();
            this.containerOverview = new DevExpress.XtraBars.TabFormContentContainer();
            this.overview = new SQLIndexManager.OverviewPage();
            this.timer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.popupFix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.boxSearchControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabs)).BeginInit();
            this.containerOverview.SuspendLayout();
            this.SuspendLayout();
            // 
            // barManager
            // 
            this.barManager.AllowCustomization = false;
            this.barManager.AllowQuickCustomization = false;
            this.barManager.AllowShowToolbarsPopup = false;
            this.barManager.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.statusBar});
            this.barManager.DockControls.Add(this.barDockTop);
            this.barManager.DockControls.Add(this.barDockBottom);
            this.barManager.DockControls.Add(this.barDockLeft);
            this.barManager.DockControls.Add(this.barDockRight);
            this.barManager.Form = this;
            this.barManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.buttonNewConnection,
            this.buttonOptions,
            this.buttonLog,
            this.buttonUpdate,
            this.buttonDatabases,
            this.buttonRefreshIndex,
            this.buttonFix,
            this.buttonRun,
            this.buttonCopyFix,
            this.buttonSaveFix,
            this.buttonAutoScroll,
            this.boxSearch,
            this.labelInfo,
            this.labelServerInfo,
            this.labelElapsedTime,
            this.labelSavedSpace,
            this.labelIndexesSize,
            this.labelIndexes,
            this.labelErrors,
            this.labelDatabases});
            this.barManager.MaxItemId = 41;
            this.barManager.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.boxSearchControl});
            this.barManager.StatusBar = this.statusBar;
            // 
            // statusBar
            // 
            this.statusBar.BarName = "Status bar";
            this.statusBar.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            this.statusBar.DockCol = 0;
            this.statusBar.DockRow = 0;
            this.statusBar.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            this.statusBar.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.buttonAutoScroll),
            new DevExpress.XtraBars.LinkPersistInfo(this.buttonLog),
            new DevExpress.XtraBars.LinkPersistInfo(this.labelInfo),
            new DevExpress.XtraBars.LinkPersistInfo(this.buttonUpdate),
            new DevExpress.XtraBars.LinkPersistInfo(this.labelDatabases, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.labelErrors, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.labelIndexes, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.labelIndexesSize, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.labelSavedSpace, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.labelElapsedTime, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.labelServerInfo, true)});
            this.statusBar.OptionsBar.AllowQuickCustomization = false;
            this.statusBar.OptionsBar.DrawDragBorder = false;
            this.statusBar.OptionsBar.UseWholeRow = true;
            this.statusBar.Text = "Status bar";
            // 
            // barDockTop
            // 
            this.barDockTop.CausesValidation = false;
            this.barDockTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockTop.Manager = this.barManager;
            this.barDockTop.Name = "barDockTop";
            // 
            // barDockBottom
            // 
            this.barDockBottom.CausesValidation = false;
            this.barDockBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockBottom.Manager = this.barManager;
            this.barDockBottom.Name = "barDockBottom";
            // 
            // barDockLeft
            // 
            this.barDockLeft.CausesValidation = false;
            this.barDockLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockLeft.Manager = this.barManager;
            this.barDockLeft.Name = "barDockLeft";
            // 
            // barDockRight
            // 
            this.barDockRight.CausesValidation = false;
            this.barDockRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockRight.Manager = this.barManager;
            this.barDockRight.Name = "barDockRight";
            // 
            // buttonNewConnection
            // 
            this.buttonNewConnection.Caption = "New Connection";
            this.buttonNewConnection.Hint = "New connection (F2)";
            this.buttonNewConnection.Id = 1;
            this.buttonNewConnection.Name = "buttonNewConnection";
            this.buttonNewConnection.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonNewConnectionClick);
            // 
            // buttonOptions
            // 
            this.buttonOptions.Caption = "Settings";
            this.buttonOptions.Id = 3;
            this.buttonOptions.Hint = "Settings (F12)";
            this.buttonOptions.Name = "buttonOptions";
            this.buttonOptions.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonOptionsClick);
            // 
            // buttonLog
            // 
            this.buttonLog.Caption = "Show Log File";
            this.buttonLog.Hint = "Open log file";
            this.buttonLog.Id = 4;
            this.buttonLog.Name = "buttonLog";
            this.buttonLog.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonLogClick);
            // 
            // buttonUpdate
            // 
            this.buttonUpdate.Caption = "Version is available";
            this.buttonUpdate.Id = 7;
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.buttonUpdate.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.buttonUpdate.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonUpdateClick);
            // 
            // buttonDatabases
            // 
            this.buttonDatabases.Caption = "Select Databases";
            this.buttonDatabases.Hint = "Select databases (F4)";
            this.buttonDatabases.Id = 20;
            this.buttonDatabases.Name = "buttonDatabases";
            this.buttonDatabases.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonDatabasesClick);
            // 
            // buttonRefreshIndex
            // 
            this.buttonRefreshIndex.Caption = "Refresh";
            this.buttonRefreshIndex.Hint = "Refresh (F5)";
            this.buttonRefreshIndex.Id = 21;
            this.buttonRefreshIndex.Name = "buttonRefreshIndex";
            this.buttonRefreshIndex.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonRefreshIndexClick);
            // 
            // buttonFix
            // 
            this.buttonFix.ActAsDropDown = true;
            this.buttonFix.Caption = "Maintenance";
            this.buttonFix.Hint = "Maintenance";
            this.buttonFix.Id = 22;
            this.buttonFix.Name = "buttonFix";
            this.buttonFix.ButtonStyle = DevExpress.XtraBars.BarButtonStyle.DropDown;
            this.buttonFix.DropDownControl = this.popupFix;
            // 
            // popupFix
            // 
            this.popupFix.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.buttonRun),
            new DevExpress.XtraBars.LinkPersistInfo(this.buttonCopyFix, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.buttonSaveFix)});
            this.popupFix.Manager = this.barManager;
            this.popupFix.Name = "popupFix";
            this.popupFix.BeforePopup += new System.ComponentModel.CancelEventHandler(this.OnPopupFixOpening);
            // 
            // buttonRun
            // 
            this.buttonRun.Caption = "Run maintenance";
            this.buttonRun.Id = 40;
            this.buttonRun.Name = "buttonRun";
            this.buttonRun.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonRunClick);
            // 
            // buttonCopyFix
            // 
            this.buttonCopyFix.Caption = "Copy Fix Script";
            this.buttonCopyFix.Id = 23;
            this.buttonCopyFix.Name = "buttonCopyFix";
            this.buttonCopyFix.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonCopyFixClick);
            // 
            // buttonSaveFix
            // 
            this.buttonSaveFix.Caption = "Save Fix Script";
            this.buttonSaveFix.Id = 24;
            this.buttonSaveFix.Name = "buttonSaveFix";
            this.buttonSaveFix.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonSaveFixClick);
            // 
            // buttonAutoScroll
            // 
            this.buttonAutoScroll.Caption = "Auto Scroll";
            this.buttonAutoScroll.Hint = "Follow the current index";
            this.buttonAutoScroll.Id = 26;
            this.buttonAutoScroll.Name = "buttonAutoScroll";
            this.buttonAutoScroll.ButtonStyle = DevExpress.XtraBars.BarButtonStyle.Check;
            this.buttonAutoScroll.Down = true;
            this.buttonAutoScroll.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.buttonAutoScroll.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.ButtonAutoScrollClick);
            // 
            // boxSearch
            // 
            this.boxSearch.Edit = this.boxSearchControl;
            this.boxSearch.EditWidth = 220;
            this.boxSearch.Hint = "Search in this tab (Ctrl+F)";
            this.boxSearch.Id = 27;
            this.boxSearch.Name = "boxSearch";
            // 
            // boxSearchControl
            // 
            this.boxSearchControl.AutoHeight = false;
            this.boxSearchControl.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Repository.ClearButton(),
            new DevExpress.XtraEditors.Repository.SearchButton()});
            this.boxSearchControl.Name = "boxSearchControl";
            this.boxSearchControl.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            // 
            // labelInfo
            // 
            this.labelInfo.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.labelInfo.Hint = "Status";
            this.labelInfo.Id = 10;
            this.labelInfo.Name = "labelInfo";
            // 
            // labelServerInfo
            // 
            this.labelServerInfo.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.labelServerInfo.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.labelServerInfo.Hint = "Version";
            this.labelServerInfo.Id = 11;
            this.labelServerInfo.Name = "labelServerInfo";
            this.labelServerInfo.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.labelServerInfo.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // labelElapsedTime
            // 
            this.labelElapsedTime.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.labelElapsedTime.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.labelElapsedTime.Hint = "Elapsed Time";
            this.labelElapsedTime.Id = 12;
            this.labelElapsedTime.Name = "labelElapsedTime";
            this.labelElapsedTime.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.labelElapsedTime.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // labelSavedSpace
            // 
            this.labelSavedSpace.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.labelSavedSpace.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.labelSavedSpace.Hint = "Saved Space";
            this.labelSavedSpace.Id = 13;
            this.labelSavedSpace.Name = "labelSavedSpace";
            this.labelSavedSpace.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.labelSavedSpace.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // labelIndexesSize
            // 
            this.labelIndexesSize.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.labelIndexesSize.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.labelIndexesSize.Hint = "Index Size";
            this.labelIndexesSize.Id = 14;
            this.labelIndexesSize.Name = "labelIndexesSize";
            this.labelIndexesSize.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.labelIndexesSize.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // labelIndexes
            // 
            this.labelIndexes.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.labelIndexes.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.labelIndexes.Hint = "Indexes";
            this.labelIndexes.Id = 15;
            this.labelIndexes.Name = "labelIndexes";
            this.labelIndexes.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.labelIndexes.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // labelErrors
            // 
            this.labelErrors.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.labelErrors.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.labelErrors.Hint = "Errors";
            this.labelErrors.Id = 16;
            this.labelErrors.Name = "labelErrors";
            this.labelErrors.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.labelErrors.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // labelDatabases
            // 
            this.labelDatabases.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.labelDatabases.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.labelDatabases.Hint = "Selected databases";
            this.labelDatabases.Id = 17;
            this.labelDatabases.Name = "labelDatabases";
            this.labelDatabases.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.labelDatabases.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // tabs
            // 
            this.tabs.AllowMoveTabsToOuterForm = false;
            this.tabs.AllowTabAnimation = false;
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Manager = this.barManager;
            this.tabs.MaxTabWidth = 240;
            this.tabs.Name = "tabs";
            this.tabs.Pages.Add(this.pageOverview);
            this.tabs.SelectedPage = this.pageOverview;
            this.tabs.ShowAddPageButton = false;
            this.tabs.ShowTabsInTitleBar = DevExpress.XtraBars.ShowTabsInTitleBar.True;
            this.tabs.ShowToolTips = DevExpress.Utils.DefaultBoolean.True;
            this.tabs.Size = new System.Drawing.Size(1190, 31);
            this.tabs.TabForm = this;
            this.tabs.TabIndex = 0;
            this.tabs.TabLeftItemLinks.Add(this.buttonNewConnection);
            this.tabs.TabLeftItemLinks.Add(this.buttonDatabases);
            this.tabs.TabLeftItemLinks.Add(this.buttonRefreshIndex);
            this.tabs.TabLeftItemLinks.Add(this.buttonFix);
            this.tabs.TabLeftItemLinks.Add(this.buttonOptions);
            this.tabs.TabRightItemLinks.Add(this.boxSearch);
            this.tabs.TabStop = false;
            this.tabs.PageClosing += new DevExpress.XtraBars.PageClosingEventHandler(this.OnTabClosing);
            this.tabs.PageClosed += new DevExpress.XtraBars.PageClosedEventHandler(this.OnTabClosed);
            this.tabs.SelectedPageChanged += new DevExpress.XtraBars.TabFormSelectedPageChangedEventHandler(this.OnTabChanged);
            this.tabs.PageCollectionChanged += new System.EventHandler(this.OnTabCollectionChanged);
            this.tabs.MouseMove += new System.Windows.Forms.MouseEventHandler(this.OnTabsMouseMove);
            this.tabs.MouseUp += new System.Windows.Forms.MouseEventHandler(this.OnTabsMouseUp);
            // 
            // pageOverview
            // 
            this.pageOverview.ContentContainer = this.containerOverview;
            this.pageOverview.Name = "pageOverview";
            this.pageOverview.ShowCloseButton = DevExpress.Utils.DefaultBoolean.False;
            this.pageOverview.Text = "Overview";
            // 
            // containerOverview
            // 
            this.containerOverview.Controls.Add(this.overview);
            this.containerOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.containerOverview.Location = new System.Drawing.Point(0, 31);
            this.containerOverview.Name = "containerOverview";
            this.containerOverview.Size = new System.Drawing.Size(1190, 744);
            this.containerOverview.TabIndex = 1;
            // 
            // overview
            // 
            this.overview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.overview.Location = new System.Drawing.Point(0, 0);
            this.overview.Name = "overview";
            this.overview.Size = new System.Drawing.Size(1190, 744);
            this.overview.TabIndex = 0;
            // 
            // timer
            // 
            this.timer.Enabled = true;
            this.timer.Interval = 250;
            this.timer.Tick += new System.EventHandler(this.OnTimerTick);
            // 
            // MainBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1190, 799);
            this.Controls.Add(this.containerOverview);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.barDockLeft);
            this.Controls.Add(this.barDockRight);
            this.Controls.Add(this.barDockBottom);
            this.Controls.Add(this.barDockTop);
            this.IconOptions.Icon = global::SQLIndexManager.Properties.Resources.AppIcon;
            this.MinimumSize = new System.Drawing.Size(950, 599);
            this.Name = "MainBox";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TabFormControl = this.tabs;
            this.Text = "SQL Index Manager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainBox_FormClosing);
            this.Shown += new System.EventHandler(this.MainBox_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.popupFix)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.boxSearchControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabs)).EndInit();
            this.containerOverview.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    #endregion

    private BarManager barManager;
    private Bar statusBar;
    private BarDockControl barDockTop;
    private BarDockControl barDockBottom;
    private BarDockControl barDockLeft;
    private BarDockControl barDockRight;
    private BarButtonItem buttonNewConnection;
    private BarButtonItem buttonOptions;
    private BarButtonItem buttonLog;
    private BarButtonItem buttonUpdate;
    private BarButtonItem buttonDatabases;
    private BarButtonItem buttonRefreshIndex;
    private BarButtonItem buttonFix;
    private BarButtonItem buttonRun;
    private BarButtonItem buttonCopyFix;
    private BarButtonItem buttonSaveFix;
    private BarButtonItem buttonAutoScroll;
    private PopupMenu popupFix;
    private BarEditItem boxSearch;
    private DevExpress.XtraEditors.Repository.RepositoryItemSearchControl boxSearchControl;
    private BarStaticItem labelInfo;
    private BarStaticItem labelServerInfo;
    private BarStaticItem labelElapsedTime;
    private BarStaticItem labelSavedSpace;
    private BarStaticItem labelIndexesSize;
    private BarStaticItem labelIndexes;
    private BarStaticItem labelErrors;
    private BarStaticItem labelDatabases;
    private TabFormControl tabs;
    private TabFormPage pageOverview;
    private TabFormContentContainer containerOverview;
    private OverviewPage overview;
    private System.Windows.Forms.Timer timer;
  }
}
