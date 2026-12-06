using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using SQLIndexManager.Properties;

namespace SQLIndexManager {

  public static class QueryEngine {

    private static SqlCommand CreateCommand(string query, SqlConnection connection) {
      return new SqlCommand(query, connection) { CommandTimeout = Settings.Options.CommandTimeout };
    }

    private static T Get<T>(this SqlDataReader reader, int ordinal) {
      return (T)reader.GetValue(ordinal);
    }

    private static T? GetNullable<T>(this SqlDataReader reader, int ordinal) where T : struct {
      return reader.IsDBNull(ordinal) ? (T?)null : (T)reader.GetValue(ordinal);
    }

    private static string GetNullableString(this SqlDataReader reader, int ordinal) {
      return reader.IsDBNull(ordinal) ? null : (string)reader.GetValue(ordinal);
    }

    public static List<Database> GetDatabases(SqlConnection connection) {
      List<Database> dbs = new List<Database>();

      using (SqlCommand cmd = CreateCommand(Query.DatabaseList, connection))
      using (SqlDataReader r = cmd.ExecuteReader()) {
        int databaseId    = r.GetOrdinal(Resources.DatabaseId);
        int databaseName  = r.GetOrdinal(Resources.DatabaseName);
        int recoveryModel = r.GetOrdinal(Resources.RecoveryModel);
        int logReuseWait  = r.GetOrdinal(Resources.LogReuseWait);
        int createDate    = r.GetOrdinal(Resources.CreateDate);

        while (r.Read()) {
          dbs.Add(
            new Database {
              DatabaseId    = r.Get<int>(databaseId),
              DatabaseName  = r.GetNullableString(databaseName),
              RecoveryModel = r.GetNullableString(recoveryModel),
              LogReuseWait  = r.GetNullableString(logReuseWait),
              CreateDate    = r.Get<DateTime>(createDate)
            }
          );
        }
      }

      return dbs;
    }

    public static List<Database> RefreshDatabaseSize(SqlConnection connection, List<Database> dbs) {
      Dictionary<int, Database> dbById = new Dictionary<int, Database>();
      foreach (Database db in dbs) {
        if (!dbById.ContainsKey(db.DatabaseId))
          dbById.Add(db.DatabaseId, db);
      }

      using (SqlCommand cmd = CreateCommand(Query.DatabaseSizeList, connection))
      using (SqlDataReader r = cmd.ExecuteReader()) {
        int databaseId   = r.GetOrdinal(Resources.DatabaseId);
        int dataSize     = r.GetOrdinal(Resources.DataSize);
        int dataUsedSize = r.GetOrdinal(Resources.DataUsedSize);
        int logSize      = r.GetOrdinal(Resources.LogSize);
        int logUsedSize  = r.GetOrdinal(Resources.LogUsedSize);

        while (r.Read()) {
          if (dbById.TryGetValue(r.Get<int>(databaseId), out Database db)) {
            db.DataSize     = r.GetNullable<long>(dataSize) ?? 0;
            db.DataUsedSize = r.GetNullable<long>(dataUsedSize) ?? 0;
            db.LogSize      = r.GetNullable<long>(logSize) ?? 0;
            db.LogUsedSize  = r.GetNullable<long>(logUsedSize) ?? 0;
          }
        }
      }

      return dbs;
    }

    public static List<DiskInfo> GetDiskInfo(SqlConnection connection) {
      List<DiskInfo> di = new List<DiskInfo>();

      if (!Settings.ServerInfo.IsAzure && Settings.ServerInfo.IsSysAdmin) {
        using (SqlCommand cmd = CreateCommand(Query.DiskInfo, connection))
        using (SqlDataReader r = cmd.ExecuteReader()) {
          while (r.Read()) {
            di.Add(
              new DiskInfo {
                Drive = r.GetNullableString(0),
                FreeSpace = r.Get<int>(1)
              }
            );
          }
        }
      }

      return di;
    }

