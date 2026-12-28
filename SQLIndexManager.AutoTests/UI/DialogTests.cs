using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.UI {

  // The connection dialog: the fields, the recent connections, Connect and Cancel
  [TestClass]
  public class ConnectionBoxTests {

    [TestInitialize]
    public void Reset() {
      Probe.ResetSettings();
      Settings.Hosts.Clear();
    }

    private static T Of<T>(ConnectionBox form, string name) => Probe.Field<T>(form, name);
    private static RecentHost Current(ConnectionBox form) => (RecentHost)Probe.Call(form, "Current");

    private static RecentHost App() => new RecentHost {
      Server = "history-srv", AuthType = AuthTypes.Sql, User = "app", Password = "secret", RememberPassword = true, ReadOnlyIntent = true, CommandTimeout = 300, ConnectTimeout = 20, IsUserConnection = true
    };

    [TestMethod]
    public void TheFirstStart_IsEmpty() => Probe.OnStaThread(() => {
      using (ConnectionBox form = new ConnectionBox()) {
        Assert.AreEqual("localhost", Current(form).Server);
        Assert.AreEqual(AuthTypes.Windows, Current(form).AuthType);
        Assert.AreEqual(Host.WindowsUser, Of<TextEdit>(form, "_login").Text);
        Assert.IsFalse(Of<TextEdit>(form, "_login").Enabled || Of<TextEdit>(form, "_password").Enabled);
        Assert.AreEqual("No recent connections", Of<ImageComboBoxEdit>(form, "_history").Properties.NullValuePrompt);
        Assert.AreEqual($"{Settings.Options.ConnectionTimeout} {Settings.Options.CommandTimeout}", $"{Current(form).ConnectTimeout} {Current(form).CommandTimeout}", "the timeouts of the options");
        Assert.IsFalse(Probe.AllControls(form).Any(_ => _.Text == "Database"), "the databases are chosen in a dialog of their own");
      }
    });

    [TestMethod]
    public void ARecentConnection_FillsTheFields() => Probe.OnStaThread(() => {
      Settings.Hosts.AddRange(new[] { new RecentHost { Server = "first", IsUserConnection = true }, App(), new RecentHost { Server = "LOCAL" } });
      using (ConnectionBox form = new ConnectionBox()) {
        ImageComboBoxEdit recent = Of<ImageComboBoxEdit>(form, "_history");
        Assert.AreEqual(2, recent.Properties.Items.Count, "without the instances never connected to");
        Assert.AreEqual("first", ((RecentHost)recent.EditValue).Server, "the last one is shown picked");
        Assert.AreEqual("first|history-srv|LOCAL", string.Join("|", Of<ComboBoxEdit>(form, "_server").Properties.Items.Cast<object>()));

        recent.SelectedIndex = 1;
        RecentHost host = Current(form);
        Assert.AreEqual("history-srv Sql app secret True True 300 20", $"{host.Server} {host.AuthType} {host.User} {host.Password} {host.RememberPassword} {host.ReadOnlyIntent} {host.CommandTimeout} {host.ConnectTimeout}");
        recent.SelectedIndex = 0;
        host = Current(form);
        Assert.AreEqual("first Windows   False", $"{host.Server} {host.AuthType} {host.User} {host.Password} {host.ReadOnlyIntent}", "nothing of the other one is left");
      }
    });

    [TestMethod]
    public void APasswordNotRemembered_IsAskedForAgain() => Probe.OnStaThread(() => {
      RecentHost host = App();
      host.RememberPassword = false;
      Settings.Hosts.Add(host);
      using (ConnectionBox form = new ConnectionBox())
        Assert.AreEqual("app ", $"{Current(form).User} {Current(form).Password}");
    });

    [TestMethod]
    public void TheLogin_IsTrimmed_ThePasswordIsNot_AndWindowsHasNone() => Probe.OnStaThread(() => {
      using (ConnectionBox form = new ConnectionBox()) {
        ComboBoxEdit auth = Of<ComboBoxEdit>(form, "_auth");
        foreach (AuthTypes type in new[] { AuthTypes.Sql, AuthTypes.EntraPassword }) {
          auth.SelectedIndex = (int)type;
          Of<TextEdit>(form, "_login").Text = " app ";
          Of<TextEdit>(form, "_password").Text = " secret ";
          Assert.AreEqual($"{type}|app| secret ", $"{Current(form).AuthType}|{Current(form).User}|{Current(form).Password}");
        }
        foreach (AuthTypes type in new[] { AuthTypes.Windows, AuthTypes.EntraIntegrated }) {
          auth.SelectedIndex = (int)type;
          Assert.AreEqual($"{type}||", $"{Current(form).AuthType}|{Current(form).User}|{Current(form).Password}");
        }
        auth.SelectedIndex = (int)AuthTypes.Sql;
        Assert.AreEqual("app", Of<TextEdit>(form, "_login").Text, "the typed login is back");
      }
    });

    [TestMethod]
    public void Delete_ForgetsTheConnectionShown() => Probe.OnStaThread(() => {
      Settings.Hosts.AddRange(new[] { App(), new RecentHost { Server = "other", IsUserConnection = true } });
      using (ConnectionBox form = new ConnectionBox()) {
        Probe.Call(form, "OnHistoryKeyDown", null, new KeyEventArgs(Keys.Delete));
        Assert.AreEqual("other", Settings.Hosts.Single().Server);
        Assert.AreEqual(1, Of<ImageComboBoxEdit>(form, "_history").Properties.Items.Count);
      }
    });

    [TestMethod]
    public void Cancel_StopsConnecting_AndTheDialogStays() => Probe.OnStaThread(() => Probe.WithServer(true, server => {
      Settings.Hosts.Add(new RecentHost { Server = server, ConnectTimeout = 60 });
      using (ConnectionBox form = new ConnectionBox()) {
        form.Show();
        SimpleButton ok = Of<SimpleButton>(form, "_ok");
        var connectImage = ok.ImageOptions.SvgImage;
        Assert.AreEqual("Connect", ok.Text);

        ok.PerformClick();
        Assert.AreEqual("Cancel", ok.Text, "the button stops what it started");
        Assert.AreNotSame(connectImage, ok.ImageOptions.SvgImage);
        Assert.IsFalse(Of<Control>(form, "_props").Enabled || Of<Control>(form, "_options").Enabled, "the fields are locked");

        ok.PerformClick();
        Assert.IsTrue(Probe.WaitFor(() => ok.Text == "Connect"), "stopped long before the timeout");
        Assert.AreEqual("Cancelled.", Of<LabelControl>(form, "_status").Text);
        Assert.IsTrue(form.Visible && Of<Control>(form, "_props").Enabled && form.Host == null);
      }
    }));

  }

  // The other dialogs
  [TestClass]
  public class DialogTests {

    [TestInitialize]
    public void Reset() => Probe.ResetSettings();

    // Copy: pasted between single quotes into a command of PowerShell, so it has none of them
    [TestMethod]
    public void TheSettings_GiveBackWhatTheyShow() => Probe.OnStaThread(() => {
      Options options = new Options {
        FirstThreshold = 7, SecondThreshold = 44, MinIndexSize = 1, MaxIndexSize = 524288, SkipOperation = IndexOp.NO_ACTION, SecondOperation = IndexOp.UPDATE_STATISTICS_FULL,
        MaxDop = 3, FillFactor = 90, Online = true, ScanMode = ScanMode.DETAILED, DataCompression = DataCompression.PAGE, StatsIgnoreHours = 48,
        NoRecompute = NoRecompute.ON, ScanHeap = false, IncludeSchemas = new List<string> { "d'bo", "Sales" }, ExcludeObject = new List<string> { "a", "%b%" }
      };
      using (SettingsBox form = new SettingsBox(options)) {
        form.Show();
        string json = Job.ToJson(form.GetSettings());
        Assert.AreEqual(Job.ToJson(options), json);
        Assert.AreEqual(json, Job.ToJson(new Job(json).Options), "the same on the other side");
        Assert.IsFalse(json.Contains("'"), json);
        StringAssert.Contains(json, "\n    \"FirstThreshold\": 7,", "a setting to a line");

        Probe.Field<BaseEdit>(form, "boxIncludeSchemas").EditValue = null;
        Assert.AreEqual(0, form.GetSettings().IncludeSchemas.Count, "an emptied list is no names");
      }
    });

    // Enter accepts only when there is something to accept, Esc always closes
    [TestMethod]
    public void TheKeys_CloseADialog() => Probe.OnStaThread(() => {
      using (Form form = new Form()) {
        Assert.IsFalse(Dialogs.CloseByKey(form, Keys.Enter, false) || Dialogs.CloseByKey(form, Keys.A, true));
        Assert.AreEqual(DialogResult.None, form.DialogResult);
        Assert.IsTrue(Dialogs.CloseByKey(form, Keys.Enter, true) && form.DialogResult == DialogResult.OK);
        Assert.IsTrue(Dialogs.CloseByKey(form, Keys.Escape, false) && form.DialogResult == DialogResult.Cancel);
      }
    });

  }

  // The error dialog: what a bug report holds and the issue it opens on GitHub
  [TestClass]
  public class ErrorBoxTests {

    private static Exception Thrown() {
      try {
        throw new InvalidOperationException("outer", new FormatException("inner"));
      }
      catch (Exception ex) {
        return ex;
      }
    }

    [TestMethod]
    public void TheDetails_AreABugReport() => Probe.OnStaThread(() => {
      ServerInfo server = new ServerInfo("SECRET-NAME", "RTM", "CU1", "Developer Edition", "16.0.1000", false);
      using (ErrorBox form = new ErrorBox(Thrown(), "Scan indexes", server)) {
        string details = Probe.Field<MemoEdit>(form, "_details").Text;
        string[] lines = details.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
        StringAssert.StartsWith(lines[0], $"SQL Index Manager {AppInfo.Version} (");
        StringAssert.Contains(lines[1], "Windows");
        StringAssert.Contains(lines[1], ".NET");
        StringAssert.StartsWith(lines[3], "SQL Server 2022 RTM CU1");
        StringAssert.EndsWith(lines[4], " UTC, Scan indexes");
        StringAssert.Contains(details, "System.InvalidOperationException: outer ---> System.FormatException: inner");
        StringAssert.Contains(details, nameof(Thrown), "the stack trace");
        Assert.IsFalse(details.Contains("SECRET-NAME"), "the server's name is not told");
        Assert.AreSame(Probe.Field<SimpleButton>(form, "_close"), form.CancelButton, "Esc closes it");
        foreach (string button in new[] { "_copy", "_report", "_close" })
          Assert.IsNotNull(Probe.Field<SimpleButton>(form, button).ImageOptions.SvgImage, button);
      }
    });

    [TestMethod]
    public void ReportIssue_FillsInANewIssue() {
      string url = ErrorBox.IssueUrl("SqlException: It broke & burnt.\r\nMore words.", "line 1\r\nline 2");
      StringAssert.StartsWith(url, "https://github.com/sergiisyrovatchenko/SQLIndexManager/issues/new?title=SqlException%3A%20It%20broke%20%26%20burnt.&body=");
      StringAssert.Contains(Uri.UnescapeDataString(url), "```\nline 1\nline 2\n```");
    }

    [TestMethod]
    public void ALongReport_IsCutToAnAddressGitHubTakes() {
      foreach (string letter in new[] { "x", "Ж", "\U0001F4A5", "x\U0001F4A5" }) {
        string text = "top " + string.Concat(Enumerable.Repeat(letter, 20000));
        string url = ErrorBox.IssueUrl(text, text);
        Assert.IsTrue(url.Length <= 8000, $"{letter}: {url.Length}");
        StringAssert.Contains(Uri.UnescapeDataString(url), "```\ntop ", "the top is kept");
      }
    }

    // From a worker, whose thread is not STA: shown on one of its own
    [TestMethod]
    public void TheDialog_IsShownFromAnyThread() {
      string shown = null;
      using (System.Threading.ManualResetEvent closed = new System.Threading.ManualResetEvent(false)) {
        System.Threading.Thread worker = new System.Threading.Thread(() => { ErrorBox.ShowError(Thrown(), "worker", null); closed.Set(); });
        worker.SetApartmentState(System.Threading.ApartmentState.MTA);
        worker.Start();
        DateTime end = DateTime.UtcNow.AddSeconds(10);
        while (shown == null && DateTime.UtcNow < end) {
          System.Threading.Thread.Sleep(20);
          ErrorBox form = null;
          try { form = Application.OpenForms.OfType<ErrorBox>().FirstOrDefault(); }
          catch (InvalidOperationException) { } // The list changed meanwhile
          if (form == null || !form.IsHandleCreated || !form.Visible) continue;
          form.Invoke(new Action(() => { shown = Probe.Field<MemoEdit>(form, "_details").Text; form.Close(); }));
        }
        Assert.IsTrue(closed.WaitOne(5000), "it returns when closed");
      }
      StringAssert.Contains(shown, "UTC, worker");
    }

  }

}
