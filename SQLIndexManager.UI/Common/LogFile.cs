using System;
using System.IO;
using System.Linq;

namespace SQLIndexManager {

  public static class LogFile {

    private static readonly object _sync = new object();
    private static StreamWriter _writer;

    private const int Kept = 3; // With the one of this start

    public static string FileName { get; private set; }

    public static void Start() {
      FileName = Prepare(AppInfo.DataFolder, DateTime.Now);
      Output.Written += Write;
    }

    // The name of a new log; the old ones are deleted, but for the last of them and those of instances that still run
    internal static string Prepare(string folder, DateTime now) {
      try {
        foreach (FileInfo old in new DirectoryInfo(folder).GetFiles($"{AppInfo.LogName}*.log").OrderByDescending(_ => _.LastWriteTimeUtc).Skip(Kept - 1)) {
          try {
            old.Delete();
          }
          catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { } // It is being written
        }
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }

      string name = Path.Combine(folder, $"{AppInfo.LogName}.{now:yyyy-MM-dd_HH-mm-ss}");
      return File.Exists($"{name}.log") ? $"{name}_{Guid.NewGuid():N}.log" : $"{name}.log"; // Two started within a second
    }

    // What did not get to the disk is lost: writing it out fails again
    private static void Close() {
      StreamWriter writer = _writer;
      _writer = null;
      try {
        writer?.Dispose();
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
    }

    private static void Write(LogEntry entry) {
      lock (_sync) {
        try {
          if (_writer == null)
            _writer = new StreamWriter(new FileStream(FileName, FileMode.Append, FileAccess.Write, FileShare.Read)) { AutoFlush = true };

          _writer.WriteLine($"{entry.Time:HH:mm:ss.fff} - {(entry.Server == null ? null : $"[{entry.Server}] ")}{entry.Message}");
          if (!string.IsNullOrEmpty(entry.Details))
            _writer.WriteLine(entry.Details);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) {
          Close(); // Opened again with the next message
        }
      }
    }

  }

}
