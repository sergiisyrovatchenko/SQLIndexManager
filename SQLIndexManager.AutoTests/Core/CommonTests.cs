using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.Core {

  // The small parts: the server's version, the sizes, the progress, the connection
  [TestClass]
  public class CommonTests {

    [TestMethod]
    public void TheServer_AllowsWhatItsEditionDoes() {
      string Of(string version, string edition) {
        ServerInfo info = new ServerInfo("S", "RTM", "CU1", edition, version, false);
        return $"{(info.IsColumnstoreAvailable ? "columnstore " : "")}{(info.IsCompressionAvailable ? "compression " : "")}{(info.IsOnlineRebuildAvailable ? "online" : "")}".Trim();
      }
      Assert.AreEqual("compression online", Of("10.50.4000", "Enterprise Edition"));
      Assert.AreEqual("", Of("12.0.2000", "Standard Edition"));
      Assert.AreEqual("", Of("13.0.1601", "Standard Edition"));
      Assert.AreEqual("columnstore compression", Of("13.0.4001", "Standard Edition"), "2016 SP1");
      Assert.AreEqual("columnstore compression online", Of("16.0.1000", "Developer Edition"));
      Assert.AreEqual("columnstore compression online", Of("12.0.2000", "SQL Azure"));
      Assert.AreEqual("SQL Server 2022 RTM CU1 (16.0.1000) Developer Edition", new ServerInfo("S", "RTM", "CU1", "Developer Edition", "16.0.1000", false).ToString());
    }

    [TestMethod]
    public void Formats() {
      Assert.AreEqual("8 KB|1.50 MB|2 GB|-8 KB", string.Join("|", new[] { 1L, 192, 262144, -1 }.Select(_ => Invariant(_.FormatPages()))));
      Assert.AreEqual("[a]", "a".ToQuota());
      Assert.AreEqual("", ((string)null).Sort());
      CollectionAssert.AreEqual(new[] { "dbo", "x" }, new List<string> { " dbo ", "", "'x'" }.RemoveInvalidTokens());
    }

    private static string Invariant(string text) => text.Replace(',', '.');

    [TestMethod]
    public void Percent_IsOfTheWholeWork() {
      Assert.AreEqual(0, new ProgressStatus().Percent);
      Assert.AreEqual(25, new ProgressStatus { Databases = 2, Database = "a", Indexes = 1, IndexesTotal = 2 }.Percent);
      Assert.AreEqual(50, new ProgressStatus { Databases = 2, DatabasesDone = 1, Database = "b" }.Percent);
      Assert.AreEqual(30, new ProgressStatus { Databases = 5, Indexes = 4, Fixed = 3, IndexesTotal = 10 }.Percent, "a fix: those that are done");
      Assert.AreEqual(100, new ProgressStatus { Fixed = 12, IndexesTotal = 10 }.Percent);
      Assert.AreEqual("|0 / 5|2 / 5|5", string.Join("|", new ProgressStatus().IndexesText, new ProgressStatus { IndexesTotal = 5 }.IndexesText,
                                                         new ProgressStatus { Indexes = 2, IndexesTotal = 5 }.IndexesText, new ProgressStatus { Indexes = 5, IndexesTotal = 5 }.IndexesText));
    }

    [TestMethod]
    public void TheConnectionString_HasTheOptions() {
      Options.Default = new Options();
      System.Data.SqlClient.SqlConnectionStringBuilder Built(Host host) => new System.Data.SqlClient.SqlConnectionStringBuilder(Connection.GetConnectionString(host, null));

      var plain = Built(new Host { Server = "S" });
      Assert.AreEqual($"S master True False {Options.Default.ConnectionTimeout} ReadWrite", $"{plain.DataSource} {plain.InitialCatalog} {plain.IntegratedSecurity} {plain.Encrypt} {plain.ConnectTimeout} {plain.ApplicationIntent}");
      Assert.IsFalse(plain.Pooling, "no session is left on the server after the work");
      var sql = Built(new Host { Server = "S", AuthType = AuthTypes.Sql, User = "u", Password = " p ", Encrypt = true, TrustCertificate = false, MultiSubnet = true, ReadOnlyIntent = true, ConnectTimeout = 7 });
      Assert.AreEqual("False u  p  True False True ReadOnly 7", $"{sql.IntegratedSecurity} {sql.UserID} {sql.Password} {sql.Encrypt} {sql.TrustServerCertificate} {sql.MultiSubnetFailover} {sql.ApplicationIntent} {sql.ConnectTimeout}");
      Assert.AreEqual(System.Data.SqlClient.SqlAuthenticationMethod.ActiveDirectoryPassword, Built(new Host { Server = "S", AuthType = AuthTypes.EntraPassword, User = "u" }).Authentication);
      Assert.AreEqual(System.Data.SqlClient.SqlAuthenticationMethod.ActiveDirectoryIntegrated, Built(new Host { Server = "S", AuthType = AuthTypes.EntraIntegrated }).Authentication);
    }

    [TestMethod]
    public void TheTimeLeft_IsByTheSize() {
      ProgressStatus ps = new ProgressStatus { Fixed = 1, IndexesTotal = 10, TotalSize = 1000, IndexesSize = 100 };
      double? Left(long? current = null, int seconds = 0) => ps.GetTimeLeft(current, TimeSpan.FromSeconds(seconds))?.TotalSeconds;
      ps.AddDone(100, 12000);
      Assert.IsNull(Left(), "one tells nothing");

      // 0.1 s a page and 2 s an index
      ps.AddDone(300, 32000);
      ps.Fixed = 2;
      ps.IndexesSize = 400;
      Assert.AreEqual(60 + 16, Left().Value, 0.01, "paused");
      Assert.AreEqual(76, Left(100).Value, 0.01);
      Assert.AreEqual(72, Left(100, 4).Value, 0.01, "it goes down while an index is being done");
      Assert.AreEqual(64, Left(100, 60).Value, 0.01, "a slower one is not taken off the others");

      ps = new ProgressStatus { Fixed = 2, IndexesTotal = 4, TotalSize = 400, IndexesSize = 200 };
      ps.AddDone(100, 5000);
      ps.AddDone(100, 7000);
      Assert.AreEqual(12, Left().Value, 0.01, "all of one size");
    }

  }

}
