using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;

namespace SQLIndexManager {

  public partial class SettingsBox : XtraForm {

    public SettingsBox(Options options) {
      InitializeComponent();

      // Not in the designer: it would write copies of the files into the resx of the form
      IconOptions.SvgImage = Icons.Settings;
      iconSchemaInclude.ImageOptions.SvgImage = iconObjectInclude.ImageOptions.SvgImage = Icons.Checkmark;
      iconSchemaExclude.ImageOptions.SvgImage = iconObjectExclude.ImageOptions.SvgImage = Icons.Close;

      object[] indexOps = {
                        IndexOp.REBUILD.Description(),
                        IndexOp.REORGANIZE.Description(),
                        IndexOp.UPDATE_STATISTICS_FULL.Description(),
                        IndexOp.UPDATE_STATISTICS_RESAMPLE.Description(),
                        IndexOp.UPDATE_STATISTICS_SAMPLE.Description(),
                      };

      boxSkipThreshold.Properties.Items.AddRange(new object[] { IndexOp.IGNORE.Description(), IndexOp.NO_ACTION.Description() });
      boxSkipThreshold.Properties.Items.AddRange(indexOps);

      boxFirstThreshold.Properties.Items.AddRange(indexOps);
      boxSecondThreshold.Properties.Items.AddRange(indexOps);
      boxDataCompression.Properties.Items.AddRange(new object[] { DataCompression.DEFAULT, DataCompression.NONE, DataCompression.ROW, DataCompression.PAGE });
      boxAbortAfterWait.Properties.Items.AddRange(Enum.GetNames(typeof(AbortAfterWait)));
      boxNoRecompute.Properties.Items.AddRange(Enum.GetNames(typeof(NoRecompute)));
      boxScanMode.Properties.Items.AddRange(Enum.GetNames(typeof(ScanMode)));

      UpdateControls(options);
    }

    // Edits the options and keeps the new ones as the last chosen, which a new tab starts with; null: cancelled
    public static Options Edit(IWin32Window owner, Options options) {
      using (SettingsBox form = new SettingsBox(options)) {
        if (form.ShowDialog(owner) != DialogResult.OK) return null;

        options = form.GetSettings();
        Settings.Options = options.Clone();
        Settings.Save();
        return options;
      }
    }

    private void UpdateControls(Options o) {
      boxSkipThreshold.EditValue = o.SkipOperation.Description();
      boxFirstThreshold.EditValue = o.FirstOperation.Description();
      boxSecondThreshold.EditValue = o.SecondOperation.Description();
      boxThreshold.Value = new TrackBarRange(o.FirstThreshold, o.SecondThreshold);
      boxMinIndexSize.Value = new TrackBarRange(o.MinIndexSize, o.PreDescribeSize);
      boxMaxIndexSize.Value = o.MaxIndexSize;
      boxOnline.Checked = o.Online;
      boxPadIndex.Checked = o.PadIndex;
      boxSortInTempDb.Checked = o.SortInTempDb;
      boxLobCompaction.Checked = o.LobCompaction;
      boxMaxDod.Value = o.MaxDop;
      boxStatsSamplePercent.Value = o.SampleStatsPercent;
      boxConnectionTimeout.Value = o.ConnectionTimeout;
      boxCommandTimeout.Value = o.CommandTimeout;
      boxWaitAtLowPriority.Checked = o.WaitAtLowPriority;
      boxMaxDuration.Value = o.MaxDuration;
      boxAbortAfterWait.EditValue = o.AbortAfterWait;
      boxDataCompression.EditValue = o.DataCompression;
      boxNoRecompute.EditValue = o.NoRecompute;
      boxFillFactor.Value = o.FillFactor;
      boxScanMode.EditValue = o.ScanMode;
      boxShowSettingsWhenConnectionChanged.Checked = Settings.ShowWhenConnectionChanged;

      boxStatsIgnoreHours.Value = o.StatsIgnoreHours;
      boxStatsIgnoreHoursEnabled.Checked = o.StatsIgnoreHoursEnabled;
      boxStatsIgnoreSampledPercent.Value = o.StatsIgnoreSampledPercent;
      boxStatsIgnoreSampledPercentEnabled.Checked = o.StatsIgnoreSampledPercentEnabled;

      boxScanHeap.Checked = o.ScanHeap;
      boxScanClusteredIndex.Checked = o.ScanClusteredIndex;
      boxScanNonClusteredIndex.Checked = o.ScanNonClusteredIndex;
      boxScanClusteredColumnstore.Checked = o.ScanClusteredColumnstore;
      boxScanNonClusteredColumnstore.Checked = o.ScanNonClusteredColumnstore;
      boxScanMissingIndex.Checked = o.ScanMissingIndex;

      boxIncludeSchemas.EditValue = string.Join(";", o.IncludeSchemas);
      boxExcludeSchemas.EditValue = string.Join(";", o.ExcludeSchemas);
      boxIncludeObject.EditValue = string.Join(";", o.IncludeObject);
      boxExcludeObject.EditValue = string.Join(";", o.ExcludeObject);
      boxIgnorePermissions.Checked = o.IgnorePermissions;
      boxIgnoreReadOnlyFL.Checked = o.IgnoreReadOnlyFL;
      boxIgnoreHeapWithCompression.Checked = o.IgnoreHeapWithCompression;
      boxShowOnlyMore1000Rows.Checked = o.ShowOnlyMore1000Rows;
    }

