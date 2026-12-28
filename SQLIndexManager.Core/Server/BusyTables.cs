using System;
using System.Collections.Generic;
using System.Threading;

namespace SQLIndexManager {

  // Tables in use by the jobs of this process: one job at a time works with a table, the others wait
  internal static class BusyTables {

    private static readonly TimeSpan StopInterval = TimeSpan.FromMilliseconds(100); // How often a waiting job looks whether it is stopped

    private static readonly HashSet<string> Busy = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public static string KeyOf(Host host, Index index) =>
      string.Join("\n", host.RealName, index.DatabaseName, index.SchemaName, index.ObjectName);

    // Takes the table, after the job that has it; waiting: called once before that. false: stopped meanwhile, not taken
    public static bool Take(string table, Action waiting) {
      lock (Busy) {
        if (Busy.Add(table)) return true;
      }

      Job job = Job.Current;
      if (job != null) job.IsWaiting = true;
      try {
        waiting();
        lock (Busy) {
          while (!Job.IsStopRequested) {
            if (Busy.Add(table)) return true;
            Monitor.Wait(Busy, StopInterval);
          }
        }
        return false;
      }
      finally {
        if (job != null) job.IsWaiting = false;
      }
    }

    public static void Release(string table) {
      lock (Busy) {
        Busy.Remove(table);
        Monitor.PulseAll(Busy);
      }
    }

  }

}
