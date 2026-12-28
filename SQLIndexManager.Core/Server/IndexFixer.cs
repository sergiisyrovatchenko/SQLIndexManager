using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;

namespace SQLIndexManager {

  // The index at Position waits for its table, was begun or is done
  public sealed class FixProgress {
    public int Position;
    public ProgressStatus Status;
  }

  // Fixes the indexes one by one, each by its FixType
  public static class IndexFixer {

    // The result is in each index (Progress, Error, sizes). Called again with the same ps, it goes on where it was left
    public static void Fix(Host host, ConnectionList connections, List<Index> indexes, ProgressStatus ps, IProgress<FixProgress> progress = null) {
      Connection.Describe(host);
      SessionMonitor.Begin(host);
      ps.IndexesTotal = indexes.Count;
      if (ps.Fixed == 0)
        ps.TotalSize = indexes.Sum(_ => _.PagesCount);

      void Report(int position) => progress?.Report(new FixProgress { Position = position, Status = ps.Snapshot() });

      for (int i = ps.Fixed; i < indexes.Count; i++) {
        if (Job.IsStopRequested) {
          Output.Add("Canceled");
          return;
        }

        Index index = indexes[i];
        string table = BusyTables.KeyOf(host, index);
        bool isTaken = BusyTables.Take(table, () => {
          Output.Add($"Waiting for {index.TableIn(host)} in use by another tab");
          Report(i);
        });
        if (!isTaken) continue; // Stopped

        try {
          index.Progress = FixStatus.Running;
          ps.Indexes = i + 1;
          Report(i);

          long size = index.PagesCount;
          Job.Current?.Begin(index);
          Output.AddCaption(index.ToString());
          Fix(host, connections, index);

          if (index.Progress == FixStatus.Stopped) {
            ps.Indexes = i;
            Report(i);
            return;
          }
          ps.IndexesSize += size;
          if (index.Progress == FixStatus.Done) // One that fails at once tells nothing of the speed
            ps.AddDone(size, index.Duration ?? 0);
        }
        catch (ConnectionLostException ex) {
          index.Progress = FixStatus.Stopped;
          index.Error = index.Error ?? ex.Message;
          ps.Indexes = i;
          Output.Add($"{index.Progress}: {index}", index.Error);
          Report(i);
          throw;
        }
        finally {
          BusyTables.Release(table);
        }

        ps.Fixed++;
        ps.SavedSpace += index.PagesCountBefore ?? 0;
        if (index.Progress == FixStatus.Failed)
          ps.Errors++;
        Report(i);
      }
    }

    private static void Fix(Host host, ConnectionList connections, Index index) {
      Stopwatch watch = Stopwatch.StartNew();
      string sql = string.Empty;
      index.Error = null; // Of the fix before

      SqlConnection connection = connections.Get(index.DatabaseName);
      if (Job.IsStopRequested) // While it was being opened: nothing is begun any more
        index.Error = "Stopped before it was begun";
      else if (connection != null) {
        sql = FixGivingWay(index, watch, () => QueryEngine.FixIndex(connections.Get(index.DatabaseName) ?? connection, index, host.ServerInfo));
        if (connection.State != ConnectionState.Open) // Broken: is it the server, or only this command (KILL)?
          connections.Get(index.DatabaseName);
      }
      else
        index.Error = $"Database {index.DatabaseName} is not available";

      index.Duration = watch.ElapsedMilliseconds;
      index.Progress = string.IsNullOrEmpty(index.Error) ? FixStatus.Done : Job.IsStopRequested ? FixStatus.Stopped : FixStatus.Failed;

      string name = index.ToString();
      Output.Add(name, index.Progress == FixStatus.Done ? $"{sql}{Environment.NewLine}{Result(index)}" : sql, index.Duration);
      if (index.Progress != FixStatus.Done)
        Output.Add($"{index.Progress}: {name}", index.Error);
    }

    internal static TimeSpan BlockingPause = TimeSpan.FromSeconds(10);

    // A fix that blocks others too long is cancelled and tried once more after a pause, then it is an error
    internal static string FixGivingWay(Index index, Stopwatch watch, Func<string> fix) {
      Job job = Job.Current;
      if (job == null) return fix();

      string sql = job.GiveWay(fix, out SessionState blocked);
      if (blocked == null || index.Error == null || Job.IsStopRequested) return sql;

      Output.Add($"Paused for {BlockingPause.TotalSeconds:0} s: {index.TableIn(job.Host)} blocks {blocked.BlocksText}"); // The queries are in the log already (Job.Tell)
      job.IsWaiting = true;
      bool isStopped = Job.StopToken.WaitHandle.WaitOne(BlockingPause);
      job.IsWaiting = false;
      if (isStopped) return sql;

      index.Error = null;
      watch.Restart(); // The speed is told by the attempt that counts
      job.Begin(index);
      Output.AddCaption(index.ToString());
      sql = job.GiveWay(fix, out blocked);
      if (blocked != null && index.Error != null && !Job.IsStopRequested)
        index.Error = $"Skipped: it blocked others twice for more than {Job.BlockingLimit.TotalSeconds:0} seconds. The last time: {blocked.DescribeBlocked()}";
      return sql;
    }

    private static string Result(Index ix) =>
      $"Fragmentation: {ix.Fragmentation:n2}%. Size: {((ix.PagesCountBefore ?? 0) + ix.PagesCount).FormatPages()} -> {ix.PagesCount.FormatPages()}. Saved: {(ix.PagesCountBefore ?? 0).FormatPages()}";

  }

}
