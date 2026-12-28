using System;
using System.Collections.Generic;
using System.Text;

namespace SQLIndexManager {

  public class Index {

    public string DatabaseName { get; set; }
    public int ObjectId { get; set; }
    public int IndexId { get; set; }
    public string IndexName { get; set; }
    public string ObjectName { get; set; }
    public string SchemaName { get; set; }
    public IndexType IndexType { get; set; }

    public double? Fragmentation { get; set; }
    public double? PageSpaceUsed { get; set; }
    public long PagesCount { get; set; }
    public long? PagesCountBefore { get; set; }
    public long UnusedPagesCount { get; set; }
    public int PartitionNumber { get; set; }
    public long RowsCount { get; set; }

    public long? TotalUpdates { get; set; }
    public long? TotalScans { get; set; }
    public long? TotalSeeks { get; set; }
    public long? TotalLookups { get; set; }
    public DateTime? LastUsage { get; set; }
    public DateTime? LastWrite { get; set; }
    public DateTime? LastRead { get; set; }

    public DateTime CreateDate { get; set; }
    public DateTime ModifyDate { get; set; }
    public DataCompression DataCompression { get; set; }
    public int FillFactor { get; set; }
    public DateTime? IndexStats { get; set; }
    public bool? IsNoRecompute { get; set; }
    public double? StatsSampled { get; set; }
    public long? RowsSampled { get; set; }
    public string FileGroupName { get; set; }

    public string IndexColumns { get; set; }
    public string IncludedColumns { get; set; }
    public string FilterDefinition { get; set; }

    [Flags]
    private enum Flags : ushort {
      None                 = 0,
      IsPartitioned        = 1 << 0,
      IsUnique             = 1 << 1,
      IsPK                 = 1 << 2,
      IsFiltered           = 1 << 3,
      IsAllowReorganize    = 1 << 4,
      IsAllowOnlineRebuild = 1 << 5,
      IsAllowCompression   = 1 << 6,
      IsTable              = 1 << 7,
      IsFKs                = 1 << 8,
      IsSelected           = 1 << 9
    }

    private Flags _flags;

    private bool Get(Flags flag) => (_flags & flag) != 0;

    private void Set(Flags flag, bool value) {
      if (value)
        _flags |= flag;
      else
        _flags &= ~flag;
    }

    public bool IsPartitioned        { get => Get(Flags.IsPartitioned);        set => Set(Flags.IsPartitioned, value); }
    public bool IsUnique             { get => Get(Flags.IsUnique);             set => Set(Flags.IsUnique, value); }
    public bool IsPK                 { get => Get(Flags.IsPK);                 set => Set(Flags.IsPK, value); }
    public bool IsFiltered           { get => Get(Flags.IsFiltered);           set => Set(Flags.IsFiltered, value); }
    public bool IsAllowReorganize    { get => Get(Flags.IsAllowReorganize);    set => Set(Flags.IsAllowReorganize, value); }
    public bool IsAllowOnlineRebuild { get => Get(Flags.IsAllowOnlineRebuild); set => Set(Flags.IsAllowOnlineRebuild, value); }
    public bool IsAllowCompression   { get => Get(Flags.IsAllowCompression);   set => Set(Flags.IsAllowCompression, value); }
    public bool IsTable              { get => Get(Flags.IsTable);              set => Set(Flags.IsTable, value); }
    public bool IsFKs                { get => Get(Flags.IsFKs);                set => Set(Flags.IsFKs, value); }
    public bool IsColumnstore => IndexType == IndexType.CLUSTERED_COLUMNSTORE || IndexType == IndexType.NONCLUSTERED_COLUMNSTORE;
    public bool IsBTree => IndexType == IndexType.CLUSTERED || IndexType == IndexType.NONCLUSTERED;

    public string Error { get; set; }
    public FixStatus Progress { get; set; }
    public long? Duration { get; set; }
    public IndexOp FixType { get; set; }
    public WarningType? Warning { get; set; }
    public List<Index> Duplicates;
    public bool IsSelected           { get => Get(Flags.IsSelected);           set => Set(Flags.IsSelected, value); }