    public static ServerInfo GetServerInfo(SqlConnection connection) {
      using (SqlCommand cmd = CreateCommand(Query.ServerInfo, connection))
      using (SqlDataReader r = cmd.ExecuteReader()) {
        if (!r.Read())
          throw new InvalidOperationException("Server info is not available");

        string serverName = r.GetNullableString(r.GetOrdinal(Resources.ServerName));
        string productLevel = r.GetNullableString(r.GetOrdinal(Resources.ProductLevel));
        string productUpdateLevel = r.GetNullableString(r.GetOrdinal(Resources.ProductUpdateLevel));
        string edition = r.GetNullableString(r.GetOrdinal(Resources.Edition));
        string serverVersion = r.GetNullableString(r.GetOrdinal(Resources.ServerVersion));
        bool isSysAdmin = r.GetNullable<bool>(r.GetOrdinal(Resources.IsSysAdmin)) ?? false;

        return new ServerInfo(serverName, productLevel, productUpdateLevel, edition, serverVersion, isSysAdmin);
      }
    }

    public static List<Index> GetIndexes(SqlConnection connection) {
      List<int> it = new List<int>();
      if (Settings.Options.ScanHeap) it.Add((int)IndexType.HEAP);
      if (Settings.Options.ScanClusteredIndex) it.Add((int)IndexType.CLUSTERED);
      if (Settings.Options.ScanNonClusteredIndex) it.Add((int)IndexType.NONCLUSTERED);

      if (Settings.ServerInfo.IsColumnstoreAvailable) {
        if (Settings.Options.ScanClusteredColumnstore) it.Add((int)IndexType.CLUSTERED_COLUMNSTORE);
        if (Settings.Options.ScanNonClusteredColumnstore) it.Add((int)IndexType.NONCLUSTERED_COLUMNSTORE);
      }

      int threshold = Settings.Options.SkipOperation == IndexOp.IGNORE ? Settings.Options.FirstThreshold : 0;

      List<Index> indexes = new List<Index>();

      if (it.Count > 0) {

        string lob = string.Empty;
        if (Settings.ServerInfo.IsOnlineRebuildAvailable)
          lob = Settings.ServerInfo.MajorVersion == ServerVersion.Sql2008 ? Query.Lob2008 : Query.Lob2012Plus;

        string indexStats = Settings.ServerInfo.IsAzure && connection.Database == Resources.DatamaseMaster
                              ? Query.IndexStatsAzureMaster
                              : Query.IndexStats;

        string indexQuery = Settings.ServerInfo.MajorVersion == ServerVersion.Sql2008 ? Query.Index2008 : Query.Index2012Plus;

        List<string> excludeObjectMask = Settings.Options.ExcludeObject.Where(_ => _.Contains("%")).ToList();
        List<string> includeObjectMask = Settings.Options.IncludeObject.Where(_ => _.Contains("%")).ToList();
        List<string> excludeObjectId = Settings.Options.ExcludeObject.Where(_ => !_.Contains("%")).ToList();
        List<string> includeObjectId = Settings.Options.IncludeObject.Where(_ => !_.Contains("%")).ToList();

        string excludeList = string.Empty;
        if (Settings.Options.ExcludeSchemas.Count > 0)
          excludeList += "OR [schema_id] = SCHEMA_ID(N'" + string.Join("') OR [schema_id] = SCHEMA_ID(N'", Settings.Options.ExcludeSchemas) + "') ";

        if (excludeObjectMask.Count > 0)
          excludeList += "OR [name] LIKE N'" + string.Join("' OR [name] LIKE N'", excludeObjectMask) + "' ";

        if (excludeObjectId.Count > 0)
          excludeList += "OR [object_id] = OBJECT_ID(N'" + string.Join("') OR [object_id] = OBJECT_ID(N'", excludeObjectId) + "') ";

        string includeListSchemas = Settings.Options.IncludeSchemas.Count > 0
                                      ? "AND ( [schema_id] = SCHEMA_ID(N'" + string.Join("') OR [schema_id] = SCHEMA_ID(N'", Settings.Options.IncludeSchemas) + "') ) "
                                      : string.Empty;

        string includeListObject = string.Empty;
        if (includeObjectMask.Count > 0)
          includeListObject += "OR [name] LIKE N'" + string.Join("' OR [name] LIKE N'", includeObjectMask) + "' ";

        if (includeObjectId.Count > 0)
          includeListObject += "OR [object_id] = OBJECT_ID(N'" + string.Join("') OR [object_id] = OBJECT_ID(N'", includeObjectId) + "') ";

        if (!string.IsNullOrEmpty(includeListObject))
          includeListObject = $"AND ( 1 = 0 {includeListObject})";

        int filterRows = Settings.Options.ShowOnlyMore1000Rows ? 1000 : 0;

        string includeList = string.IsNullOrEmpty(includeListSchemas) && string.IsNullOrEmpty(includeListObject)
                                ? string.Format(Query.IncludeListEmpty, filterRows)
                                : string.Format(Query.IncludeList, filterRows, includeListSchemas, includeListObject);

        string ignoreReadOnlyFL = Settings.Options.IgnoreReadOnlyFL ? "" : "AND fg.[is_read_only] = 0 ";
        string ignorePermissions = Settings.Options.IgnorePermissions ? "" : "AND PERMISSIONS(i.[object_id]) & 2 = 2 ";
        string ignoreHeapWithCompression = Settings.Options.IgnoreHeapWithCompression ? "AND (i.[type] != 0 OR (i.[type] = 0 AND p.DataCompression = 0)) " : "";

        string statsInfo = Settings.ServerInfo.IsFullStats ? Query.StatsFull : Query.StatsLite;

        string query = string.Format(Query.PreDescribeIndexes,
                                    string.Join(", ", it), excludeList, indexQuery, lob,
                                    indexStats, ignoreReadOnlyFL, ignorePermissions, includeList, ignoreHeapWithCompression, statsInfo);

        using (SqlCommand cmd = CreateCommand(query, connection)) {
          cmd.Parameters.Add(new SqlParameter("@Fragmentation",   SqlDbType.Float)         { Value = threshold });
          cmd.Parameters.Add(new SqlParameter("@MinIndexSize",    SqlDbType.BigInt)        { Value = Settings.Options.MinIndexSize.PageSize() });
          cmd.Parameters.Add(new SqlParameter("@MaxIndexSize",    SqlDbType.BigInt)        { Value = Settings.Options.MaxIndexSize.PageSize() });
          cmd.Parameters.Add(new SqlParameter("@PreDescribeSize", SqlDbType.BigInt)        { Value = Settings.Options.PreDescribeSize.PageSize() });
          cmd.Parameters.Add(new SqlParameter("@ScanMode",        SqlDbType.NVarChar, 100) { Value = Settings.Options.ScanMode });

          using (SqlDataReader r = cmd.ExecuteReader()) {
            int oIndexType        = r.GetOrdinal(Resources.IndexType);
            int oIsLobLegacy      = r.GetOrdinal(Resources.IsLobLegacy);
            int oIsLob            = r.GetOrdinal(Resources.IsLob);
            int oLastWrite        = r.GetOrdinal(Resources.LastWrite);
            int oLastRead         = r.GetOrdinal(Resources.LastRead);
            int oObjectId         = r.GetOrdinal(Resources.ObjectID);
            int oIndexId          = r.GetOrdinal(Resources.IndexID);
            int oIndexName        = r.GetOrdinal(Resources.IndexName);
            int oObjectName       = r.GetOrdinal(Resources.ObjectName);
            int oSchemaName       = r.GetOrdinal(Resources.SchemaName);
            int oPagesCount       = r.GetOrdinal(Resources.PagesCount);
            int oUnusedPagesCount = r.GetOrdinal(Resources.UnusedPagesCount);
            int oPartitionNumber  = r.GetOrdinal(Resources.PartitionNumber);
            int oRowsCount        = r.GetOrdinal(Resources.RowsCount);
            int oFileGroupName    = r.GetOrdinal(Resources.FileGroupName);
            int oIsPartitioned    = r.GetOrdinal(Resources.IsPartitioned);
            int oIsUnique         = r.GetOrdinal(Resources.IsUnique);
            int oIsPK             = r.GetOrdinal(Resources.IsPK);
            int oIsFiltered       = r.GetOrdinal(Resources.IsFiltered);
            int oFillFactor       = r.GetOrdinal(Resources.FillFactor);
            int oIndexStats       = r.GetOrdinal(Resources.IndexStats);
            int oTotalUpdates     = r.GetOrdinal(Resources.TotalUpdates);
            int oTotalSeeks       = r.GetOrdinal(Resources.TotalSeeks);
            int oTotalScans       = r.GetOrdinal(Resources.TotalScans);
            int oTotalLookups     = r.GetOrdinal(Resources.TotalLookups);
            int oCreateDate       = r.GetOrdinal(Resources.CreateDate);
            int oModifyDate       = r.GetOrdinal(Resources.ModifyDate);
            int oDataCompression  = r.GetOrdinal(Resources.DataCompression);
            int oFragmentation    = r.GetOrdinal(Resources.Fragmentation);
            int oPageSpaceUsed    = r.GetOrdinal(Resources.PageSpaceUsed);
            int oIsTable          = r.GetOrdinal(Resources.IsTable);
            int oIsFKs            = r.GetOrdinal(Resources.IsFKs);
            int oIsAllowPageLocks = r.GetOrdinal(Resources.IsAllowPageLocks);
            int oIsSparse         = r.GetOrdinal(Resources.IsSparse);
            int oIndexColumns     = r.GetOrdinal(Resources.IndexColumns);
            int oIncludedColumns  = r.GetOrdinal(Resources.IncludedColumns);
            int oIsNoRecompute    = r.GetOrdinal(Resources.IsNoRecompute);
            int oStatsSampled     = r.GetOrdinal(Resources.StatsSampled);
            int oRowsSampled      = r.GetOrdinal(Resources.RowsSampled);

            string databaseName = connection.Database;
            bool isOnlineRebuildAvailable = Settings.ServerInfo.IsOnlineRebuildAvailable;
            bool isCompressionAvailable = Settings.ServerInfo.IsCompressionAvailable;
            int majorVersion = Settings.ServerInfo.MajorVersion;

            while (r.Read()) {
              IndexType indexType = (IndexType)r.Get<byte>(oIndexType);
              bool isOnlineRebuild = isOnlineRebuildAvailable;

              if (isOnlineRebuild) {
                if (
                     r.Get<bool>(oIsLobLegacy)
                  ||
                     indexType == IndexType.CLUSTERED_COLUMNSTORE
                  ||
                     indexType == IndexType.NONCLUSTERED_COLUMNSTORE
                ) {
                  isOnlineRebuild = false;
                }
                else {
                  isOnlineRebuild =
                         majorVersion > ServerVersion.Sql2008
                      ||
                         (majorVersion == ServerVersion.Sql2008 && !r.Get<bool>(oIsLob));
                }
              }

              DateTime? lastWrite = r.GetNullable<DateTime>(oLastWrite);
              DateTime? lastRead = r.GetNullable<DateTime>(oLastRead);

              Index index = new Index {
                DatabaseName         = databaseName,
                ObjectId             = r.Get<int>(oObjectId),
                IndexId              = r.Get<int>(oIndexId),
                IndexName            = r.GetNullableString(oIndexName),
                ObjectName           = r.GetNullableString(oObjectName),
                SchemaName           = r.GetNullableString(oSchemaName),
                PagesCount           = r.Get<long>(oPagesCount),
                UnusedPagesCount     = r.Get<long>(oUnusedPagesCount),
                PartitionNumber      = r.Get<int>(oPartitionNumber),
                RowsCount            = r.Get<long>(oRowsCount),
                FileGroupName        = r.GetNullableString(oFileGroupName),
                IndexType            = indexType,
                IsPartitioned        = r.Get<bool>(oIsPartitioned),
                IsUnique             = r.Get<bool>(oIsUnique),
                IsPK                 = r.Get<bool>(oIsPK),
                IsFiltered           = r.Get<bool>(oIsFiltered),
                FillFactor           = r.Get<int>(oFillFactor),
                IndexStats           = r.GetNullable<DateTime>(oIndexStats),
                TotalUpdates         = r.GetNullable<long>(oTotalUpdates),
                TotalSeeks           = r.GetNullable<long>(oTotalSeeks),
                TotalScans           = r.GetNullable<long>(oTotalScans),
                TotalLookups         = r.GetNullable<long>(oTotalLookups),
                LastWrite            = lastWrite,
                LastRead             = lastRead,
                LastUsage            = Nullable.Compare(lastWrite, lastRead) > 0 ? lastWrite : lastRead,
                CreateDate           = r.Get<DateTime>(oCreateDate),
                ModifyDate           = r.Get<DateTime>(oModifyDate),
                DataCompression      = (DataCompression)r.Get<byte>(oDataCompression),
                Fragmentation        = r.GetNullable<double>(oFragmentation),
                PageSpaceUsed        = r.GetNullable<double>(oPageSpaceUsed),
                IsTable              = r.Get<bool>(oIsTable),
                IsFKs                = r.Get<bool>(oIsFKs),
                IsAllowReorganize    = r.Get<bool>(oIsAllowPageLocks) && indexType != IndexType.HEAP,
                IsAllowOnlineRebuild = isOnlineRebuild,
                IsAllowCompression   = isCompressionAvailable && !r.Get<bool>(oIsSparse),
                IndexColumns         = r.GetNullableString(oIndexColumns),
                IncludedColumns      = r.GetNullableString(oIncludedColumns),
                IsNoRecompute        = r.GetNullable<bool>(oIsNoRecompute),
                StatsSampled         = r.GetNullable<double>(oStatsSampled),
                RowsSampled          = r.GetNullable<long>(oRowsSampled)
              };

              indexes.Add(index);
            }
          }
        }
      }

      if (Settings.Options.ScanMissingIndex && !(Settings.ServerInfo.IsAzure && connection.Database == Resources.DatamaseMaster)) {

        using (SqlCommand cmd = CreateCommand(Query.MissingIndex, connection)) {
          cmd.Parameters.Add(new SqlParameter("@Fragmentation", SqlDbType.Float)  { Value = threshold });
          cmd.Parameters.Add(new SqlParameter("@MinIndexSize",  SqlDbType.BigInt) { Value = Settings.Options.MinIndexSize.PageSize() });
          cmd.Parameters.Add(new SqlParameter("@MaxIndexSize",  SqlDbType.BigInt) { Value = Settings.Options.MaxIndexSize.PageSize() });

          using (SqlDataReader r = cmd.ExecuteReader()) {
            int oIndexColumns    = r.GetOrdinal(Resources.IndexColumns);
            int oObjectName      = r.GetOrdinal(Resources.ObjectName);
            int oLastRead        = r.GetOrdinal(Resources.LastRead);
            int oObjectId        = r.GetOrdinal(Resources.ObjectID);
            int oSchemaName      = r.GetOrdinal(Resources.SchemaName);
            int oPagesCount      = r.GetOrdinal(Resources.PagesCount);
            int oRowsCount       = r.GetOrdinal(Resources.RowsCount);
            int oIndexStats      = r.GetOrdinal(Resources.IndexStats);
            int oTotalSeeks      = r.GetOrdinal(Resources.TotalSeeks);
            int oTotalScans      = r.GetOrdinal(Resources.TotalScans);
            int oFragmentation   = r.GetOrdinal(Resources.Fragmentation);
            int oIncludedColumns = r.GetOrdinal(Resources.IncludedColumns);

            string databaseName = connection.Database;
            bool isCompressionAvailable = Settings.ServerInfo.IsCompressionAvailable;

            while (r.Read()) {
              string indexCols = r.GetNullableString(oIndexColumns);
              string objName = r.GetNullableString(oObjectName);
              string indexName = $"IX_{Guid.NewGuid().ToString().Truncate(5)}_{objName}_{indexCols}"
                                        .Replace(",", "_")
                                        .Replace("[", string.Empty)
                                        .Replace("]", string.Empty)
                                        .Replace(" ", string.Empty).Truncate(240);

              DateTime? lastRead = r.GetNullable<DateTime>(oLastRead);

              Index index = new Index {
                DatabaseName         = databaseName,
                ObjectId             = r.Get<int>(oObjectId),
                IndexName            = indexName,
                ObjectName           = objName,
                SchemaName           = r.GetNullableString(oSchemaName),
                PagesCount           = r.Get<long>(oPagesCount),
                RowsCount            = r.Get<long>(oRowsCount),
                FileGroupName        = "PRIMARY",
                IndexType            = IndexType.MISSING_INDEX,
                IndexStats           = r.GetNullable<DateTime>(oIndexStats),
                TotalSeeks           = r.GetNullable<long>(oTotalSeeks),
                TotalScans           = r.GetNullable<long>(oTotalScans),
                LastRead             = lastRead,
                LastUsage            = lastRead,
                DataCompression      = DataCompression.NONE,
                Fragmentation        = r.Get<double>(oFragmentation),
                IsAllowOnlineRebuild = false,
                IsAllowCompression   = isCompressionAvailable,
                IndexColumns         = indexCols,
                IncludedColumns      = r.GetNullableString(oIncludedColumns)
              };

              indexes.Add(index);
            }
          }
        }
      }

      return indexes;
    }

