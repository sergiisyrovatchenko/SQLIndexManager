using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;

namespace SQLIndexManager {

  // The server or a database in use is gone: not an error of the indexes, the work may go on later
  public sealed class ConnectionLostException : Exception {
    internal ConnectionLostException(SqlConnection connection, SqlException error) : base($"The connection to {connection.DataSource} is lost", error) { }
  }

  public sealed class ConnectionList : IDisposable {

    private const int Retries = 3;
    private const int CannotOpenDatabase = 4060;

    private readonly Dictionary<string, SqlConnection> _databases = new Dictionary<string, SqlConnection>();
    private readonly ConcurrentDictionary<string, short> _sessions = new ConcurrentDictionary<string, short>();
    private readonly HashSet<string> _opened = new HashSet<string>(); // At least once

    // Session ids of the open connections, read by Stop from another thread
    public ICollection<short> SessionIds => _sessions.Values;

    // Those the work goes on in: of the last Get
    public string CurrentDatabase => _current;
    public short? CurrentSession => _current is string database && _sessions.TryGetValue(database, out short session) ? session : (short?)null;

    private volatile string _current;

    public ConnectionList(Host host) {
      foreach(string database in host.Databases) {
        SqlConnection connection = Connection.Create(host, database);
        // The id of a closed session may soon be of another one
        connection.StateChange += (sender, e) => {
          if (e.CurrentState != ConnectionState.Open)
            _sessions.TryRemove(database, out _);
        };
        _databases.Add(database, connection);
      }
    }

    // An open connection to the database; null: it is not available or the job is stopped
    public SqlConnection Get(string database) {
      if (!_databases.TryGetValue(database, out SqlConnection connection))
        return null;

      _current = database;

      for (int i = connection.State == ConnectionState.Open ? 0 : 1; ; i++) { // 0: that it is broken is only found out
        try {
          if (connection.State != ConnectionState.Open)
            connection.OpenAsync(Job.StopToken).GetAwaiter().GetResult(); // Open would wait for a silent server to its timeout

          // Every time: after a break the driver connects again by itself and does not tell that the session is another one
          _sessions[database] = QueryEngine.GetSessionId(connection);
          _opened.Add(database);
          return connection;
        }
        catch (OperationCanceledException) {
          return null;
        }
        catch (SqlException ex) {
          Output.Add($"Open connection: {database}", ex.Message);
          connection.Close();

          if (Job.IsStopRequested)
            return null;

          if (i == Retries || ex.Number == CannotOpenDatabase) {
            if (_opened.Contains(database) || ex.Class >= 20 || ex.Number == -2) // The network, a timeout
              throw new ConnectionLostException(connection, ex);

            _databases.Remove(database);
            connection.Dispose();
            return null;
          }

          if (ex.Number == 40615 || ex.Number == 18456)
            Job.StopToken.WaitHandle.WaitOne(2000);
        }
      }
    }

    public void Dispose() {
      foreach (SqlConnection connection in _databases.Values)
        connection.Dispose();
    }

  }

}
