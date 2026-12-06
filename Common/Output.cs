using System;
using System.IO;
using DevExpress.XtraBars;

namespace SQLIndexManager {

  public class Output {

    private static Output _log;
    private BarStaticItem _control;
    private readonly object _sync = new object();
    private StreamWriter _writer;

    public static Output Current => _log ?? (_log = new Output());

    private Output() {
      if (File.Exists(AppInfo.LogFileName)) {
        try {
          File.Delete(AppInfo.LogFileName);
        }
        catch { }
      }
    }

    public void SetOutputControl(BarStaticItem control) {
      _control = control;
    }

    public void AddCaption(string message) {
      try {
        _control.Caption = message;
      }
      catch { }
    }

    public void Add(string message, string message2 = null, long? elapsedMilliseconds = null) {
      DateTime now = DateTime.Now;
      string msg = message;

      if (elapsedMilliseconds >= 0) {
        DateTime duration = (new DateTime(0)).AddMilliseconds((double) elapsedMilliseconds);
        msg = $"Elapsed time: {duration:HH:mm:ss:fff}. {message}";
      }

      try {
        if (_control != null) {
          _control.Caption = msg;
        }

        lock (_sync) {
          try {
            StreamWriter writer = GetWriter();
            writer.WriteLine($"{now:HH:mm:ss.fff} - {msg}");
            if (!string.IsNullOrEmpty(message2))
              writer.WriteLine(message2);
          }
          catch {
            CloseWriter();
          }
        }
      }
      catch { }
    }

    private StreamWriter GetWriter() {
      if (_writer == null) {
        FileStream stream = new FileStream(AppInfo.LogFileName, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
        _writer = new StreamWriter(stream) { AutoFlush = true };
      }

      return _writer;
    }

    private void CloseWriter() {
      try {
        _writer?.Dispose();
      }
      catch { }

      _writer = null;
    }

  }

}