    private sealed class SingleRow {

      private readonly string[] _columns;
      private readonly object[] _values;

      private SingleRow(string[] columns, object[] values) {
        _columns = columns;
        _values = values;
      }

      public static SingleRow Read(SqlDataReader reader) {
        string[] columns = null;
        object[] values = null;
        int resultCount = 0;
        int rowCount = 0;

        do {
          if (reader.FieldCount == 0) continue;
          resultCount++;

          while (reader.Read()) {
            if (resultCount != 1) continue;
            rowCount++;

            if (rowCount == 1) {
              columns = new string[reader.FieldCount];
              for (int i = 0; i < columns.Length; i++)
                columns[i] = reader.GetName(i);

              values = new object[reader.FieldCount];
              reader.GetValues(values);
            }
          }
        } while (reader.NextResult());

        return resultCount == 1 && rowCount == 1 ? new SingleRow(columns, values) : null;
      }

      private object Value(string name) {
        int ordinal = Array.FindIndex(_columns, _ => string.Equals(_, name, StringComparison.Ordinal));
        if (ordinal < 0)
          ordinal = Array.FindIndex(_columns, _ => string.Equals(_, name, StringComparison.OrdinalIgnoreCase));
        if (ordinal < 0)
          throw new ArgumentException($"Column '{name}' does not belong to the result");

