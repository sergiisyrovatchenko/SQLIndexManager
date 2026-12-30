using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using Microsoft.Win32;

namespace SQLIndexManager {

  // The options and the servers of the application, kept in the settings file (UserSettings)
  public static class Settings {

    // The tests: nothing is read nor saved
    public static bool IgnoreFileSetting = false;

    private static readonly Lazy<UserSettings> _store = new Lazy<UserSettings>(() => IgnoreFileSetting ? new UserSettings() : new UserSettings(AppInfo.SettingFileName));
    private static Options _options;
    private static List<RecentHost> _hosts;

    // Every other key: the window, the grid layout, the update check
    public static UserSettings Store => _store.Value;

    // The last ones chosen: a new tab starts with them, and what is done outside of a tab goes by them
    public static Options Options {
      get {
        if (_options == null)
          Options.Default = _options = OptionsStore.Load(Store);
        return _options;
      }
      set {
        Options.Default = _options = value;
        OptionsStore.Save(Store, value);
      }
    }

    // Whether the settings open after another server or other databases are chosen
    public static bool ShowWhenConnectionChanged {
      get => Store.Get("options.ShowSettingsWhenConnectionChanged", "1") == "1";
      set => Store.Set("options.ShowSettingsWhenConnectionChanged", value ? "1" : "0");
    }

    public static List<RecentHost> Hosts => _hosts ?? (_hosts = LoadHosts());

    // Puts the host first in the saved list, in place of the same connection; a server saved before keeps its databases
    public static void AddRecentHost(RecentHost host) {
      RecentHost oldHost = Hosts.FirstOrDefault(_ => _.SameAs(host)) ?? Hosts.FirstOrDefault(_ => _.IsServer(host.Server));
      if (oldHost != null) {
        host.Databases = oldHost.Databases;
      }
      if (oldHost?.SameAs(host) == true) {
        host.ConnectedUtc = host.ConnectedUtc ?? oldHost.ConnectedUtc;
        host.ExploredUtc = host.ExploredUtc ?? oldHost.ExploredUtc;
        host.ConnectTimeout = host.ConnectTimeout ?? oldHost.ConnectTimeout;
        host.CommandTimeout = host.CommandTimeout ?? oldHost.CommandTimeout;
      }

      Hosts.RemoveAll(_ => _.SameAs(host) || !_.IsUserConnection && _.IsServer(host.Server));
      Hosts.Insert(0, host);
    }

    // What was chosen for a connection in one of its tabs, for the next time: the databases and the timeouts
    public static void SaveChoices(RecentHost host) {
      foreach (RecentHost saved in Hosts.Where(_ => _.SameAs(host))) {
        saved.Databases = host.Databases;
        saved.ConnectTimeout = host.ConnectTimeout;
        saved.CommandTimeout = host.CommandTimeout;
      }
      Save();
    }

    // Takes recent connections out of the list, their passwords with them; the instances of this computer stay
    public static void ForgetHosts(Predicate<RecentHost> match) {
      Hosts.RemoveAll(_ => _.IsUserConnection && match(_));
      if (!IgnoreFileSetting) AddLocalHosts(Hosts);
      Save();
    }

    public static void Save() {
      if (IgnoreFileSetting) return;

      HostStore.Save(Store, Hosts.Where(_ => _.IsUserConnection));
      Store.Save();
    }

    // The saved servers, then the instances of this computer
    private static List<RecentHost> LoadHosts() {
      List<RecentHost> hosts = HostStore.Load(Store);
      if (!IgnoreFileSetting) AddLocalHosts(hosts);
      return hosts;
    }

    private static void AddLocalHosts(List<RecentHost> hosts) {
      foreach (string instance in LocalInstances()) {
        string server = instance == "MSSQLSERVER" ? Environment.MachineName : $"{Environment.MachineName}\\{instance}";
        if (!hosts.Exists(_ => _.IsServer(server)))
          hosts.Add(new RecentHost { Server = server });
      }

      if (hosts.Count == 0)
        hosts.Add(new RecentHost { Server = Environment.MachineName });
    }

    private static string[] LocalInstances() {
      try {
        using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, Environment.Is64BitOperatingSystem ? RegistryView.Registry64 : RegistryView.Registry32))
        using (RegistryKey instances = hklm.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL", false))
          return instances?.GetValueNames() ?? new string[0];
      }
      catch (Exception ex) when (ex is SecurityException || ex is UnauthorizedAccessException || ex is IOException) {
        Output.Add("Failed to read registry", ex.Message);
        return new string[0];
      }
    }

  }

}
