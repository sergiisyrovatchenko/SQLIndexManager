using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;

namespace SQLIndexManager {

  public partial class DatabaseBox : XtraForm {

    private const string Title = "Databases";

    private readonly Host _host;
    private readonly Options _options;
    private readonly HashSet<string> _chosen; // By name, also those the search hides

    public DatabaseBox(Host host, Options options = null) {
      InitializeComponent();

      // Not in the designer: it would write copies of the files into the resx of the form
      IconOptions.SvgImage = Icons.DatabaseGroup;
      buttonRefresh.ImageOptions.SvgImage = Icons.Refresh;

      Text = Title;
      _host = host;
      _options = options ?? Settings.Options;
      _chosen = new HashSet<string>(host.Databases);

      GridMethod.Apply(view);
      view.DoubleClick += GridMethod.GridDoubleClick;
      new RowChecks(view, row => _chosen.Contains(((Database)row).DatabaseName), Check, UpdateOk);

      // Azure does not tell the sizes
      if (_host.ServerInfo.IsAzure) {
        TotalSize.Visible = DataSize.Visible = LogSize.Visible = DataFreeSize.Visible = LogFreeSize.Visible = false;
        view.SortInfo.Clear();
        view.SortInfo.Add(new GridColumnSortInfo(DatabaseName, ColumnSortOrder.Ascending));
      }
    }

    protected override void OnLoad(EventArgs e) {
      base.OnLoad(e);
      RefreshDatabases();
    }

    private void ButtonRefreshClick(object sender, EventArgs e) => RefreshDatabases();

    // The biggest first
    public List<string> GetDatabases() =>
      _databases.Where(_ => _chosen.Contains(_.DatabaseName)).OrderByDescending(_ => _.TotalSize).Select(_ => _.DatabaseName).ToList();

    private void Check(object row, bool isChosen) {
      string name = ((Database)row).DatabaseName;
      if (isChosen)
        _chosen.Add(name);
      else
        _chosen.Remove(name);
    }

    private void UpdateOk() => buttonOK.Enabled = GetDatabases().Count > 0;

    #region Refresh Databases

    private bool _scanning;
    private List<Database> _databases = new List<Database>();
    private List<DiskInfo> _disks = new List<DiskInfo>();

    private async void RefreshDatabases() {
      if (_scanning) return;
      _scanning = true;

      Output.Add("Refresh databases...");
      Stopwatch watch = Stopwatch.StartNew();
      buttonOK.Enabled = false;
      buttonRefresh.Enabled = false;

      List<(string Step, Exception Error)> errors;
      try {
        errors = await Task.Run(() => Options.Use(_options, ReadDatabases));
      }
      finally {
        _scanning = false;
      }

      if (IsDisposed) return;

      foreach ((string step, Exception error) in errors)
        Dialogs.ShowErrorFrom(error, step, _host.ServerInfo);

      ScanDatabasesFinish();
      Output.Add($"Found {_databases.Count} databases", null, watch.ElapsedMilliseconds);
    }

    // On a worker. A step that fails leaves the others what they read
    private List<(string Step, Exception Error)> ReadDatabases() {
      List<(string, Exception)> errors = new List<(string, Exception)>();
      List<DiskInfo> disks = new List<DiskInfo>();
      List<Database> databases = new List<Database>();

      using (SqlConnection connection = Connection.Create(_host)) {
        Try("Refresh failed", connection.Open);
        if (errors.Count == 0) {
          Try("Refresh disk info failed", () => disks = QueryEngine.GetDiskInfo(connection, _host.ServerInfo));
          Try("Refresh databases failed", () => databases = QueryEngine.GetDatabases(connection, _host.ServerInfo));
          if (databases.Count > 0 && !_host.ServerInfo.IsAzure)
            Try("Refresh database sizes failed", () => QueryEngine.RefreshDatabaseSize(connection, databases));
        }
      }

      _disks = disks;
      _databases = databases;
      return errors;

      void Try(string step, Action read) {
        try {
          read();
        }
        catch (Exception ex) {
          errors.Add((step, ex));
        }
      }
    }

    private void ScanDatabasesFinish() {
      Text = _disks.Count > 0 ? $"{Title}      {string.Join("  |  ", _disks)}" : Title;

      grid.DataSource = null;

      if (_databases.Count > 0) {
        long max = _databases.Max(_ => _.TotalSize);
        foreach (GridFormatRule rule in view.FormatRules)
          ((FormatConditionRuleDataBar)rule.Rule).Maximum = max;

        grid.DataSource = _databases;
      }

      UpdateOk();
      buttonRefresh.Enabled = true;
    }

    #endregion

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
      if (keyData != Keys.F5) return base.ProcessCmdKey(ref msg, keyData);

      RefreshDatabases();
      return true;
    }

    protected override bool ProcessDialogKey(Keys keyData) => Dialogs.CloseByKey(this, keyData, buttonOK.Enabled) || base.ProcessDialogKey(keyData);

  }

}