        return _values[ordinal];
      }

      public T Get<T>(string name) {
        return (T)Value(name);
      }

      public T? GetNullable<T>(string name) where T : struct {
        object value = Value(name);
        return value is DBNull ? (T?)null : (T)value;
      }

    }

    public static void GetIndexFragmentation(SqlConnection connection, Index index) {
      using (SqlCommand cmd = CreateCommand(Query.IndexFragmentation, connection)) {
        cmd.Parameters.Add(new SqlParameter("@ObjectID",        SqlDbType.Int) { Value = index.ObjectId });
        cmd.Parameters.Add(new SqlParameter("@IndexID",         SqlDbType.Int) { Value = index.IndexId });
        cmd.Parameters.Add(new SqlParameter("@PartitionNumber", SqlDbType.Int) { Value = index.PartitionNumber });
        cmd.Parameters.Add(new SqlParameter("@ScanMode",        SqlDbType.NVarChar, 100) { Value = Settings.Options.ScanMode });

        SingleRow row;
        using (SqlDataReader r = cmd.ExecuteReader()) {
          row = SingleRow.Read(r);
        }

        if (row != null) {
          index.Fragmentation = row.Get<double>(Resources.Fragmentation);
          index.PageSpaceUsed = row.GetNullable<double>(Resources.PageSpaceUsed);
        }
      }
    }

