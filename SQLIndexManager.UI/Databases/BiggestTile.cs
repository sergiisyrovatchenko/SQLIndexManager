using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLIndexManager {

  // What a tile of the map of a database is one of the biggest in: each group has its own colour and place
  public enum BiggestGroup {
    TableSize,
    IndexSize,
    TableRows
  }

  // One of the biggest tables or indexes of a database, a tile on the map of it (TileMap). The last one of a group is of all the others
  public sealed class BiggestTile {

    public const int MaxCount = 25; // Without that of the others

    public BiggestGroup Group { get; private set; }
    public DatabaseStorage Row { get; private set; } // Null: the others
    public int Count { get; private set; } = 1; // How many it stands for
    public long Value { get; private set; } // Pages or rows
    public double Share { get; private set; } // In percent, of all in the database
    public double Part { get; private set; } // Of the biggest one, up to 1

    // The biggest first. A heap is not an index, though it is among them: it is the table itself
    public static List<BiggestTile> Of(ICollection<DatabaseObject> objects, ICollection<DatabaseIndex> indexes) =>
      Top(BiggestGroup.TableSize, objects, _ => _.Size)
        .Concat(Top(BiggestGroup.IndexSize, indexes.Where(_ => _.IndexId > 0), _ => _.Size))
        .Concat(Top(BiggestGroup.TableRows, objects, _ => _.TotalRows)).ToList();

    private static IEnumerable<BiggestTile> Top<T>(BiggestGroup group, IEnumerable<T> rows, Func<T, long?> valueOf) where T : DatabaseStorage {
      List<(T Row, long Value)> all = rows.Select(_ => (_, valueOf(_) ?? 0)).Where(_ => _.Item2 > 0).OrderByDescending(_ => _.Item2).ToList();
      double total = all.Sum(_ => (double)_.Value);
      foreach ((T row, long value) in all.Take(MaxCount))
        yield return new BiggestTile { Group = group, Row = row, Value = value, Share = value / total * 100, Part = (double)value / all[0].Value };

      if (all.Count <= MaxCount) yield break;

      long rest = all.Skip(MaxCount).Sum(_ => _.Value);
      yield return new BiggestTile { Group = group, Count = all.Count - MaxCount, Value = rest, Share = rest / total * 100 };
    }

    // Whether it is chosen with that row: the row itself, all the indexes of a table, the table of an index
    public bool IsChosenWith(DatabaseStorage chosen) =>
      Row != null && chosen != null && (Row.Equals(chosen) || Row is DatabaseIndex != chosen is DatabaseIndex && ObjectIdOf(Row) == ObjectIdOf(chosen));

    private static int ObjectIdOf(DatabaseStorage row) => (row as DatabaseIndex)?.ObjectId ?? ((DatabaseObject)row).ObjectId;

    public string Name => (Row as DatabaseIndex)?.IndexName ?? Row?.ObjectName ?? $"{Count:n0} more {(Group == BiggestGroup.IndexSize ? Count == 1 ? "index" : "indexes" : Count == 1 ? "table" : "tables")}";

    public string Figure => Group == BiggestGroup.TableRows ? $"{Value:n0} rows" : Value.FormatPages().Trim();

    public string Percent => $"{Share:n1}%";

    // For the tooltip
    public string FullName => Row == null ? Name : $"{Row.SchemaName}.{Row.ObjectName}{(Row is DatabaseIndex index ? $".{index.IndexName}" : null)}";

    public string Description =>
      Group == BiggestGroup.IndexSize ? $"{(Row is DatabaseIndex index ? $"{index.IndexType}, " : null)}{Figure}, {Percent} of total index size"
      : Group == BiggestGroup.TableSize ? $"{Figure} including indexes, {Percent} of total table size"
      : $"{Figure}, {Percent} of all rows";

  }

}
