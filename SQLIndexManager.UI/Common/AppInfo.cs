using System;
using System.IO;
using System.Reflection;

namespace SQLIndexManager {

  public static class AppInfo {

    private static readonly Assembly App = typeof(AppInfo).Assembly;

    public static string Title => App.GetCustomAttribute<AssemblyTitleAttribute>().Title;
    public static string Copyright => App.GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;
    public static string Version => App.GetName().Version.ToString(3);
    private const string Name = "SQLIndexManager.UI";
    private static string ExePath => Path.GetDirectoryName(App.Location);

    // For settings, logs and the JIT profile: the folder of the exe, or %LOCALAPPDATA%\SQLIndexManager when it is read-only
    public static readonly string DataFolder = ChooseDataFolder();

    public static readonly string SettingFileName = Path.Combine(DataFolder, $"{Name}.settings");
    public const string LogName = Name; // The time of the start and .log follow (LogFile)
    public const string JitProfileName = Name + ".profile";

    private static string ChooseDataFolder() {
      if (CanWrite(ExePath)) return ExePath;

      string local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SQLIndexManager");
      try {
        Directory.CreateDirectory(local);
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { } // The log is in there too: nowhere to say it
      return local;
    }

    private static bool CanWrite(string folder) {
      try {
        using (new FileStream(Path.Combine(folder, $"{Guid.NewGuid():N}.tmp"), FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose)) { }
        return true;
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) {
        return false;
      }
    }

  }

}