    public static void GetColumnstoreFragmentation(SqlConnection connection, Index index, List<Index> indexes) {
      Dictionary<long, Index> partitions = new Dictionary<long, Index>();
      foreach (Index ix in indexes) {
        if (ix.ObjectId != index.ObjectId) continue;

        long key = ((long)ix.IndexId << 32) | (uint)ix.PartitionNumber;
        if (!partitions.ContainsKey(key))
          partitions.Add(key, ix);
      }

      int threshold = Settings.Options.SkipOperation == IndexOp.IGNORE ? Settings.Options.FirstThreshold : 0;

      using (SqlCommand cmd = CreateCommand(Query.ColumnstoreIndexFragmentation, connection)) {
        cmd.Parameters.Add(new SqlParameter("@ObjectID",      SqlDbType.Int)    { Value = index.ObjectId });
        cmd.Parameters.Add(new SqlParameter("@Fragmentation", SqlDbType.Float)  { Value = threshold });
        cmd.Parameters.Add(new SqlParameter("@MinIndexSize",  SqlDbType.BigInt) { Value = Settings.Options.MinIndexSize.PageSize() });
        cmd.Parameters.Add(new SqlParameter("@MaxIndexSize",  SqlDbType.BigInt) { Value = Settings.Options.MaxIndexSize.PageSize() });

        using (SqlDataReader r = cmd.ExecuteReader()) {
          int oIndexId          = r.GetOrdinal(Resources.IndexID);
          int oPartitionNumber  = r.GetOrdinal(Resources.PartitionNumber);
          int oFragmentation    = r.GetOrdinal(Resources.Fragmentation);
          int oPagesCount       = r.GetOrdinal(Resources.PagesCount);
          int oUnusedPagesCount = r.GetOrdinal(Resources.UnusedPagesCount);

          while (r.Read()) {
            long key = ((long)r.Get<int>(oIndexId) << 32) | (uint)r.Get<int>(oPartitionNumber);

            if (partitions.TryGetValue(key, out Index idx)) {
              idx.Fragmentation = r.Get<double>(oFragmentation);
              idx.PagesCount = r.Get<long>(oPagesCount);
              idx.UnusedPagesCount = r.Get<long>(oUnusedPagesCount);
            }
          }
        }
      }
    }

