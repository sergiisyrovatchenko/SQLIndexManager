using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace SQLIndexManager {

  // Scans and fixes with its own settings and connections, so several jobs can run side by side
  // An example for PowerShell: SQLIndexManager.Maintenance.ps1
  public sealed class Job {

    private static readonly AsyncLocal<Job> _current = new AsyncLocal<Job>();

    // The job whose work this thread does; null outside of one (the UI thread)
    public static Job Current => _current.Value;

    // The job of this thread was asked to stop
    internal static bool IsStopRequested => Current?.IsStopping == true;
    internal static CancellationToken StopToken => Current?._stop.Token ?? CancellationToken.None;

    // How long the server has to stop a command by itself before its session is killed
    private static readonly TimeSpan KillAfter = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan StopInterval = TimeSpan.FromMilliseconds(500);

    // Its sessions on the server have a name of their own: one that is to be killed is never of another job, whatever its id
    private static int _count;
    internal string ApplicationName { get; } = $"{Connection.ApplicationName}-{Interlocked.Increment(ref _count)}";

    private readonly CancellationTokenSource _stop = new CancellationTokenSource();
    private readonly ConcurrentDictionary<SqlCommand, bool> _commands = new ConcurrentDictionary<SqlCommand, bool>();
    private volatile ConnectionList _connections;
    private volatile Task _work = Task.CompletedTask;
    private volatile string _caption = string.Empty;
    private volatile Stopwatch _operation = Stopwatch.StartNew();
    private volatile SessionState _session;
    private volatile LogEntry _note;
    private volatile ProgressStatus _status = new ProgressStatus();

    public Host Host { get; }
    public Options Options { get; }

    // What it does right now, for the status bar and the Overview
    public string Caption {
      get => _caption;
      set => _caption = value ?? string.Empty;
    }

    // How far its Scan or Fix is, the last one begun. A database that could not be read is told only here (Errors) and in
    // the log
    public ProgressStatus Status => _status;

    // The index it is at or was at last, null while the list of a database is read, and for how long it has been doing that
    public Index Index { get; private set; }
    public TimeSpan OperationTime => _operation.Elapsed;

    internal void Begin(Index index) {
      Index = index;
      _operation = Stopwatch.StartNew();
    }

    public bool IsStopping => _stop.IsCancellationRequested;

    // It holds back: another job works with the table (BusyTables), or its index lets those it blocked go first (GiveWay)
    public bool IsWaiting { get; internal set; }

    // The session its commands run in, and what the server says of it while one runs, looked at every few seconds
    // (SessionMonitor); null: not known yet
    public short? SessionId => _connections?.CurrentSession;
    public SessionState Session => IsRunningCommand ? _session : null;

    // A command of a fix is cancelled when somebody has waited for it longer than BlockingLimit, but only within GiveWayWithin of
    // its start: later there is too much to roll back. Looked at every few seconds (SessionMonitor), so it may take a little more
    internal static TimeSpan BlockingLimit = TimeSpan.FromSeconds(10);
    internal static TimeSpan GiveWayWithin = TimeSpan.FromSeconds(30);

    private volatile bool _givesWay;
    private volatile SessionState _gaveWay;

    // Does the work so. gaveWay: to whom, when it was cancelled; null: it was not
    internal T GiveWay<T>(Func<T> work, out SessionState gaveWay) {
      _gaveWay = null;
      _givesWay = true;
      try {
        return work();
      }
      finally {
        _givesWay = false;
        gaveWay = _gaveWay;
      }
    }

    // On the thread of the monitor. command: the one that ran when the server was asked. A block is logged when the command ends
    // (Watch), on the thread of the job: a script listens on no other
    internal void Tell(SessionState session, SqlCommand command = null) {
      _session = session;
      if (session?.BlockText is string block)
        Tell($"Session {session.SessionId}: {block}", session.ToScript());

      if (_givesWay && session?.Blocks > 0 && session.BlockedWaits >= BlockingLimit && OperationTime <= GiveWayWithin && command != null && _commands.ContainsKey(command)) {
        _gaveWay = session;
        Cancel(command);
      }
    }

    internal void Tell(string message, string details) => _note = new LogEntry { Message = message, Details = details };

    // What it runs on the server right now; null: nothing
    public string CommandText => Command?.CommandText;
    internal SqlCommand Command => _commands.Keys.FirstOrDefault();

    internal string Database => _connections?.CurrentDatabase;
    internal bool IsRunningCommand => !_commands.IsEmpty;

    // json: { "Server": "SQL01", "Databases": [ "Sales" ], "Options": { "Online": true } }, named as in Host and Options, the
    // default for those not told. The password is as it is: whoever keeps the settings takes care of it
    public Job(string json) {
      Host = new Host();
      Options = new Options();

      List<XElement> settings = Json.Parse(json).Elements().ToList();
      XElement options = settings.Find(_ => string.Equals(_.Name.LocalName, nameof(Options), StringComparison.OrdinalIgnoreCase));
      settings.Remove(options);

      Json.Fill(Host, settings);
      if (options != null)
        Json.Fill(Options, options.Elements());
    }

    public Job(Host host, Options options) : this(ToJson(host, options)) { }

    public static string ToJson(Host host, Options options) => Json.Write(writer => {
      Json.Write(writer, host, typeof(Host));
      Write(writer, options);
    });

    // Without the server: to be put into a command, SQLIndexManager.Maintenance.ps1 -Server ... -Database ... -Json '...'
    public static string ToJson(Options options) => Json.Write(writer => Write(writer, options));

    private static void Write(XmlDictionaryWriter writer, Options options) {
      writer.WriteStartElement(nameof(Options));
      writer.WriteAttributeString("type", "object");
      Json.Write(writer, options, typeof(Options));
      writer.WriteEndElement();
    }

    #region From a script

    // The indexes found, the most important first, each with what is proposed for it (FixType, SKIP: nothing; may be changed)
    public Index[] Scan() => DoHere(DoScan);

    // Does it; what came of it is in every index (Progress, Error, the new sizes)
    public void Fix(params Index[] indexes) => DoHere(connections => DoFix(connections, indexes));

    // The same on a thread of the pool: the script goes on, may look at Caption, Status and Session and call Stop. A script
    // block does not run on that thread, so none may listen to Output.Written meanwhile
    public Task<Index[]> ScanAsync() => Run(DoScan);

    public Task FixAsync(params Index[] indexes) => Run(connections => DoFix(connections, indexes));

    // The same as T-SQL, nothing is done
    public string GetScript(params Index[] indexes) => DoHere(connections => {
      Connection.Describe(Host);
      return FixScript.Of(Chosen(indexes), Host.ServerInfo);
    });

    // A filter of PowerShell that finds nothing gives null, not an empty array
    private static List<Index> Chosen(Index[] indexes) => (indexes ?? new Index[0]).Where(_ => _ != null && _.FixType != IndexOp.SKIP).ToList();

    private Index[] DoScan(ConnectionList connections) {
      if (Host.Databases.Count == 0)
        throw new ArgumentException("Databases are not told");

      List<Index> scanned = new List<Index>();
      IndexScanner.Scan(Host, connections, scanned, _status = new ProgressStatus { Databases = Host.Databases.Count });
      return IndexRules.FindFragmented(scanned).ToArray();
    }

    private int DoFix(ConnectionList connections, Index[] indexes) {
      List<Index> chosen = Chosen(indexes);
      IndexFixer.Fix(Host, connections, chosen, _status = new ProgressStatus());
      return chosen.Count;
    }

    // On the thread of the script: its handler of Output.Written runs on no other. Stop, called from another one, waits for it
    private T DoHere<T>(Func<ConnectionList, T> work) {
      TaskCompletionSource<bool> ended = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
      _work = ended.Task;
      try {
        return Do(work);
      }
      finally {
        ended.SetResult(true);
      }
    }

    #endregion

    // Does the work on a thread of the pool. One at a time: Stop waits for the last one begun
    public Task<T> Run<T>(Func<ConnectionList, T> work) {
      Task<T> task = Task.Run(() => Do(work));
      _work = task;
      return task;
    }

    // On this thread
    private T Do<T>(Func<ConnectionList, T> work) {
      if (string.IsNullOrEmpty(Host.Server))
        throw new ArgumentException("Server is not told");

      Job outer = _current.Value;
      _current.Value = this;
      try {
        using (_connections = new ConnectionList(Host))
          return Options.Use(Options, () => work(_connections));
      }
      finally {
        SessionMonitor.End(this);
        _current.Value = outer;
      }
    }

    // The command can be stopped while it lives
    public void Watch(SqlCommand command) {
      _commands[command] = true;
      command.Disposed += (s, e) => {
        _commands.TryRemove(command, out _);
        _session = null; // Said of that command
        LogEntry note = _note;
        _note = null;
        if (note != null)
          Output.Log(note.Message, note.Details, Host.Server);
      };
    }

    // Cancels the running command, then kills its session (sysadmin only), and returns when the work has ended
    // patience: how long the command may still end by itself
    public async Task Stop(TimeSpan patience = default(TimeSpan)) {
      _stop.Cancel();
      if (patience > TimeSpan.Zero)
        await Task.WhenAny(_work, Task.Delay(patience)).ConfigureAwait(false);

      DateTime killAt = DateTime.UtcNow + KillAfter;
      while (!_work.IsCompleted) {
        bool kill = DateTime.UtcNow >= killAt;
        if (kill)
          killAt = DateTime.MaxValue;

        await Task.WhenAny(_work, Task.Run(() => StopCommands(kill))).ConfigureAwait(false);
        await Task.WhenAny(_work, Task.Delay(StopInterval)).ConfigureAwait(false);
      }
    }

    private static void Cancel(SqlCommand command) {
      try {
        command.Cancel();
      }
      catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException) { } // It has just ended
    }

    private void StopCommands(bool kill) {
      foreach (SqlCommand command in _commands.Keys)
        Cancel(command);

      ConnectionList connections = _connections;
      if (kill && connections != null)
        QueryEngine.KillActiveSessions(Host, connections, ApplicationName);
    }

  }

}
