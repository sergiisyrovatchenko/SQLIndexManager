using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;

namespace SQLIndexManager {

  // Finds who blocks the sessions of the jobs and whom they block, the answer is in Job.Session
  // One thread per server and login asks about all of its jobs every few seconds
  internal sealed class SessionMonitor {

    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(3);
    private const int MaxFailures = 3; // Then it is given up: mostly there is no permission to see the other sessions

    private static readonly Dictionary<string, SessionMonitor> Monitors = new Dictionary<string, SessionMonitor>(StringComparer.OrdinalIgnoreCase);

    private readonly string _key;
    private readonly Host _host;
    private readonly HashSet<Job> _jobs = new HashSet<Job>(); // Under the lock of Monitors
    private readonly Dictionary<string, SqlConnection> _connections = new Dictionary<string, SqlConnection>();
    private int _failures;

    private SessionMonitor(string key, Host host) {
      _key = key;
      _host = host;
    }

    // The job of this thread works with the server, which is described already; until End
    public static void Begin(Host host) {
      if (Job.Current == null) return;

      lock (Monitors) {
        string key = $"{host.RealName}\n{host.AuthType} {host.Who}";
        if (!Monitors.TryGetValue(key, out SessionMonitor monitor)) {
          Monitors[key] = monitor = new SessionMonitor(key, host);
          // Without the context of this thread, or its commands would be taken for those of the job
          using (ExecutionContext.SuppressFlow())
            new Thread(monitor.Run) { IsBackground = true, Name = $"Sessions of {host.Server}" }.Start();
        }
        monitor._jobs.Add(Job.Current);
      }
    }

    public static void End(Job job) {
      lock (Monitors) {
        foreach (SessionMonitor monitor in Monitors.Values)
          monitor._jobs.Remove(job);
        Monitor.PulseAll(Monitors);
      }
    }

    private void Run() {
      Options options = new Options { ConnectionTimeout = 5, CommandTimeout = 5 };
      try {
        while (WaitForNext() is Job[] jobs) {
          if (_failures < MaxFailures)
            Options.Use(options, () => Look(jobs));
        }
      }
      finally {
        CloseConnections();
      }
    }

    // The jobs to ask about, when it is time; null: none is left and the thread ends
    private Job[] WaitForNext() {
      DateTime next = DateTime.UtcNow + Interval;
      lock (Monitors) {
        while (_jobs.Count > 0) {
          TimeSpan left = next - DateTime.UtcNow;
          if (left <= TimeSpan.Zero) return _jobs.ToArray();
          Monitor.Wait(Monitors, left);
        }
        Monitors.Remove(_key);
        return null;
      }
    }

    private void Look(Job[] jobs) {
      try {
        // Azure shows only the sessions of the database one is connected to
        foreach (var database in jobs.Where(_ => _.IsRunningCommand && _.SessionId != null).GroupBy(_ => _host.ServerInfo.IsAzure ? _.Database : "master")) {
          Dictionary<Job, short> sessions = database.ToDictionary(_ => _, _ => _.SessionId ?? 0); // 0: it has just been closed
          Dictionary<Job, SqlCommand> commands = database.ToDictionary(_ => _, _ => _.Command); // What is told is of these
          List<SessionState> states = QueryEngine.GetSessions(ConnectionTo(database.Key), sessions.Values);
          foreach (KeyValuePair<Job, short> job in sessions)
            job.Key.Tell(states.Find(_ => _.SessionId == job.Value), commands[job.Key]);
        }
        _failures = 0;
      }
      catch (Exception ex) { // An error here must not end the application
        CloseConnections();
        if (++_failures == MaxFailures)
          jobs[0].Tell("Blocked sessions are not watched", ex.Message);
      }
    }

    private SqlConnection ConnectionTo(string database) {
      if (!_connections.TryGetValue(database, out SqlConnection connection)) {
        _connections[database] = connection = Connection.Create(_host, database);
        connection.Open();
      }
      return connection;
    }

    private void CloseConnections() {
      foreach (SqlConnection connection in _connections.Values)
        connection.Dispose();
      _connections.Clear();
    }

  }

}