    public static string FixIndex(SqlConnection connection, Index ix) {
      int indexId = ix.FixType == IndexOp.CREATE_COLUMNSTORE_INDEX && ix.IndexType == IndexType.HEAP ? 1 : ix.IndexId;
      string sql;
      string query = ix.GetQuery();

      if (ix.FixType == IndexOp.DISABLE_INDEX || ix.FixType == IndexOp.DROP_INDEX || ix.FixType == IndexOp.DROP_TABLE || ix.FixType == IndexOp.CREATE_INDEX) {
        sql = query;
      }
      else {
        string sqlInfo;
        if (ix.IsColumnstore)
          sqlInfo = Query.AfterFixColumnstoreIndex;
        else if (Settings.ServerInfo.IsFullStats && (ix.IndexType == IndexType.CLUSTERED || ix.IndexType == IndexType.NONCLUSTERED) && !ix.IsPartitioned)
          sqlInfo = Query.AfterFixIndexWithStats;
        else
          sqlInfo = Query.AfterFixIndex;

        sql = $"{query} \n {string.Format(sqlInfo, ix.ObjectId, indexId, ix.PartitionNumber, Settings.Options.ScanMode)}";
      }

      SingleRow row = null;

      try {
        using (SqlCommand cmd = CreateCommand(sql, connection))
        using (SqlDataReader r = cmd.ExecuteReader()) {
          row = SingleRow.Read(r);
        }
      }
      catch (Exception ex) {
        ix.Error = ex.Message;
      }

      if (string.IsNullOrEmpty(ix.Error)) {
        try {
          if (ix.FixType == IndexOp.CREATE_INDEX) {
            ix.IndexStats = DateTime.UtcNow;
            ix.Fragmentation = 0;
          }
          else if (ix.FixType == IndexOp.DISABLE_INDEX || ix.FixType == IndexOp.DROP_INDEX || ix.FixType == IndexOp.DROP_TABLE || ix.FixType == IndexOp.TRUNCATE_TABLE) {
            ix.PagesCountBefore = ix.PagesCount;
            ix.Fragmentation = 0;
            ix.PagesCount = 0;
            ix.UnusedPagesCount = 0;
            ix.RowsCount = 0;
          }
          else if (row != null) {
            ix.PagesCountBefore = ix.PagesCount - row.Get<long>(Resources.PagesCount);
            ix.Fragmentation = row.Get<double>(Resources.Fragmentation);
            ix.PageSpaceUsed = row.GetNullable<double>(Resources.PageSpaceUsed);
            ix.PagesCount = row.Get<long>(Resources.PagesCount);
            ix.UnusedPagesCount = row.Get<long>(Resources.UnusedPagesCount);
            ix.RowsCount = row.Get<long>(Resources.RowsCount);
            ix.DataCompression = ((DataCompression)row.Get<byte>(Resources.DataCompression));
            ix.IndexStats = row.GetNullable<DateTime>(Resources.IndexStats);
            ix.StatsSampled = row.GetNullable<double>(Resources.StatsSampled) ?? ix.StatsSampled;
            ix.RowsSampled = row.GetNullable<long>(Resources.RowsSampled) ?? ix.RowsSampled;

            if (ix.FixType == IndexOp.CREATE_COLUMNSTORE_INDEX) {
              ix.IndexName = "CCL";
              ix.IndexType = IndexType.CLUSTERED_COLUMNSTORE;
            }
          }
        }
        catch (Exception ex) {
          ix.Error = ex.Message;
        }
      }

      return query;
    }

