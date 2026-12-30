using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace SQLIndexManager {

  // Common to an object and its indexes. Sizes are in pages, dates in local time. Null: no pages, or not used since the server start
  public abstract class DatabaseStorage : ComparedRow {

    public string SchemaName { get; set; }
    public string ObjectName { get; set; }

    public long? Size { get; set; }
    public long? UncompressedSize { get; set; } // The part not compressed
    public long? UnusedSpace { get; set; }
    public long? TotalRows { get; set; }

    public long? TotalSeeks { get; set; }
    public long? TotalScans { get; set; }
    public long? TotalLookups { get; set; }
    public long? TotalUpdates { get; set; }
    public DateTime? LastReadAt { get; set; }
    public DateTime? LastWriteAt { get; set; }

    internal bool IsUsageKnown; // The login may see the usage

    // Since the server start. Without pages (in memory, disabled) there is no usage to judge by: not called unused
    public bool IsUnused => IsUsageKnown && Size > 0 && (TotalSeeks ?? 0) + (TotalScans ?? 0) + (TotalLookups ?? 0) + (TotalUpdates ?? 0) == 0;

  }

  // A table or an indexed view: the sums of its indexes
  public sealed class DatabaseObject : DatabaseStorage {

    public int ObjectId { get; set; }
    public string ObjectType { get; set; }
    public bool IsSystem { get; set; } // Shipped with SQL Server
    public bool IsPartitioned { get; set; } // Any of its indexes

    // Where the rows are: HEAP, B-TREE or COLUMNSTORE (the last two: clustered)
    public string StorageType { get; set; }
    public int IndexCount { get; set; } // Without the heap

    // The heap or the clustered index; Size is with all the other indexes
    public long? DataSize { get; set; }
    public long? IndexSize => Size - (DataSize ?? 0);

    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }

    // The worst of its indexes
    internal WarningType? Warning;

    // The tabs of its row, in this order; Partitions only if there are any. Partitions and columns are read when opened
    public List<DatabaseIndex> Indexes { get; internal set; } = new List<DatabaseIndex>();
    public BindingList<DatabasePartition> Partitions { get; } = new BindingList<DatabasePartition>();
    public BindingList<DatabaseColumn> Columns { get; } = new BindingList<DatabaseColumn>();

    // The same after a refresh: its row stays open
    public override bool Equals(object other) => other is DatabaseObject o && o.ObjectId == ObjectId;
    public override int GetHashCode() => ObjectId;

  }

  public sealed class DatabaseColumn : ComparedRow {

    public int ColumnId { get; set; }
    public string ColumnName { get; set; }
    public string DataType { get; set; }
    public bool IsNullable { get; set; }
    public bool IsIdentity { get; set; }
    public bool IsComputed { get; set; }
    public string Definition { get; set; } // Computed, else the default
    public string Collation { get; set; }

    // As in T-SQL. length: in bytes
    internal static string TypeOf(string name, bool isUserDefined, int length, int precision, int scale) {
      string type = name.ToUpperInvariant();
      if (isUserDefined) return name;

      switch (type) {
        case "CHAR":
        case "VARCHAR":
        case "BINARY":
        case "VARBINARY":
          return $"{type}({(length < 0 ? "MAX" : $"{length}")})";
        case "NCHAR":
        case "NVARCHAR":
          return $"{type}({(length < 0 ? "MAX" : $"{length / 2}")})";
        case "DECIMAL":
        case "NUMERIC":
          return $"{type}({precision}, {scale})";
        case "DATETIME2":
        case "DATETIMEOFFSET":
        case "TIME":
          return $"{type}({scale})";
        default:
          return type;
      }
    }

  }

  internal sealed class IndexColumn {
    public string Name;
    public bool IsKey; // Else included
    public bool IsDescending;
  }

  // All its partitions together. Also a heap, without a name
  public sealed class DatabaseIndex : DatabaseStorage {

    internal int ObjectId;
    internal int IndexId;
    internal bool IsPartitioned;

    // The table itself: the heap or the clustered index
    internal bool IsData => IndexId <= 1;
    internal bool IsColumnstore => IndexType != null && IndexType.EndsWith("COLUMNSTORE");

    // Of a kind the application maintains, not disabled, not empty
    internal bool CanBeMaintained => !IsDisabled && Size > 0 && TotalRows > 0 && Enum.TryParse(IndexType?.Replace(' ', '_'), out IndexType type) && type != SQLIndexManager.IndexType.MISSING_INDEX;

    // DUPLICATE: repeats another index of its table; OVERLAP: the key of one begins with that of the other
    internal WarningType? Warning;

    internal void SetColumns(IEnumerable<IndexColumn> columns) {
      ILookup<bool, IndexColumn> byKey = columns.ToLookup(_ => _.IsKey);
      string List(bool isKey) => byKey.Contains(isKey) ? string.Join(", ", byKey[isKey].Select(_ => $"[{_.Name}]{(_.IsDescending ? " DESC" : null)}")) : null;

      IndexColumns = List(true);
      IncludedColumns = List(false);
    }

    // By IndexRules, only those with a key and pages
    internal static void FindDuplicates(IEnumerable<DatabaseIndex> indexes) {
      Dictionary<Index, DatabaseIndex> compared = new Dictionary<Index, DatabaseIndex>();
      foreach (DatabaseIndex ix in indexes) {
        if (ix.Size > 0 && ix.IndexColumns != null && Enum.TryParse(ix.IndexType, out IndexType type))
          compared.Add(new Index { ObjectId = ix.ObjectId, IndexType = type, IndexColumns = ix.IndexColumns, IncludedColumns = ix.IncludedColumns, IsPartitioned = ix.IsPartitioned }, ix);
      }

      IndexRules.FindDuplicateIndexes(compared.Keys.ToList());
      foreach (KeyValuePair<Index, DatabaseIndex> pair in compared)
        pair.Value.Warning = pair.Key.Warning;
    }

    public long? TotalSize { get; set; } // Of its object
    public string IndexName { get; set; }
    public string IndexType { get; set; }
    public string IndexColumns { get; private set; } // "[Year], [ID] DESC": brackets for IndexRules too
    public string IncludedColumns { get; private set; }
    public string FileGroupName { get; set; }
    public int? PartitionCount { get; set; }
    public bool IsPK { get; set; }
    public bool IsUnique { get; set; }
    public bool IsDisabled { get; set; }
    public int IndexFillFactor { get; set; }
    public string IndexFilter { get; set; }

    public DateTime? StatsUpdatedAt { get; set; }
    public long? StatsRows { get; set; } // At that time
    public long? RowsSampled { get; set; }
    public double? StatsSampled => StatsRows > 0 ? RowsSampled * 100.0 / StatsRows : null; // In percent
    public int? Steps { get; set; }
    public long? ModificationCounter { get; set; }

    // What its row opens to, if partitioned. Read when opened
    public BindingList<DatabasePartition> Partitions { get; } = new BindingList<DatabasePartition>();

    // The same after a refresh: its row stays open
    public override bool Equals(object other) => other is DatabaseIndex o && o.ObjectId == ObjectId && o.IndexName == IndexName;
    public override int GetHashCode() => (ObjectId, IndexName).GetHashCode();

  }

  // Of one index
  public sealed class DatabasePartition : ComparedRow {

    internal bool CanBeMaintained => Size > 0 && TotalRows > 0;

    internal bool IsRangeRight;
    internal object LowerBoundary, UpperBoundary; // Null: none

    public string IndexName { get; set; }
    public string IndexType { get; set; }
    public int PartitionNumber { get; set; }
    public string ColumnName { get; set; }
    public long TotalRows { get; set; }
    public long? Size { get; set; }
    public long? UnusedSpace { get; set; }
    public string DataCompression { get; set; }
    public string FileGroupName { get; set; }
    public string SchemeName { get; set; }
    public string FunctionName { get; set; }

    // ">= 2024-01-01 AND < 2025-01-01"; the first and the last are open-ended
    public string Range {
      get {
        string lower = LowerBoundary == null ? null : $"{(IsRangeRight ? ">=" : ">")} {TextOf(LowerBoundary)}";
        string upper = UpperBoundary == null ? null : $"{(IsRangeRight ? "<" : "<=")} {TextOf(UpperBoundary)}";
        return lower == null || upper == null ? lower ?? upper ?? "All" : $"{lower} AND {upper}";
      }
    }

    // Time only if any
    private static string TextOf(object value) {
      switch (value) {
        case DateTime time:         return time.ToString(time.TimeOfDay == TimeSpan.Zero ? "yyyy-MM-dd" : "yyyy-MM-dd HH:mm:ss.FFFFFFF", CultureInfo.InvariantCulture);
        case DateTimeOffset offset: return offset.ToString("yyyy-MM-dd HH:mm:ss.FFFFFFF zzz", CultureInfo.InvariantCulture);
        case byte[] bytes:          return "0x" + BitConverter.ToString(bytes).Replace("-", string.Empty);
        default:                    return Convert.ToString(value, CultureInfo.InvariantCulture);
      }
    }

  }

  // Read when the row of a database is opened
  internal sealed class DatabaseObjects {
    public int Total; // Including those over the limit
    public List<DatabaseObject> Objects = new List<DatabaseObject>();
    public List<DatabaseIndex> Indexes = new List<DatabaseIndex>();

    // Their full sizes are read after the rest
    public bool HasColumnstore;

    public void SetSizes(IEnumerable<ColumnstoreSize> columnstore) {
      Dictionary<(int, int), ColumnstoreSize> sizes = columnstore.ToDictionary(_ => (_.ObjectId, _.IndexId));
      HashSet<int> changed = new HashSet<int>();
      foreach (DatabaseIndex index in Indexes) {
        if (!sizes.TryGetValue((index.ObjectId, index.IndexId), out ColumnstoreSize whole)) continue;

        index.Size = whole.Size;
        index.UnusedSpace = whole.UnusedSpace;
        changed.Add(index.ObjectId);
      }

      ILookup<int, DatabaseIndex> byTable = Indexes.ToLookup(_ => _.ObjectId);
      foreach (DatabaseObject table in Objects.Where(_ => changed.Contains(_.ObjectId))) {
        IEnumerable<DatabaseIndex> own = byTable[table.ObjectId];
        table.Size = own.Sum(_ => _.Size);
        table.DataSize = own.Where(_ => _.IsData).Sum(_ => _.Size);
        table.UnusedSpace = own.Sum(_ => _.UnusedSpace);
        foreach (DatabaseIndex index in own)
          index.TotalSize = table.Size;
      }
    }

  }

  internal sealed class ColumnstoreSize {
    public int ObjectId, IndexId;
    public long Size, UnusedSpace;
  }

}
