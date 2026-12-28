using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SQLIndexManager {

  // The scripts the user takes away, by the options in use
  public static class FixScript {

    private static readonly string Nl = Environment.NewLine;

    public static string Of(Index index, ServerInfo serverInfo) => $"{Use(index.DatabaseName)}{index.GetQuery(serverInfo)}{Nl}GO{Nl}";

    // Database by database; what is being done is said while the script runs
    public static string Of(IEnumerable<Index> indexes, ServerInfo serverInfo) {
      StringBuilder sql = new StringBuilder();

      foreach (IGrouping<string, Index> database in indexes.GroupBy(_ => _.DatabaseName)) {
        sql.AppendLine(Use(database.Key));

        foreach (Index i in database.OrderBy(_ => _.SchemaName)
                                    .ThenBy(_ => _.ObjectName)
                                    .ThenBy(_ => _.IndexName)
                                    .ThenBy(_ => _.PartitionNumber)) {
          sql.AppendLine($"RAISERROR(N'{i}', 0, 1) WITH NOWAIT{Nl}{i.GetQuery(serverInfo)}{Nl}GO{Nl}");
        }
      }

      return sql.ToString();
    }

    private static string Use(string database) => $"USE {database.ToQuota()}{Nl}GO{Nl}";

    // How the index was created, and those it repeats
    public static string CreateWithDuplicates(Index index) {
      string sql = index.GetCreateQuery();
      if (sql == null || index.Duplicates == null || index.Duplicates.Count == 0)
        return sql;

      string separator = Nl + Nl;
      return sql + separator + "-- Possible duplicates" + Nl + string.Join(separator, index.Duplicates.Select(_ => _.GetCreateQuery()));
    }

  }

}