    public static void FindUnusedIndexes(List<Index> indexes) {
      foreach (Index ix in indexes.Where(
                  _ => !_.IsPartitioned
                    && _.Warning == null
                    && _.TotalUpdates > 50000
                    && (_.TotalScans ?? 0) + (_.TotalSeeks ?? 0) < (_.TotalUpdates ?? 0) / 20
                    && (_.IndexType == IndexType.CLUSTERED || _.IndexType == IndexType.NONCLUSTERED || _.IndexType == IndexType.HEAP))) {
        ix.Warning = WarningType.UNUSED;
      }
    }

    public static void FindDublicateIndexes(List<Index> indexes) {
      var data = indexes.Where(_ => !_.IsPartitioned
                                 && _.Warning == null
                                 && (_.IndexType == IndexType.CLUSTERED || _.IndexType == IndexType.NONCLUSTERED))
                        .GroupBy(_ => new { _.DatabaseName, _.ObjectId })
                        .Select(_ => new { _.Key.DatabaseName, _.Key.ObjectId, Indexes = _.ToList() })
                        .Where(_ => _.Indexes.Count > 1);

      foreach (var item in data) {
        Dictionary<Index, string> sortedIncluded = item.Indexes.ToDictionary(_ => _, _ => _.IncludedColumns.Sort());

        foreach (Index a in item.Indexes) {
          if (a.Warning != null) continue;
          foreach (Index b in item.Indexes) {
            if (a != b && b.Warning == null && a.IndexColumns == b.IndexColumns && sortedIncluded[a] == sortedIncluded[b])
              a.Warning = b.Warning = WarningType.DUPLICATE;
          }
        }

        foreach (Index a in item.Indexes) {
          foreach (Index b in item.Indexes) {
            if (a != b && b.Warning == null) {
              int len = Math.Min(a.IndexColumns.Length, b.IndexColumns.Length);
              if (a.IndexColumns == b.IndexColumns || a.IndexColumns.Left(len) == b.IndexColumns.Left(len))
                b.Warning = WarningType.OVERLAP;
            }
          }
        }
      }
    }

