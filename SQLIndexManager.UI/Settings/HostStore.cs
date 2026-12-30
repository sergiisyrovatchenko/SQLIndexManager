using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SQLIndexManager {

  // The recent servers, a line each: server, authentication with options ("Sql;encrypt"), login, password, databases
  public static class HostStore {

    private const string Key = "connections.recent";

    public static List<RecentHost> Load(UserSettings settings) =>
      settings.Get(Key).Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(Parse).Where(_ => _ != null).ToList();

    public static void Save(UserSettings settings, IEnumerable<RecentHost> hosts) =>
      settings.Set(Key, string.Join("\n", hosts.Select(Format)));

    private static string Format(RecentHost host) {
      string[] options = {
                host.AuthType.ToString(),
                host.Encrypt ? "encrypt" : null,
                host.TrustCertificate ? null : "notrust",
                host.MultiSubnet ? "multisubnet" : null,
                host.ReadOnlyIntent ? "readonly" : null,
                host.ConnectTimeout == null ? null : $"connect={host.ConnectTimeout}",
                host.CommandTimeout == null ? null : $"command={host.CommandTimeout}",
                Stamp("at", host.ConnectedUtc),
                Stamp("explored", host.ExploredUtc)
            };
      string[] fields = {
                host.Server,
                string.Join(";", options.Where(_ => _ != null)),
                host.UsesLogin ? host.User : null,
                host.UsesLogin && host.RememberPassword ? host.ProtectedPassword : null
            };

      return string.Join("\t", fields.Concat(host.Databases ?? new List<string>()).Select(_ => Uri.EscapeDataString(_ ?? string.Empty)));
    }

    private const string StampFormat = "yyyyMMddHHmmss";

    private static string Stamp(string name, DateTime? utc) => utc == null ? null : $"{name}={utc.Value.ToString(StampFormat, CultureInfo.InvariantCulture)}";

    private static RecentHost Parse(string line) {
      string[] fields = line.Split('\t').Select(Uri.UnescapeDataString).ToArray();
      if (fields.Length < 4 || fields[0].Length == 0) return null;

      string[] options = fields[1].Split(';');
      int? Seconds(string name) {
        string option = options.FirstOrDefault(_ => _.StartsWith(name + "="));
        return option != null && int.TryParse(option.Substring(name.Length + 1), out int seconds) && seconds >= 0 ? seconds : (int?)null;
      }

      DateTime? When(string name) =>
        DateTime.TryParseExact(options.FirstOrDefault(_ => _.StartsWith(name + "="))?.Substring(name.Length + 1), StampFormat, CultureInfo.InvariantCulture,
                               DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime at) ? at : (DateTime?)null;

      return new RecentHost {
        Server = fields[0],
        AuthType = Enum.TryParse(options[0], out AuthTypes auth) ? auth : AuthTypes.Windows,
        User = fields[2],
        ProtectedPassword = fields[3],
        RememberPassword = fields[3].Length > 0,
        Encrypt = options.Contains("encrypt"),
        TrustCertificate = !options.Contains("notrust"),
        MultiSubnet = options.Contains("multisubnet"),
        ReadOnlyIntent = options.Contains("readonly"),
        ConnectTimeout = Seconds("connect"),
        CommandTimeout = Seconds("command"),
        ConnectedUtc = When("at"),
        ExploredUtc = When("explored"),
        Databases = fields.Skip(4).Where(_ => _.Length > 0).ToList(),
        IsUserConnection = true
      };
    }

  }

}
