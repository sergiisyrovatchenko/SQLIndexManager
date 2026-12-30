using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLIndexManager {

  public sealed class RecentEntry {

    public RecentHost Host { get; private set; }
    public bool IsDatabases { get; private set; }

    public DateTime? AtUtc => IsDatabases ? Host.ExploredUtc : Host.ConnectedUtc;

    public static List<RecentEntry> Of(IEnumerable<RecentHost> hosts) =>
      hosts.SelectMany(_ => new[] { new RecentEntry { Host = _ }, new RecentEntry { Host = _, IsDatabases = true } })
           .Where(_ => _.IsDatabases ? _.Host.ExploredUtc != null : _.Host.ConnectedUtc != null || _.Host.ExploredUtc == null)
           .OrderByDescending(_ => _.AtUtc ?? DateTime.MinValue).ToList();

    public bool Remove() {
      if ((IsDatabases ? Host.ConnectedUtc : Host.ExploredUtc) == null) return false;

      if (IsDatabases)
        Host.ExploredUtc = null;
      else
        Host.ConnectedUtc = null;
      return true;
    }

  }

}
