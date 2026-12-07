using System;
using System.IO;
using System.Threading;
using DevExpress.XtraBars;

namespace SQLIndexManager {

  public class Output {

    private static readonly Lazy<Output> _log = new Lazy<Output>(() => new Output(), LazyThreadSafetyMode.ExecutionAndPublication);

    private readonly object _sync = new object();
    private StreamWriter _writer;

    private BarStaticItem _control;
    private System.Windows.Forms.Timer _timer;
    private string _pendingCaption;

    private const int CaptionInterval = 100;

    public static Output Current => _log.Value;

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

      if (_timer == null) {
        _timer = new System.Windows.Forms.Timer { Interval = CaptionInterval };
        _timer.Tick += ShowPendingCaption;
        _timer.Start();
      }
    }

    private void ShowPendingCaption(object sender, EventArgs e) {
      string caption = Interlocked.Exchange(ref _pendingCaption, null);
      if (caption == null || _control == null) return;

      try {
        _control.Caption = caption;
      }
      catch { }
    }

    public void AddCaption(string message) {
      if (_control != null)
        Volatile.Write(ref _pendingCaption, message);
    }

    public void Add(string message, string message2 = null, long? elapsedMilliseconds = null) {
      DateTime now = DateTime.Now;
      string msg = message;

      if (elapsedMilliseconds >= 0) {
        DateTime duration = (new DateTime(0)).AddMilliseconds((double) elapsedMilliseconds);
        msg = $"Elapsed time: {duration:HH:mm:ss:fff}. {message}";
      }

      AddCaption(msg);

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