    // What can be done with it on this server
    public List<IndexOp> GetOperations(ServerInfo serverInfo) {
      List<IndexOp> ops = new List<IndexOp>();
      bool is2016 = serverInfo.MajorVersion >= ServerVersion.Sql2016;

      if (IndexType == IndexType.MISSING_INDEX)
        ops.Add(IndexOp.CREATE_INDEX);
      else if (IsColumnstore) {
        ops.Add(IndexOp.REBUILD);
        ops.Add(DataCompression == DataCompression.COLUMNSTORE_ARCHIVE ? IndexOp.REBUILD_COLUMNSTORE : IndexOp.REBUILD_COLUMNSTORE_ARCHIVE);
        ops.Add(IndexOp.REORGANIZE);
        if (is2016) ops.Add(IndexOp.REORGANIZE_COMPRESS_ALL_ROW_GROUPS);
      }
      else {
        ops.Add(IndexOp.REBUILD);

        if (IsAllowCompression) {
          if (DataCompression != DataCompression.NONE) ops.Add(IndexOp.REBUILD_NONE);
          if (DataCompression != DataCompression.ROW) ops.Add(IndexOp.REBUILD_ROW);
          if (DataCompression != DataCompression.PAGE) ops.Add(IndexOp.REBUILD_PAGE);
          if (!IsPartitioned && IndexType == IndexType.HEAP && is2016) ops.Add(IndexOp.CREATE_COLUMNSTORE_INDEX);
        }

        if (IsAllowOnlineRebuild) ops.Add(IndexOp.REBUILD_ONLINE);
        if (IsAllowReorganize) ops.Add(IndexOp.REORGANIZE);

        if (!IsPartitioned && IsBTree)
          ops.AddRange(new[] { IndexOp.UPDATE_STATISTICS_FULL, IndexOp.UPDATE_STATISTICS_RESAMPLE, IndexOp.UPDATE_STATISTICS_SAMPLE });
        if (!IsPartitioned && IndexType == IndexType.NONCLUSTERED)
          ops.AddRange(new[] { IndexOp.DISABLE_INDEX, IndexOp.DROP_INDEX });
        if (!IsPartitioned && IndexType == IndexType.HEAP)
          ops.Add(IndexOp.DROP_TABLE);
      }

      if (IsTable && !IsFKs && (!IsPartitioned || is2016))
        ops.Add(IndexOp.TRUNCATE_TABLE);

      ops.Add(IndexOp.SKIP);
      return ops;
    }

