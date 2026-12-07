using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using Microsoft.Win32;

namespace SQLIndexManager {

  public class Settings {

    private static GlobalSettings _current;
    private static Host _activeHost;
    public static bool IgnoreFileSetting = false;

    public static Host ActiveHost {
      get => _activeHost;
      set {
        _activeHost = value;
        
        Host oldHost = _current.Hosts.FirstOrDefault(_ => string.Equals(_.Server, _activeHost.Server, StringComparison.CurrentCultureIgnoreCase));
        if (oldHost != null) {
          value.Databases = oldHost.Databases;
        }

        _current.Hosts.Remove(oldHost);
        _current.Hosts.Insert(0, _activeHost);
      }
    }

    public static ServerInfo ServerInfo => _activeHost.ServerInfo;

    public static List<Host> Hosts {
      get => Instance.Hosts;
      set => Instance.Hosts = value;
    }

    public static UpdateInfo Update => Instance.Update ?? (Instance.Update = new UpdateInfo());

    public static Options Options {
      get => Instance.Options;
      set => Instance.Options = value;
    }

    private static GlobalSettings Instance {
      get {
        if (_current == null) {
          _current = new GlobalSettings();
          if (!IgnoreFileSetting)
            Load();
        }

        return _current;
      }
    }

    private static readonly Lazy<XmlSerializer> Serializer = new Lazy<XmlSerializer>(() => new XmlSerializer(typeof(GlobalSettings)));

    public static void Save() {
      if (IgnoreFileSetting || _current == null)
        return;

      string target = AppInfo.SettingFileName;
      string temp = target + ".tmp";

      try {
        GlobalSettings copy = new GlobalSettings {
          Options = _current.Options,
          Update = _current.Update,
          Hosts = _current.Hosts
                    .Where(_ => _.IsUserConnection)
                    .Select(_ => new Host {
                      Server = _.Server,
                      AuthType = _.AuthType,
                      User = _.User,
                      Password = _.AuthType == AuthTypes.Sql && _.Password != null ? AES.Encrypt(_.Password) : _.Password,
                      Databases = new List<string>(_.Databases ?? new List<string>())
                    })
                    .ToList()
        };

        using (FileStream writer = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None)) {
          Serializer.Value.Serialize(writer, copy);
        }

        if (File.Exists(target))
          File.Replace(temp, target, null);
        else
          File.Move(temp, target);
      }
      catch (Exception ex) {
        Output.Current.Add("Failed to save settings", ex.Message);

        try {
          if (File.Exists(temp))
            File.Delete(temp);
        }
        catch { }
      }
    }

    private static void Load() {
      if (File.Exists(AppInfo.SettingFileName)) {
        try {
          using (StreamReader reader = File.OpenText(AppInfo.SettingFileName)) {

            _current = (GlobalSettings)Serializer.Value.Deserialize(reader);

            if (_current.Options == null)
              _current.Options = new Options();

            Options o = _current.Options;
            o.IncludeSchemas = o.IncludeSchemas ?? new List<string>();
            o.ExcludeSchemas = o.ExcludeSchemas ?? new List<string>();
            o.IncludeObject = o.IncludeObject ?? new List<string>();
            o.ExcludeObject = o.ExcludeObject ?? new List<string>();

            _current.Hosts.RemoveAll(_ => _.Server == null);
            _current.Hosts.ForEach(s => {
              s.IsUserConnection = true;
              if (s.AuthType == AuthTypes.Sql && !string.IsNullOrEmpty(s.Password)) {
                s.Password = AES.Decrypt(s.Password);
              }
            });

          }
        }
        catch {
          Output.Current.Add("Failed to load settings");
        }
      }

      RegistryView registryView = Environment.Is64BitOperatingSystem ? RegistryView.Registry64 : RegistryView.Registry32;
      using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, registryView)) {
        RegistryKey instanceKey = null;
        try {
          instanceKey = hklm.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL", false);
        }
        catch {
          Output.Current.Add("Failed to read registry");
        }
        
        if (instanceKey != null) {
          foreach (string instanceName in instanceKey.GetValueNames()) {
            string host = (instanceName == "MSSQLSERVER") ? Environment.MachineName : $"{Environment.MachineName}\\{instanceName}";
            if (!_current.Hosts.Exists(_ => string.Equals(_.Server, host, StringComparison.CurrentCultureIgnoreCase))) {
              _current.Hosts.Add(new Host() { Server = host });
            }
          }
        }
      }

      if (_current.Hosts.Count == 0) {
        _current.Hosts.Add(new Host() { Server = Environment.MachineName });
      }
    }

  }

}