    public Options GetSettings() {
      return new Options {
        SkipOperation = Format.Operation((string)boxSkipThreshold.EditValue),
        FirstOperation = Format.Operation((string)boxFirstThreshold.EditValue),
        SecondOperation = Format.Operation((string)boxSecondThreshold.EditValue),
        FirstThreshold = boxThreshold.Value.Minimum,
        SecondThreshold = boxThreshold.Value.Maximum,
        MinIndexSize = boxMinIndexSize.Value.Minimum,
        PreDescribeSize = boxMinIndexSize.Value.Maximum,
        MaxIndexSize = boxMaxIndexSize.Value,
        MaxDop = (int)boxMaxDod.Value,
        Online = boxOnline.Checked,
        PadIndex = boxPadIndex.Checked,
        SortInTempDb = boxSortInTempDb.Checked,
        LobCompaction = boxLobCompaction.Checked,
        SampleStatsPercent = (int)boxStatsSamplePercent.Value,
        ConnectionTimeout = (int)boxConnectionTimeout.Value,
        CommandTimeout = (int)boxCommandTimeout.Value,
        WaitAtLowPriority = boxWaitAtLowPriority.Checked,
        MaxDuration = (int)boxMaxDuration.Value,
        AbortAfterWait = Value<AbortAfterWait>(boxAbortAfterWait),
        DataCompression = Value<DataCompression>(boxDataCompression),
        NoRecompute = Value<NoRecompute>(boxNoRecompute),
        FillFactor = (int)boxFillFactor.Value,
        ScanMode = Value<ScanMode>(boxScanMode),

        StatsIgnoreHours = (int)boxStatsIgnoreHours.Value,
        StatsIgnoreHoursEnabled = boxStatsIgnoreHoursEnabled.Checked,
        StatsIgnoreSampledPercent = (int)boxStatsIgnoreSampledPercent.Value,
        StatsIgnoreSampledPercentEnabled = boxStatsIgnoreSampledPercentEnabled.Checked,

        ScanHeap = boxScanHeap.Checked,
        ScanClusteredIndex = boxScanClusteredIndex.Checked,
        ScanNonClusteredIndex = boxScanNonClusteredIndex.Checked,
        ScanClusteredColumnstore = boxScanClusteredColumnstore.Checked,
        ScanNonClusteredColumnstore = boxScanNonClusteredColumnstore.Checked,
        ScanMissingIndex = boxScanMissingIndex.Checked,

        IncludeSchemas = Names(boxIncludeSchemas),
        ExcludeSchemas = Names(boxExcludeSchemas),
        IncludeObject = Names(boxIncludeObject),
        ExcludeObject = Names(boxExcludeObject),
        IgnorePermissions = boxIgnorePermissions.Checked,
        IgnoreReadOnlyFL = boxIgnoreReadOnlyFL.Checked,
        IgnoreHeapWithCompression = boxIgnoreHeapWithCompression.Checked,
        ShowOnlyMore1000Rows = boxShowOnlyMore1000Rows.Checked
      };

    }

    #region Controls

    // As they are in the window now, accepted or not
    private void ButtonCopyClick(object sender, EventArgs e) => Dialogs.Copy(this, Job.ToJson(GetSettings()));

    private void ButtonRestoreClick(object sender, EventArgs e) {
      UpdateControls(new Options());
    }

    private void IndexSizeValueChanged(object sender, EventArgs e) {
      labelSize.Text = $@">= {Format.Megabytes(boxMinIndexSize.Value.Minimum)} ... {Format.Megabytes(boxMinIndexSize.Value.Maximum)} <= {Format.Megabytes(boxMaxIndexSize.Value)}";
    }

    private void ThresholdValueChanged(object sender, EventArgs e) {
      labelSkipThreshold.Text = $@"< {boxThreshold.Value.Minimum}%";
      labelFirstThreshold.Text = $@">= {boxThreshold.Value.Minimum}% AND < {boxThreshold.Value.Maximum }%";
      labelSecondThreshold.Text = $@">= {boxThreshold.Value.Maximum}%";
    }

    private void TrackBarEditValueChanged(object sender, EventArgs e) {
      var obj = (RangeTrackBarControl)sender;
      TrackBarRange val = obj.Value;

      if (val.Minimum == val.Maximum) {
        if (val.Minimum > 0)
          val.Minimum -= 1;
        else
          val.Maximum += 1;
      }

      obj.Value = val;
    }

    private void IndexTypeCheckedChanged(object sender, EventArgs e) {
      buttonOK.Enabled = (
             boxScanHeap.Checked
          || boxScanClusteredIndex.Checked
          || boxScanNonClusteredIndex.Checked
          || boxScanClusteredColumnstore.Checked
          || boxScanNonClusteredColumnstore.Checked
          || boxScanMissingIndex.Checked
        );
    }

    private void TokenValidate(object sender, TokenEditValidateTokenEventArgs e) {
      e.IsValid = true;
    }

    #endregion

    // An emptied box has no value at all
    private static List<string> Names(BaseEdit box) => new List<string>(Convert.ToString(box.EditValue).Split(';'));

    private static T Value<T>(BaseEdit box) => (T)Enum.Parse(typeof(T), box.EditValue.ToString());

    // It is of the application, not of the options of a tab
    protected override void OnFormClosed(FormClosedEventArgs e) {
      base.OnFormClosed(e);
      if (DialogResult == DialogResult.OK)
        Settings.ShowWhenConnectionChanged = boxShowSettingsWhenConnectionChanged.Checked;
    }

    protected override bool ProcessDialogKey(Keys keyData) => Dialogs.CloseByKey(this, keyData, buttonOK.Enabled) || base.ProcessDialogKey(keyData);

  }

}
