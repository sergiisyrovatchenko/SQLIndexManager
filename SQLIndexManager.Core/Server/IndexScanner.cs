using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.ExceptionServices;

namespace SQLIndexManager {

  // Reads the indexes database by database: the small ones at once with their fragmentation, that of the big ones one by one
  public static class IndexScanner {

    private const int Retries = 3;
    private const int ReportInterval = 150;

    // A database that fails is skipped and counted in ps.Errors, its error is thrown only when nothing was read at all chosen
    public static void Scan(Host host, ConnectionList connections, List<Index> scanned, ProgressStatus ps, IProgress<ProgressStatus> progress = null, IReadOnlyCollection<IndexKey> chosen = null) {
      Connection.Describe(host);
      SessionMonitor.Begin(host);
      SqlException error = null;

      foreach (string database in host.Databases) {
        if (Job.IsStopRequested) return;

        ps.Database = database;
        Report(ps, new List<Index>(), progress);

        try {
          if (connections.Get(database) is SqlConnection connection) {
            List<Index> indexes = Describe(connections, connection, database, host.ServerInfo, chosen?.Where(_ => _.DatabaseName == database).ToList());
            scanned.AddRange(indexes); // The server may be lost before the last of them has its fragmentation
            ReadFragmentation(connections, database, indexes, ps, progress);
            Report(ps, indexes, progress);
          }
          else if (!Job.IsStopRequested)
            ps.Errors++; // Left out, and said so
        }
        catch (SqlException ex) {
          if (Job.IsStopRequested) return;

          ps.Errors++;
          Output.Add($"Failed: {database}", ex.Message);
          error = ex;
        }

        ps.DatabasesDone++;
      }

      if (error != null && scanned.Count == 0)
        ExceptionDispatchInfo.Capture(error).Throw();
    }

    // The figures are of the indexes whose fragmentation is known
    private static void Report(ProgressStatus ps, List<Index> indexes, IProgress<ProgressStatus> progress) {
      List<Index> described = indexes.FindAll(_ => _.Fragmentation != null);
      ps.IndexesTotal = indexes.Count;
      ps.Indexes = described.Count;
      ps.IndexesSize = described.Sum(_ => _.PagesCount);
      ps.UnusedSpace = described.Sum(_ => _.UnusedPagesCount);
      progress?.Report(ps.Snapshot());
    }

    // Asked again after an error: a timeout, a broken connection, a table dropped meanwhile may not come a second time
    private static List<Index> Describe(ConnectionList connections, SqlConnection connection, string database, ServerInfo serverInfo, IReadOnlyCollection<IndexKey> chosen) {
      Job.Current?.Begin(null);
      Output.Add($"Describe: {database}");
      Stopwatch watch = Stopwatch.StartNew();
      List<Index> indexes = null;

      for (int i = 1; indexes == null; i++) {
        try {
          indexes = QueryEngine.GetIndexes(connection, serverInfo, chosen);
        }
        catch (SqlException ex) when (i < Retries && !Job.IsStopRequested) {
          Output.Add($"Pre-describe #{i} failed: {database}", ex.Message);
          connection = connections.Get(database);
          if (connection == null) throw;
        }
      }

      int described = indexes.Count(_ => _.Fragmentation != null);
      Output.Add($"Pre-describe: {described}. Post-describe: {indexes.Count - described}", null, watch.ElapsedMilliseconds);
      return indexes;
    }

    private static void ReadFragmentation(ConnectionList connections, string database, List<Index> indexes, ProgressStatus ps, IProgress<ProgressStatus> progress) {
      ILookup<int, Index> byObject = indexes.ToLookup(_ => _.ObjectId);
      HashSet<int> columnstores = new HashSet<int>(); // Read, with all their indexes
      Stopwatch reported = Stopwatch.StartNew();

      foreach (Index index in indexes.Where(_ => _.Fragmentation == null)
                                     .OrderBy(_ => _.ObjectId)
                                     .ThenBy(_ => _.IndexId)
                                     .ThenBy(_ => _.PartitionNumber)
                                     .ToList()) {
        if (Job.IsStopRequested) return;

        SqlConnection connection = connections.Get(database);
        if (connection == null) return;

        if (index.IsColumnstore && columnstores.Contains(index.ObjectId)) continue;

        string name = index.ToString();
        Job.Current?.Begin(index);
        Output.AddCaption(name);
        Stopwatch watch = Stopwatch.StartNew();
        try {
          if (index.IsColumnstore) {
            QueryEngine.GetColumnstoreFragmentation(connection, index.ObjectId, byObject[index.ObjectId].ToList());
            columnstores.Add(index.ObjectId);
          }
          else
            QueryEngine.GetIndexFragmentation(connection, index);

          Output.Add(name, null, watch.ElapsedMilliseconds);
        }
        catch (Exception ex) {
          if (Job.IsStopRequested) return;

          ps.Errors++;
          Output.Add($"Failed: {name}", ex.Message);
        }

        if (reported.ElapsedMilliseconds >= ReportInterval) {
          Report(ps, indexes, progress);
          reported.Restart();
        }
      }
    }

  }

}
