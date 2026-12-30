using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SQLIndexManager {

  // An index to be read, or a partition of it: told by the ids, whatever its name and the limits of the options for names
  public sealed class IndexKey {

    public string DatabaseName;
    public int ObjectId;
    public int IndexId; // 0: the heap
    public int? PartitionNumber; // Null: all of them

    private const int MaxRows = 1000; // Of one VALUES

    internal static string ToInserts(IEnumerable<IndexKey> keys) {
      StringBuilder sql = new StringBuilder();
      foreach (IGrouping<int, string> rows in keys.Select(_ => $"({_.ObjectId}, {_.IndexId}, {_.PartitionNumber?.ToString() ?? "NULL"})")
                                                  .Distinct().Select((row, i) => (Row: row, Part: i / MaxRows)).GroupBy(_ => _.Part, _ => _.Row))
        sql.Append(string.Format(Query.ChosenRows, string.Join("\n       , ", rows)));
      return sql.ToString();
    }

  }

}
