using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.UI {

  // The recent servers in the settings, their passwords encrypted for the Windows user
  [TestClass]
  public class HostTests {

    private const string Key = "connections.recent";
    private const string Password = "p\tЖ;=\n%";

    private static RecentHost SqlHost() => new RecentHost {
      Server = @"SRV\I,1433", AuthType = AuthTypes.Sql, User = "sa", Password = Password, RememberPassword = true, Databases = new List<string> { "a b", "Б\t" }, IsUserConnection = true
    };

    [TestMethod]
    public void Servers_ComeBackInOrder() {
      UserSettings settings = new UserSettings();
      HostStore.Save(settings, new[] { SqlHost(), new RecentHost { Server = "WIN" } });
      List<RecentHost> hosts = HostStore.Load(settings);

      Assert.AreEqual(@"SRV\I,1433|WIN", string.Join("|", hosts.Select(_ => _.Server)));
      Assert.AreEqual(AuthTypes.Sql, hosts[0].AuthType);
      Assert.AreEqual("sa", hosts[0].User);
      Assert.AreEqual(Password, hosts[0].Password);
      CollectionAssert.AreEqual(SqlHost().Databases, hosts[0].Databases);
      Assert.AreEqual(AuthTypes.Windows, hosts[1].AuthType);
      Assert.AreEqual(0, hosts[1].Databases.Count);
      Assert.IsTrue(hosts.All(_ => _.IsUserConnection), "saved again next time");
      Assert.AreEqual(0, HostStore.Load(new UserSettings()).Count);
    }

    [TestMethod]
    public void ThePassword_IsNotReadable() {
      UserSettings settings = new UserSettings();
      HostStore.Save(settings, new[] { new RecentHost { Server = "S", AuthType = AuthTypes.Sql, User = "u", Password = "Secret#1", RememberPassword = true } });
      string line = Uri.UnescapeDataString(settings.Get(Key));
      Assert.IsFalse(line.Contains("Secret#1"));
      Assert.IsFalse(line.Contains(Convert.ToBase64String(Encoding.UTF8.GetBytes("Secret#1"))));
    }

    // The encryption gives another text every time: saved so, every close would overwrite the other instance's servers
    [TestMethod]
    public void AnUnchangedPassword_IsNotEncryptedAgain() {
      UserSettings settings = new UserSettings();
      HostStore.Save(settings, new[] { SqlHost() });
      string saved = settings.Get(Key);
      List<RecentHost> hosts = HostStore.Load(settings);
      HostStore.Save(settings, hosts);
      Assert.AreEqual(saved, settings.Get(Key));

      hosts[0].Password = "new";
      HostStore.Save(settings, hosts);
      Assert.AreEqual("new", HostStore.Load(settings)[0].Password);
    }

    [TestMethod]
    public void APasswordOfAnotherUser_IsNone_ButKept() {
      string foreign = Convert.ToBase64String(new byte[40]);
      foreach (string text in new[] { foreign, "not base64" }) {
        RecentHost host = new RecentHost { Server = "S", AuthType = AuthTypes.Sql, User = "u", ProtectedPassword = text };
        Assert.IsNull(host.Password);
        Assert.AreEqual(text, host.ProtectedPassword);
      }
    }

    [TestMethod]
    public void APassword_IsSavedOnlyWhenAskedFor() {
      UserSettings settings = new UserSettings();
      RecentHost host = SqlHost();
      host.RememberPassword = false;
      HostStore.Save(settings, new[] { host });
      RecentHost read = HostStore.Load(settings)[0];
      Assert.IsTrue(read.Password == null && !read.RememberPassword);
      Assert.AreEqual(Password, host.Password, "the open connection keeps it");
    }

    [TestMethod]
    public void TheOptions_AreKept_AndOldLinesAreRead() {
      UserSettings settings = new UserSettings();
      HostStore.Save(settings, new[] {
        new RecentHost { Server = "S", AuthType = AuthTypes.EntraPassword, User = "u", Encrypt = true, TrustCertificate = false, MultiSubnet = true, ReadOnlyIntent = true, ConnectTimeout = 10, CommandTimeout = 0 },
        new RecentHost { Server = "D" }
      });
      string Options(RecentHost _) => $"{_.AuthType} {_.User} {_.Encrypt} {_.TrustCertificate} {_.MultiSubnet} {_.ReadOnlyIntent} {_.ConnectTimeout} {_.CommandTimeout}";
      List<RecentHost> hosts = HostStore.Load(settings);
      Assert.AreEqual("EntraPassword u True False True True 10 0", Options(hosts[0]));
      Assert.AreEqual("Windows  False True False False  ", Options(hosts[1]));

      settings.Set(Key, "S\tSql\tsa\t\tdb"); // Before the options were kept
      Assert.AreEqual("Sql sa False True False False  ", Options(HostStore.Load(settings)[0]));
      Assert.AreEqual("db", HostStore.Load(settings)[0].Databases.Single());
    }

    [TestMethod]
    public void AnotherLogin_IsAnotherConnection_WithTheServersDatabases() {
      Probe.ResetSettings();
      Settings.Hosts.Clear();
      Settings.AddRecentHost(new RecentHost { Server = "S", IsUserConnection = true, Databases = new List<string> { "db" } });
      Settings.AddRecentHost(new RecentHost { Server = "s", IsUserConnection = true, AuthType = AuthTypes.Sql, User = "app" });
      Settings.AddRecentHost(new RecentHost { Server = "S", IsUserConnection = true, AuthType = AuthTypes.Sql, User = "APP" });
      Assert.AreEqual("Sql APP db|Windows  db", string.Join("|", Settings.Hosts.Select(_ => $"{_.AuthType} {_.User} {_.Databases.Single()}")));

      Settings.Hosts.Add(new RecentHost { Server = "LOCAL" });
      Settings.ForgetHosts(_ => true);
      Assert.AreEqual("LOCAL", Settings.Hosts.Single().Server, "what was not connected to stays");
    }

    [TestMethod]
    public void ARecentServer_GoesFirst_WithItsDatabases() {
      Probe.ResetSettings();
      Settings.Hosts.Add(new RecentHost { Server = "Second", Databases = new List<string> { "db" } });
      Settings.AddRecentHost(new RecentHost { Server = "SECOND" });
      Assert.AreEqual("SECOND|TEST", string.Join("|", Settings.Hosts.Select(_ => _.Server)));
      CollectionAssert.AreEqual(new[] { "db" }, Settings.Hosts[0].Databases);
    }

    // Two tabs of one server: what is chosen in one is for the next connection, not for the other tab
    [TestMethod]
    public void WhatATabChooses_IsForTheNextTime() {
      Probe.ResetSettings();
      RecentHost host = Probe.Server("S");
      Settings.AddRecentHost(host);
      RecentHost first = host.Clone(), second = host.Clone();
      first.Databases = new List<string> { "other" };
      first.ConnectTimeout = 7;
      first.CommandTimeout = 77;
      Settings.SaveChoices(first);
      Assert.AreEqual("other 7 77", $"{Settings.Hosts[0].Databases.Single()} {Settings.Hosts[0].ConnectTimeout} {Settings.Hosts[0].CommandTimeout}");
      Assert.AreEqual("db ", $"{second.Databases.Single()} {second.ConnectTimeout}");
    }

  }

}
