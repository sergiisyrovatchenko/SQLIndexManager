using System;
using System.Collections.Generic;

namespace SQLIndexManager {

  // The server to work with and how it is signed in to
  public class Host {

    public string Server { get; set; }
    public AuthTypes AuthType { get; set; } = AuthTypes.Windows;
    public string User { get; set; }
    public string Password { get; set; }
    public List<string> Databases { get; set; } = new List<string>();

    public bool Encrypt { get; set; }
    public bool TrustCertificate { get; set; } = true;
    public bool MultiSubnet { get; set; }
    public bool ReadOnlyIntent { get; set; }

    public int? ConnectTimeout { get; set; }

    // Known once connected to
    public ServerInfo ServerInfo { get; set; }

    // Its own name: one server may be connected to by several
    internal string RealName => ServerInfo?.ServerName ?? Server;

    public bool UsesLogin => AuthType == AuthTypes.Sql || AuthType == AuthTypes.EntraPassword;

    // How it is listed: the server and who signs in
    public string Caption => $"{Server} ({Who})";

    public string Who => AuthType == AuthTypes.Windows ? WindowsUser : AuthType == AuthTypes.EntraIntegrated ? "Entra integrated" : User;

    public static string WindowsUser => $"{Environment.UserDomainName}\\{Environment.UserName}";

    // The same server signed in to in the same way
    public bool SameAs(Host other) => IsServer(other.Server)
                                   && AuthType == other.AuthType
                                   && (!UsesLogin || string.Equals(User, other.User, StringComparison.OrdinalIgnoreCase));

    public bool IsServer(string server) => string.Equals(Server, server, StringComparison.CurrentCultureIgnoreCase);

  }

}
