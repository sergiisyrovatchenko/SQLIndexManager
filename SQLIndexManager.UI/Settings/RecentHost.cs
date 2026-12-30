using System;
using System.Security.Cryptography;
using System.Text;

namespace SQLIndexManager {

  public sealed class RecentHost : Host {

    // Connected to by the user, not only found on this computer
    public bool IsUserConnection { get; set; }

    // Saved with the server only when asked for; without it the password lives as long as the application
    public bool RememberPassword { get; set; }

    // Seconds; null: the one of the options
    public int? CommandTimeout { get; set; }

    // When it was connected to last, for the list of the recent connections
    public DateTime? ConnectedUtc { get; set; }
    public DateTime? ExploredUtc { get; set; }

    // Its own for a tab: what is chosen there is not another tab's. The list of databases is replaced, never changed
    public RecentHost Clone() => (RecentHost)MemberwiseClone();

    private string _protectedPassword;
    private string _protectedOf; // The password it was made of

    // The password encrypted for the Windows user (DPAPI), as the settings keep it. One of another user or computer reads
    // as no password, but is kept until a new one is typed
    public string ProtectedPassword {
      get {
        if (_protectedPassword == null || _protectedOf != Password) {
          _protectedPassword = Protect(Password);
          _protectedOf = Password;
        }
        return _protectedPassword;
      }
      set {
        Password = _protectedOf = Unprotect(value);
        _protectedPassword = value;
      }
    }

    private static string Protect(string password) {
      if (string.IsNullOrEmpty(password)) return string.Empty;

      try {
        return Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(password), null, DataProtectionScope.CurrentUser));
      }
      catch (CryptographicException ex) {
        Output.Add("Failed to encrypt password", ex.Message);
        return string.Empty;
      }
    }

    private static string Unprotect(string value) {
      if (string.IsNullOrEmpty(value)) return null;

      try {
        return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(value), null, DataProtectionScope.CurrentUser));
      }
      catch (Exception ex) when (ex is CryptographicException || ex is FormatException) {
        Output.Add("Failed to decrypt password", ex.Message);
        return null;
      }
    }

  }

}