    private static IndexOp CorrectIndexOp(IndexOp op, Index ix) {
      if (op == IndexOp.NO_ACTION || op == IndexOp.IGNORE || (ix.IsColumnstore && ix.Fragmentation == 0))
        return IndexOp.SKIP;

      if (ix.IndexType == IndexType.MISSING_INDEX)
        return IndexOp.CREATE_INDEX;

      if (op == IndexOp.REORGANIZE && (ix.IsAllowReorganize || ix.IsColumnstore))
        return IndexOp.REORGANIZE;

      if (op == IndexOp.REBUILD && !ix.IsColumnstore && ix.IsAllowCompression) {
        if (Settings.Options.DataCompression == DataCompression.NONE && ix.DataCompression != DataCompression.NONE)
          return IndexOp.REBUILD_NONE;

        if (Settings.Options.DataCompression == DataCompression.ROW && ix.DataCompression != DataCompression.ROW)
          return IndexOp.REBUILD_ROW;

        if (Settings.Options.DataCompression == DataCompression.PAGE && ix.DataCompression != DataCompression.PAGE)
          return IndexOp.REBUILD_PAGE;
      }

      if (op == IndexOp.UPDATE_STATISTICS_FULL || op == IndexOp.UPDATE_STATISTICS_RESAMPLE || op == IndexOp.UPDATE_STATISTICS_SAMPLE) {
        if (!ix.IsPartitioned && (ix.IndexType == IndexType.CLUSTERED || ix.IndexType == IndexType.NONCLUSTERED)) {
          return op;
        }
      }

      return Settings.Options.Online && ix.IsAllowOnlineRebuild && (op == IndexOp.REBUILD || op == IndexOp.REORGANIZE)
                ? IndexOp.REBUILD_ONLINE
                : IndexOp.REBUILD;
    }

    public static void UpdateFixType(List<Index> indexes) {
      foreach (Index ix in indexes) {
        if (ix.Fragmentation < Settings.Options.FirstThreshold) {
          ix.FixType = CorrectIndexOp(Settings.Options.SkipOperation, ix);
        }
        else if (ix.Fragmentation < Settings.Options.SecondThreshold) {
          ix.FixType = CorrectIndexOp(Settings.Options.FirstOperation, ix);
        }
        else {
          ix.FixType = CorrectIndexOp(Settings.Options.SecondOperation, ix);
        }
      }
    }

    public static void KillActiveSessions() {
      if (!Settings.ServerInfo.IsSysAdmin) return;

      using (SqlConnection connection = Connection.Create(Settings.ActiveHost)) {
        try {
          connection.Open();
          using (SqlCommand cmd = CreateCommand(Query.KillActiveSessions, connection)) {
            cmd.Parameters.Add(new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 128) { Value = AppInfo.ApplicationName });
            cmd.ExecuteNonQuery();
          }
        }
        catch { }
        finally {
          connection.Close();
        }
      }
    }

  }

}