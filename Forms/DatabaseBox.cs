using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SQLIndexManager.Properties;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQLIndexManager {

  public partial class DatabaseBox : XtraForm {

    private readonly Host _host;

    public DatabaseBox(Host host) {
      InitializeComponent();
      Text = Resources.DatabaseBoxTitle;
      _host = host;

      view.CustomColumnDisplayText += GridMethod.GridColumnDisplayText;
      view.RowCellStyle += GridMethod.GridRowCellStyle;
      view.DoubleClick += GridMethod.GridDoubleClick;

      if (_host.ServerInfo.IsAzure) {
        TotalSize.Visible = DataSize.Visible = LogSize.Visible = DataFreeSize.Visible = LogFreeSize.Visible = false;
        view.SortInfo.Clear();
        view.SortInfo.Add(new GridColumnSortInfo(DatabaseName, ColumnSortOrder.Ascending));
      }

      RefreshDatabases();
    }

    private void ButtonRefreshClick(object sender, EventArgs e) {
      RefreshDatabases();
    }

    public List<string> GetDatabases() {
      List<string> dbs = new List<string>();
      int[] rows = view.GetSelectedRows();

      foreach (int row in rows) {
        Database db = (Database)view.GetRow(row);
        dbs.Add(db.DatabaseName);
      }

      return dbs;
    }

    #region Refresh Databases

    private bool _scanning;
    private List<Database> _databases = new List<Database>();
    private List<DiskInfo> _disks = new List<DiskInfo>();
    private Stopwatch _ts = new Stopwatch();

    private sealed class ScanResult {
      public List<Database> Databases = new List<Database>();
      public List<DiskInfo> Disks = new List<DiskInfo>();
      public readonly List<KeyValuePair<string, Exception>> Errors = new List<KeyValuePair<string, Exception>>();
    }

    private static ScanResult ScanDatabases(Host host) {
      ScanResult result = new ScanResult();

      using (SqlConnection connection = Connection.Create(host)) {
        try {
          connection.Open();

          try { result.Disks = QueryEngine.GetDiskInfo(connection, host.ServerInfo); }
          catch (Exception ex) { result.Errors.Add(new KeyValuePair<string, Exception>("Refresh disk info failed", ex)); }

          try { result.Databases = QueryEngine.GetDatabases(connection); }
          catch (Exception ex) { result.Errors.Add(new KeyValuePair<string, Exception>("Refresh databases failed", ex)); }

          if (result.Databases.Count > 0 && !host.ServerInfo.IsAzure) {
            try { QueryEngine.RefreshDatabaseSize(connection, result.Databases); }
            catch (Exception ex) { result.Errors.Add(new KeyValuePair<string, Exception>("Refresh database sizes failed", ex)); }
          }
        }
        catch (Exception ex) {
          result.Errors.Add(new KeyValuePair<string, Exception>("Refresh failed", ex));
        }
      }

      return result;
    }

    private void ScanDatabasesFinish() {
      Text = _disks.Count > 0
          ? $"{Resources.DatabaseBoxTitle}      {string.Join("  |  ", _disks.Select(_ => _.ToString()))}"
          : Resources.DatabaseBoxTitle;

      grid.DataSource = null;

      if (_databases.Count > 0) {
        var max = _databases.Max(_ => _.TotalSize);
        foreach (var rule in view.FormatRules) {
          ((FormatConditionRuleDataBar)rule.Rule).Maximum = max;
        }

        grid.DataSource = _databases;

        foreach (string db in _host.Databases) {
          int index = view.LocateByValue(DatabaseName.FieldName, db);
          view.SelectRow(index);
        }
      }

      _ts.Stop();
      buttonRefresh.Enabled = true;
      Output.Current.Add($"Found {_databases.Count} databases", null, _ts.ElapsedMilliseconds);
    }

    private async void RefreshDatabases() {
      if (_scanning) return;
      _scanning = true;

      Output.Current.Add("Refresh databases...");

      _ts = Stopwatch.StartNew();
      buttonOK.Enabled = false;
      buttonRefresh.Enabled = false;
      TotalSize.Visible = DataSize.Visible = LogSize.Visible = DataFreeSize.Visible = LogFreeSize.Visible = !_host.ServerInfo.IsAzure;

      ScanResult result;
      try {
        result = await Task.Run(() => ScanDatabases(_host));
      }
      finally {
        _scanning = false;
      }

      if (IsDisposed) return;

      foreach (KeyValuePair<string, Exception> error in result.Errors)
        Utils.ShowErrorFrom(error.Value, error.Key, _host.ServerInfo);

      _disks = result.Disks;
      _databases = result.Databases;
      ScanDatabasesFinish();
    }

    #endregion

    #region Override Methods

    protected override bool ProcessKeyPreview(ref Message m) {
      if ((Keys)m.WParam == Keys.F5) {
        RefreshDatabases();
        return true;
      }

      return base.ProcessKeyPreview(ref m);
    }

    protected override bool ProcessDialogKey(Keys keyData) {
      if (keyData == Keys.Escape) {
        DialogResult = DialogResult.Cancel;
        return true;
      }

      if (keyData == Keys.Enter && buttonOK.Enabled) {
        DialogResult = DialogResult.OK;
        return true;
      }

      return base.ProcessDialogKey(keyData);
    }

    #endregion

    #region Grid Methods

    private void GridSelectionChanged(object sender, SelectionChangedEventArgs e) {
      buttonOK.Enabled = ((GridView)sender).SelectedRowsCount > 0;
    }

    #endregion

  }

}
