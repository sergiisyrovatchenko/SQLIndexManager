using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;

namespace SQLIndexManager {

  public sealed class ConnectionList : IDisposable {

    bool _disposed;
    readonly IDictionary<string, SqlConnection> _databases = new Dictionary<string, SqlConnection>();
    readonly ConcurrentDictionary<string, short> _sessions = new ConcurrentDictionary<string, short>();

    public ICollection<short> SessionIds => _sessions.Values;

    public ConnectionList(Host host) {
      foreach(string database in host.Databases) {
        SqlConnection connection = Connection.Create(host, database);
        connection.StateChange += (sender, e) => {
          if (e.CurrentState != ConnectionState.Open)
            _sessions.TryRemove(database, out _);
        };
        _databases.Add(database, connection);
      }
    }

    public SqlConnection Get(string database) {
      if (_disposed)
        throw new ObjectDisposedException(nameof(ConnectionList));

      if (!_databases.TryGetValue(database, out SqlConnection connection))
        return null;

      if (connection.State.HasFlag(ConnectionState.Broken))
        connection.Close();

      if (!connection.State.HasFlag(ConnectionState.Open)) {
        short retries = 0;
        while (true) {
          try {
            connection.Open();
            break;
          }
          catch (SqlException ex) {
            retries++;
            Output.Current.Add($"Open connection: {database}", ex.Message);

            if (retries > 2 || ex.Number == 4060) {
              _databases.Remove(database);
              connection.Dispose();
              return null;
            }

            if (ex.Number == 40615 || ex.Number == 18456) {
              Thread.Sleep(2000);
            }
          }
        }

        try {
          _sessions[database] = QueryEngine.GetSessionId(connection);
        }
        catch (SqlException) { }
      }

      return connection;
    }

    public void Dispose() {
      if (_disposed)
        return;

      foreach (SqlConnection connection in _databases.Values) {
        try {
          connection?.Dispose();
        }
        catch { }
      }

      _databases.Clear();
      _disposed = true;
    }

  }

}