    public string GetQuery(ServerInfo serverInfo) {
      string sql = string.Empty;
      string indexName = IndexName.ToQuota();
      string objectName = $"{SchemaName.ToQuota()}.{ObjectName.ToQuota()}";
      string fullIndexName = $"{indexName} ON {objectName}";
      string partition = IsPartitioned ? PartitionNumber.ToString() : "ALL";

      if (IndexType == IndexType.HEAP && FixType == IndexOp.CREATE_COLUMNSTORE_INDEX) {
        sql = $"CREATE CLUSTERED COLUMNSTORE INDEX [CCL] ON {objectName} WITH (COMPRESSION_DELAY = 0, DATA_COMPRESSION = {DataCompression.COLUMNSTORE});";
      }
      else if (IsColumnstore) {

        switch (FixType) {
          case IndexOp.REBUILD:
          case IndexOp.REBUILD_COLUMNSTORE:
          case IndexOp.REBUILD_COLUMNSTORE_ARCHIVE:
            DataCompression compression = (FixType == IndexOp.REBUILD_COLUMNSTORE) ? DataCompression.COLUMNSTORE : DataCompression.COLUMNSTORE_ARCHIVE;
            sql = $"ALTER INDEX {fullIndexName} REBUILD PARTITION = {partition}{Environment.NewLine}    " +
                    $"WITH (DATA_COMPRESSION = {(FixType == IndexOp.REBUILD ? DataCompression : compression)}, MAXDOP = {Options.Current.MaxDop});";
            break;

          case IndexOp.REORGANIZE:
          case IndexOp.REORGANIZE_COMPRESS_ALL_ROW_GROUPS:
            sql = $"ALTER INDEX {fullIndexName} REORGANIZE PARTITION = {partition}" +
                    $"{(FixType == IndexOp.REORGANIZE_COMPRESS_ALL_ROW_GROUPS ? $"{Environment.NewLine}    WITH (COMPRESS_ALL_ROW_GROUPS = ON)" : "")};";
            break;

          case IndexOp.TRUNCATE_TABLE:
            sql = IsPartitioned
                      ? $"TRUNCATE TABLE {objectName} WITH (PARTITIONS ({partition}));"
                      : $"TRUNCATE TABLE {objectName};";
            break;

        }

      }
      else {

        switch (FixType) {
          case IndexOp.REBUILD:
          case IndexOp.REBUILD_ROW:
          case IndexOp.REBUILD_PAGE:
          case IndexOp.REBUILD_NONE:
          case IndexOp.REBUILD_ONLINE:
          case IndexOp.CREATE_INDEX:

            DataCompression compression;
            if (FixType == IndexOp.REBUILD_PAGE)
              compression = DataCompression.PAGE;
            else if (FixType == IndexOp.REBUILD_ROW)
              compression = DataCompression.ROW;
            else if (FixType == IndexOp.REBUILD_NONE)
              compression = DataCompression.NONE;
            else if (Options.Current.DataCompression != DataCompression.DEFAULT && FixType != IndexOp.REBUILD)
              compression = Options.Current.DataCompression;
            else
              compression = DataCompression;

            string onlineRebuild = "OFF";
            if (FixType == IndexOp.REBUILD_ONLINE || (Options.Current.Online && IsAllowOnlineRebuild)) {
              if (Options.Current.WaitAtLowPriority && serverInfo.MajorVersion >= ServerVersion.Sql2014)
                onlineRebuild = "ON (" +
                                  $"WAIT_AT_LOW_PRIORITY (MAX_DURATION = {Options.Current.MaxDuration} MINUTES, " +
                                  $"ABORT_AFTER_WAIT = {Options.Current.AbortAfterWait}))";
              else
                onlineRebuild = "ON";
            }

            string sqlHeader;
            if (IndexType == IndexType.MISSING_INDEX)
              sqlHeader = $"CREATE NONCLUSTERED INDEX {fullIndexName}{Environment.NewLine}    ({IndexColumns}){Environment.NewLine}    " 
                        + (string.IsNullOrEmpty(IncludedColumns) ? "" : $"INCLUDE ({IncludedColumns}){Environment.NewLine}    ");
            else if (IndexType == IndexType.HEAP)
              sqlHeader = $"ALTER TABLE {objectName} REBUILD PARTITION = {partition}{Environment.NewLine}    ";
            else
              sqlHeader = $"ALTER INDEX {fullIndexName} REBUILD PARTITION = {partition}{Environment.NewLine}    ";

            string nr = Options.Current.NoRecompute == NoRecompute.DEFAULT 
                            ? ((IsNoRecompute ?? false) ? "ON" : "OFF")
                            : Options.Current.NoRecompute.ToString();

            sql = sqlHeader +
                    "WITH (" +
                    (IndexType == IndexType.HEAP
                      ? ""
                      : $"SORT_IN_TEMPDB = {Options.Current.SortInTempDb.OnOff()}, ") +
                    (IsPartitioned || IndexType == IndexType.HEAP
                      ? ""
                      : $"PAD_INDEX = {Options.Current.PadIndex.OnOff()}, ") +
                    (IsPartitioned || Options.Current.FillFactor == 0
                      ? ""
                      : $"FILLFACTOR = {Options.Current.FillFactor}, ") +
                    (IndexType == IndexType.HEAP || IsPartitioned
                      ? ""
                      : $"STATISTICS_NORECOMPUTE = {nr}, ") +
                    (!IsAllowCompression
                      ? ""
                      : $"DATA_COMPRESSION = {compression}, ") +
                    (serverInfo.MajorVersion <= ServerVersion.Sql2012 && IsPartitioned // 'ONLINE' is not a recognized ALTER INDEX REBUILD PARTITION option
                      ? ""
                      : $"ONLINE = {onlineRebuild}, ") +
                    $"MAXDOP = {Options.Current.MaxDop});";
            break;

          case IndexOp.REORGANIZE:
            sql = $"ALTER INDEX {fullIndexName} REORGANIZE PARTITION = {partition}{Environment.NewLine}    " +
                    $"WITH (LOB_COMPACTION = {Options.Current.LobCompaction.OnOff()});";
            break;

          case IndexOp.DISABLE_INDEX:
            sql = $"ALTER INDEX {fullIndexName} DISABLE;";
            break;

          case IndexOp.DROP_INDEX:
            sql = $"DROP INDEX {fullIndexName};";
            break;

          case IndexOp.DROP_TABLE:
            sql = $"DROP TABLE {objectName};";
            break;

          case IndexOp.TRUNCATE_TABLE:
            sql = IsPartitioned
                      ? $"TRUNCATE TABLE {objectName} WITH (PARTITIONS ({partition}));"
                      : $"TRUNCATE TABLE {objectName};";
            break;

          case IndexOp.UPDATE_STATISTICS_SAMPLE:
          case IndexOp.UPDATE_STATISTICS_RESAMPLE:
          case IndexOp.UPDATE_STATISTICS_FULL:
            string nr2 =    (Options.Current.NoRecompute == NoRecompute.DEFAULT && (IsNoRecompute ?? false)) 
                         || Options.Current.NoRecompute == NoRecompute.ON
                            ? ", NORECOMPUTE"
                            : "";

            sql = $"UPDATE STATISTICS {objectName} {indexName}{Environment.NewLine}    " + (
                FixType == IndexOp.UPDATE_STATISTICS_SAMPLE
                    ? $"WITH SAMPLE {Options.Current.SampleStatsPercent} PERCENT{nr2};"
                    : (FixType == IndexOp.UPDATE_STATISTICS_FULL ? $"WITH FULLSCAN{nr2};" : $"WITH RESAMPLE{nr2};")
            );
            break;
        }

      }

      return sql;
    }

