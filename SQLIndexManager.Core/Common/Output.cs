using System;

namespace SQLIndexManager {

  public sealed class LogEntry {
    public DateTime Time;
    public string Server;
    public string Message;
    public string Details;
  }

  public static class Output {

    private static volatile string _caption = string.Empty;

    public static event Action<LogEntry> Written;

    public static string Caption => _caption;

    public static void AddCaption(string message) {
      Job job = Job.Current;
      if (job != null)
        job.Caption = message;
      else
        _caption = message;
    }

    public static void Add(string message, string details = null, long? elapsedMilliseconds = null, string server = null) {
      if (elapsedMilliseconds >= 0)
        message = $"Elapsed time: {new DateTime(0).AddMilliseconds(elapsedMilliseconds.Value):HH:mm:ss:fff}. {message}";

      AddCaption(message);
      Log(message, details, server);
    }

    public static void Log(string message, string details, string server) =>
      Written?.Invoke(new LogEntry { Time = DateTime.Now, Server = server ?? Job.Current?.Host.Server, Message = message, Details = details });

  }

}
