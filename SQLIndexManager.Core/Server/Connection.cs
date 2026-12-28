using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace SQLIndexManager {

  public static class Connection {

    // Tells the sessions of this process from those of others
    internal static readonly string ApplicationName = GetApplicationName();

    private static string GetApplicationName() {
      using (Process process = Process.GetCurrentProcess())
        return $"{process.ProcessName}-{process.Id}";
    }

    internal static string GetConnectionString(Host host, string database) {

      SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder() {
        ApplicationName = Job.Current?.ApplicationName ?? ApplicationName,
        Pooling = false, // A job keeps its connections to its end: a pool would only leave sessions on the server after it
        ConnectTimeout = host.ConnectTimeout ?? Options.Current.ConnectionTimeout,
        DataSource = host.Server,
        InitialCatalog = database ?? "master",
        Encrypt = host.Encrypt,
        TrustServerCertificate = host.TrustCertificate,
        MultiSubnetFailover = host.MultiSubnet,
        ApplicationIntent = host.ReadOnlyIntent ? ApplicationIntent.ReadOnly : ApplicationIntent.ReadWrite
      };

      switch (host.AuthType) {
        case AuthTypes.Windows:
          builder.IntegratedSecurity = true;
          break;

        case AuthTypes.EntraPassword:
          SetEntra(builder, false);
          break;

        case AuthTypes.EntraIntegrated:
          SetEntra(builder, true);
          break;
      }

      if (host.UsesLogin) {
        builder.UserID = host.User;
        builder.Password = host.Password ?? string.Empty;
      }

      return builder.ConnectionString;
    }

    // PowerShell 7 has a driver without Entra: a method that names it fails there as a whole, so only this one does
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void SetEntra(SqlConnectionStringBuilder builder, bool isIntegrated) =>
      builder.Authentication = isIntegrated ? SqlAuthenticationMethod.ActiveDirectoryIntegrated : SqlAuthenticationMethod.ActiveDirectoryPassword;

    // Asks the server what it is, unless it is known
    public static void Describe(Host host) {
      if (host.ServerInfo != null) return;

      using (SqlConnection connection = Create(host)) {
        connection.OpenAsync(Job.StopToken).GetAwaiter().GetResult();
        ServerInfo info = QueryEngine.GetServerInfo(connection);
        if (info.MajorVersion < ServerVersion.Sql2008)
          throw new NotSupportedException(ServerInfo.NotSupported);
        host.ServerInfo = info;
      }
    }

    public static SqlConnection Create(Host host, string database = null) => new SqlConnection(GetConnectionString(host, database));

  }
  
}