    public string GetCreateQuery() {
      if (IndexType == IndexType.HEAP)
        return null;

      string nl = $"{Environment.NewLine}    ";
      string indexName = IndexName.ToQuota();
      string objectName = $"{DatabaseName.ToQuota()}.{SchemaName.ToQuota()}.{ObjectName.ToQuota()}";
      string kind = IndexType == IndexType.CLUSTERED || IndexType == IndexType.CLUSTERED_COLUMNSTORE ? "CLUSTERED" : "NONCLUSTERED";

      StringBuilder sql = new StringBuilder();
      if (IsPK) {
        sql.Append($"ALTER TABLE {objectName}{nl}ADD CONSTRAINT {indexName} PRIMARY KEY {kind} ({IndexColumns})");
      }
      else if (IsColumnstore) {
        sql.Append($"CREATE {kind} COLUMNSTORE INDEX {indexName}{nl}ON {objectName}");
        if (IndexType == IndexType.NONCLUSTERED_COLUMNSTORE)
          sql.Append($"{nl}-- columns are not read by the scan");
      }
      else {
        sql.Append($"CREATE {(IsUnique ? "UNIQUE " : "")}{kind} INDEX {indexName}{nl}ON {objectName} ({IndexColumns})");
        if (!string.IsNullOrEmpty(IncludedColumns))
          sql.Append($"{nl}INCLUDE ({IncludedColumns})");
        if (IsFiltered && !string.IsNullOrEmpty(FilterDefinition))
          sql.Append($"{nl}WHERE {FilterDefinition}");
      }

      List<string> options = new List<string>();
      if (FillFactor > 0 && FillFactor < 100)
        options.Add($"FILLFACTOR = {FillFactor}");
      if (IsNoRecompute == true)
        options.Add("STATISTICS_NORECOMPUTE = ON");
      if (DataCompression != (IsColumnstore ? DataCompression.COLUMNSTORE : DataCompression.NONE))
        options.Add($"DATA_COMPRESSION = {DataCompression}{(IsPartitioned ? $" ON PARTITIONS ({PartitionNumber})" : "")}");
      if (options.Count > 0)
        sql.Append($"{nl}WITH ({string.Join(", ", options)})");

      if (!IsPartitioned && !string.IsNullOrEmpty(FileGroupName))
        sql.Append($"{nl}ON {FileGroupName.ToQuota()}");

      return sql.Append(";").ToString();
    }

    // "[db].[schema].[table].[index]" for the work on the host: a heap without the last, the only database is not told
    public string NameIn(Host host) => TableIn(host) + (string.IsNullOrEmpty(IndexName) ? null : $".{IndexName.ToQuota()}");

    public string TableIn(Host host) => $"{(host.Databases.Count == 1 ? null : $"{DatabaseName.ToQuota()}.")}{SchemaName.ToQuota()}.{ObjectName.ToQuota()}";

    // Without quotes: it is said by the script too, in a text of its own (FixScript)
    public override string ToString() =>
      ($"{DatabaseName} | {SchemaName}.{ObjectName} | {(string.IsNullOrEmpty(IndexName) ? "Heap" : IndexName)} " +
       $"{(IsPartitioned ? $"[ {PartitionNumber} ] " : string.Empty)}| {PagesCount.FormatPages()}").Replace("'", string.Empty);

  }

}
