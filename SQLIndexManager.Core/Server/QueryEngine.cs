using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace SQLIndexManager {

  public static class QueryEngine {

    private static SqlCommand CreateCommand(string query, SqlConnection connection) {
      SqlCommand command = new SqlCommand(query, connection) { CommandTimeout = Options.Current.CommandTimeout };
      Job.Current?.Watch(command);
      return command;
    }

    private static SqlParameter Parameter(string name, SqlDbType type, object value) => new SqlParameter(name, type) { Value = value };

    private static SqlParameter ScanMode => new SqlParameter("@ScanMode", SqlDbType.NVarChar, 100) { Value = Options.Current.ScanMode };

    private static SqlParameter[] ScanLimits => new[] {
      Parameter("@Fragmentation", SqlDbType.Float,  Options.Current.ScanThreshold),
      Parameter("@MinIndexSize",  SqlDbType.BigInt, Options.Current.MinIndexSize.PageSize()),
      Parameter("@MaxIndexSize",  SqlDbType.BigInt, Options.Current.MaxIndexSize.PageSize())
    };

    // The rows of a query, one after another in the same reader
    private static IEnumerable<SqlDataReader> Rows(SqlConnection connection, string query, params SqlParameter[] parameters) {
      using (SqlCommand cmd = CreateCommand(query, connection)) {
        cmd.Parameters.AddRange(parameters);
        using (SqlDataReader r = cmd.ExecuteReader()) {
          while (r.Read())
            yield return r;
        }
      }
    }

    private static T Get<T>(this SqlDataReader r, string column) => r.GetFieldValue<T>(r.GetOrdinal(column));

    private static T? GetNullable<T>(this SqlDataReader r, string column) where T : struct {
      int ordinal = r.GetOrdinal(column);
      return r.IsDBNull(ordinal) ? (T?)null : r.GetFieldValue<T>(ordinal);
    }

    private static string GetText(this SqlDataReader r, string column) {
      int ordinal = r.GetOrdinal(column);
      return r.IsDBNull(ordinal) ? null : r.GetString(ordinal);
    }

    public static List<Database> GetDatabases(SqlConnection connection, ServerInfo serverInfo) =>
      Rows(connection, Query.DatabaseList).Select(r => new Database {
        DatabaseId    = r.Get<int>(nameof(Database.DatabaseId)),
        DatabaseName  = r.GetText(nameof(Database.DatabaseName)),
        RecoveryModel = r.GetText(nameof(Database.RecoveryModel)),
        LogReuseWait  = r.GetText(nameof(Database.LogReuseWait)),
        CreateDate    = serverInfo.ToLocal(r.Get<DateTime>(nameof(Database.CreateDate)))
      }).ToList();

    private const int DatabaseSizeBatchSize = 24;

    // One query for all the databases, or for a batch of them when they are many
    public static void RefreshDatabaseSize(SqlConnection connection, List<Database> dbs) {
      Dictionary<int, Database> dbById = dbs.GroupBy(_ => _.DatabaseId).ToDictionary(_ => _.Key, _ => _.First());

      if (dbById.Count <= DatabaseSizeBatchSize) {
        ReadDatabaseSize(connection, string.Empty, dbById);
        return;
      }

      List<int> ids = dbById.Keys.ToList();
      for (int i = 0; i < ids.Count; i += DatabaseSizeBatchSize)
        ReadDatabaseSize(connection, string.Format(Query.DatabaseSizeFilter, string.Join(", ", ids.Skip(i).Take(DatabaseSizeBatchSize))), dbById);
    }

    private static void ReadDatabaseSize(SqlConnection connection, string filter, Dictionary<int, Database> dbById) {
      foreach (SqlDataReader r in Rows(connection, string.Format(Query.DatabaseSizeList, filter))) {
        if (!dbById.TryGetValue(r.Get<int>(nameof(Database.DatabaseId)), out Database db)) continue;

        db.DataSize     = r.GetNullable<long>(nameof(Database.DataSize)) ?? 0;
        db.DataUsedSize = r.GetNullable<long>(nameof(Database.DataUsedSize)) ?? 0;
        db.LogSize      = r.GetNullable<long>(nameof(Database.LogSize)) ?? 0;
        db.LogUsedSize  = r.GetNullable<long>(nameof(Database.LogUsedSize)) ?? 0;
      }
    }

    public static List<DiskInfo> GetDiskInfo(SqlConnection connection, ServerInfo serverInfo) =>
      serverInfo.IsAzure || !serverInfo.IsSysAdmin
        ? new List<DiskInfo>()
        : Rows(connection, Query.DiskInfo).Select(r => new DiskInfo { Drive = r.IsDBNull(0) ? null : r.GetString(0), FreeSpace = r.GetInt32(1) }).ToList();

    public static short GetSessionId(SqlConnection connection) {
      using (SqlCommand cmd = CreateCommand("SELECT @@SPID", connection)) {
        return (short)cmd.ExecuteScalar();
      }
    }

    // Of these sessions, those that run something, with who holds them up and who waits for them
    public static List<SessionState> GetSessions(SqlConnection connection, IEnumerable<short> sessions) {
      List<SessionState> states = Rows(connection, string.Format(Query.Sessions, string.Join(", ", sessions))).Select(r => new SessionState {
        SessionId       = r.Get<short>(nameof(SessionState.SessionId)),
        Query           = r.GetText(nameof(SessionState.Query))?.Trim(),
        BlockedBy       = r.GetNullable<short>(nameof(SessionState.BlockedBy)),
        WaitType        = r.GetText(nameof(SessionState.WaitType)),
        WaitsSinceUtc   = DateTime.UtcNow.AddMilliseconds(-r.Get<int>("WaitTime")),
        BlockingQuery   = r.GetText(nameof(SessionState.BlockingQuery))?.Trim(),
        BlockingStatus  = r.GetText(nameof(SessionState.BlockingStatus)),
        BlockingLogin   = r.GetText(nameof(SessionState.BlockingLogin)),
        BlockingHost    = r.GetText(nameof(SessionState.BlockingHost)),
        BlockingProgram = r.GetText(nameof(SessionState.BlockingProgram))
      }).ToList();

      if (states.Count > 0)
        foreach (SqlDataReader r in Rows(connection, string.Format(Query.BlockedSessions, string.Join(", ", states.Select(_ => _.SessionId))))) {
          SessionState state = states.Find(_ => _.SessionId == r.Get<short>(nameof(SessionState.SessionId)));
          state.Blocks          = r.Get<int>(nameof(SessionState.Blocks));
          state.BlockedSession  = r.Get<short>(nameof(SessionState.BlockedSession));
          state.BlockedSinceUtc = DateTime.UtcNow.AddMilliseconds(-r.Get<int>("BlockedTime"));
          state.BlockedLogin    = r.GetText(nameof(SessionState.BlockedLogin));
          state.BlockedHost     = r.GetText(nameof(SessionState.BlockedHost));
          state.BlockedProgram  = r.GetText(nameof(SessionState.BlockedProgram));
          state.BlockedQuery    = r.GetText(nameof(SessionState.BlockedQuery))?.Trim();
        }
      return states;
    }

    public static ServerInfo GetServerInfo(SqlConnection connection) =>
      Rows(connection, Query.ServerInfo).Select(r => new ServerInfo(
        r.GetText("ServerName"),
        r.GetText("ProductLevel"),
        r.GetText("ProductUpdateLevel"),
        r.GetText("Edition"),
        r.GetText("ServerVersion"),
        r.GetNullable<bool>("IsSysAdmin") ?? false,
        r.GetNullable<int>("UtcOffset")
      )).FirstOrDefault() ?? throw new InvalidOperationException("Server info is not available");

    #region Indexes

    // The indexes of a database, the small ones with their fragmentation, and those it misses. chosen: these alone; null: all
    public static List<Index> GetIndexes(SqlConnection connection, ServerInfo serverInfo, IReadOnlyCollection<IndexKey> chosen = null) {
      bool isAzureMaster = serverInfo.IsAzure && connection.Database == "master";
      List<Index> indexes = new List<Index>();
      Dictionary<string, string> texts = new Dictionary<string, string>();

      string query = GetIndexesQuery(Options.Current, serverInfo, isAzureMaster, HasFullStats(connection, serverInfo), chosen);
      if (query != null) {
        SqlParameter preDescribeSize = Parameter("@PreDescribeSize", SqlDbType.BigInt, Options.Current.PreDescribeSize.PageSize());
        indexes.AddRange(Rows(connection, query, ScanLimits.Concat(new[] { preDescribeSize, ScanMode }).ToArray())
                           .Select(r => ReadIndex(r, connection.Database, serverInfo, texts)));
      }

      if (Options.Current.ScanMissingIndex && !isAzureMaster)
        indexes.AddRange(Rows(connection, Query.MissingIndex, ScanLimits).Select(r => ReadMissingIndex(r, connection.Database, serverInfo)));

      return indexes;
    }

    // A database at the level of SQL Server 2000 does not let a function be applied to every row. Only SQL Server 2008 may have one
    private static bool HasFullStats(SqlConnection connection, ServerInfo serverInfo) {
      if (!serverInfo.IsFullStats || serverInfo.MajorVersion != ServerVersion.Sql2008) return serverInfo.IsFullStats;

      using (SqlCommand cmd = CreateCommand(Query.CompatibilityLevel, connection))
        return (byte)cmd.ExecuteScalar() > 80;
    }

    // The query of the options; null when they want no type of index this server has
    internal static string GetIndexesQuery(Options o, ServerInfo serverInfo, bool isAzureMaster, bool isFullStats, IReadOnlyCollection<IndexKey> chosen = null) {
      List<int> types = new List<int>();
      if (o.ScanHeap) types.Add((int)IndexType.HEAP);
      if (o.ScanClusteredIndex) types.Add((int)IndexType.CLUSTERED);
      if (o.ScanNonClusteredIndex) types.Add((int)IndexType.NONCLUSTERED);

      if (serverInfo.IsColumnstoreAvailable) {
        if (o.ScanClusteredColumnstore) types.Add((int)IndexType.CLUSTERED_COLUMNSTORE);
        if (o.ScanNonClusteredColumnstore) types.Add((int)IndexType.NONCLUSTERED_COLUMNSTORE);
      }

      if (types.Count == 0) return null;

      bool is2008 = serverInfo.MajorVersion == ServerVersion.Sql2008;
      string lob = !serverInfo.IsOnlineRebuildAvailable ? string.Empty : is2008 ? Query.Lob2008 : Query.Lob2012Plus;

      string exclude = AnySchema(o.ExcludeSchemas) + AnyObject(o.ExcludeObject);
      string includeSchemas = o.IncludeSchemas.Count > 0
                                ? "AND ( [schema_id] = SCHEMA_ID(N'" + string.Join("') OR [schema_id] = SCHEMA_ID(N'", o.IncludeSchemas) + "') ) "
                                : string.Empty;
      string includeObjects = o.IncludeObject.Count > 0 ? $"AND ( 1 = 0 {AnyObject(o.IncludeObject)})" : string.Empty;

      int filterRows = o.ShowOnlyMore1000Rows ? 1000 : 0;
      string include = chosen != null
                         ? string.Format(Query.ChosenList, IndexKey.ToInserts(chosen))
                         : includeSchemas.Length == 0 && includeObjects.Length == 0
                         ? string.Format(Query.IncludeListEmpty, filterRows)
                         : string.Format(Query.IncludeList, filterRows, includeSchemas, includeObjects);

      return string.Format(Query.PreDescribeIndexes,
                           string.Join(", ", types),
                           exclude,
                           is2008 ? Query.Index2008 : Query.Index2012Plus,
                           lob,
                           isAzureMaster ? Query.IndexStatsAzureMaster : Query.IndexStats,
                           o.IgnoreReadOnlyFL ? "" : "AND fg.[is_read_only] = 0 ",
                           o.IgnorePermissions ? "" : "AND PERMISSIONS(i.[object_id]) & 2 = 2 ",
                           include,
                           o.IgnoreHeapWithCompression ? "AND (i.[type] != 0 OR (i.[type] = 0 AND p.DataCompression = 0)) " : "",
                           isFullStats ? Query.StatsFull : Query.StatsLite);
    }

    private static string AnySchema(List<string> schemas) => string.Concat(schemas.Select(_ => $"OR [schema_id] = SCHEMA_ID(N'{_}') "));

    // The masks first, then the names
    private static string AnyObject(List<string> objects) =>
      string.Concat(objects.Where(_ => _.Contains("%")).Select(_ => $"OR [name] LIKE N'{_}' "))
      + string.Concat(objects.Where(_ => !_.Contains("%")).Select(_ => $"OR [object_id] = OBJECT_ID(N'{_}') "));

    // texts: those read before. A schema, a table, a list of columns repeat from row to row: each is kept in memory once
    private static Index ReadIndex(SqlDataReader r, string databaseName, ServerInfo serverInfo, Dictionary<string, string> texts) {
      string Shared(string column) {
        string text = r.GetText(column);
        if (text == null) return null;
        return texts.TryGetValue(text, out string known) ? known : texts[text] = text;
      }

      Index index = new Index {
        DatabaseName     = databaseName,
        ObjectId         = r.Get<int>("ObjectID"),
        IndexId          = r.Get<int>("IndexID"),
        IndexName        = Shared(nameof(Index.IndexName)),
        ObjectName       = Shared(nameof(Index.ObjectName)),
        SchemaName       = Shared(nameof(Index.SchemaName)),
        PagesCount       = r.Get<long>(nameof(Index.PagesCount)),
        UnusedPagesCount = r.Get<long>(nameof(Index.UnusedPagesCount)),
        PartitionNumber  = r.Get<int>(nameof(Index.PartitionNumber)),
        RowsCount        = r.Get<long>(nameof(Index.RowsCount)),
        FileGroupName    = Shared(nameof(Index.FileGroupName)),
        IndexType        = (IndexType)r.Get<byte>(nameof(Index.IndexType)),
        IsPartitioned    = r.Get<bool>(nameof(Index.IsPartitioned)),
        IsUnique         = r.Get<bool>(nameof(Index.IsUnique)),
        IsPK             = r.Get<bool>(nameof(Index.IsPK)),
        IsFiltered       = r.Get<bool>(nameof(Index.IsFiltered)),
        FilterDefinition = r.GetText(nameof(Index.FilterDefinition)),
        FillFactor       = r.Get<int>("FillFactorValue"),
        IndexStats       = serverInfo.ToLocal(r.GetNullable<DateTime>(nameof(Index.IndexStats))),
        TotalUpdates     = r.GetNullable<long>(nameof(Index.TotalUpdates)),
        TotalSeeks       = r.GetNullable<long>(nameof(Index.TotalSeeks)),
        TotalScans       = r.GetNullable<long>(nameof(Index.TotalScans)),
        TotalLookups     = r.GetNullable<long>(nameof(Index.TotalLookups)),
        LastWrite        = serverInfo.ToLocal(r.GetNullable<DateTime>(nameof(Index.LastWrite))),
        LastRead         = serverInfo.ToLocal(r.GetNullable<DateTime>(nameof(Index.LastRead))),
        CreateDate       = serverInfo.ToLocal(r.Get<DateTime>(nameof(Index.CreateDate))),
        ModifyDate       = serverInfo.ToLocal(r.Get<DateTime>(nameof(Index.ModifyDate))),
        DataCompression  = (DataCompression)r.Get<byte>(nameof(Index.DataCompression)),
        Fragmentation    = r.GetNullable<double>(nameof(Index.Fragmentation)),
        PageSpaceUsed    = r.GetNullable<double>(nameof(Index.PageSpaceUsed)),
        IsTable          = r.Get<bool>(nameof(Index.IsTable)),
        IsFKs            = r.Get<bool>(nameof(Index.IsFKs)),
        IndexColumns     = Shared(nameof(Index.IndexColumns)),
        IncludedColumns  = Shared(nameof(Index.IncludedColumns)),
        IsNoRecompute    = r.GetNullable<bool>(nameof(Index.IsNoRecompute)),
        StatsSampled     = r.GetNullable<double>(nameof(Index.StatsSampled)),
        RowsSampled      = r.GetNullable<long>(nameof(Index.RowsSampled))
      };

      index.LastUsage            = Nullable.Compare(index.LastWrite, index.LastRead) > 0 ? index.LastWrite : index.LastRead;
      index.IsAllowReorganize    = r.Get<bool>("IsAllowPageLocks") && index.IndexType != IndexType.HEAP;
      index.IsAllowCompression   = serverInfo.IsCompressionAvailable && !r.Get<bool>("IsSparse");
      index.IsAllowOnlineRebuild = serverInfo.IsOnlineRebuildAvailable && !index.IsColumnstore && !r.Get<bool>("IsLobLegacy")
                                   && (serverInfo.MajorVersion > ServerVersion.Sql2008 || !r.Get<bool>("IsLob"));
      return index;
    }

    private static Index ReadMissingIndex(SqlDataReader r, string databaseName, ServerInfo serverInfo) {
      string objectName = r.GetText(nameof(Index.ObjectName));
      string columns = r.GetText(nameof(Index.IndexColumns));
      DateTime? lastRead = serverInfo.ToLocal(r.GetNullable<DateTime>(nameof(Index.LastRead)));

      return new Index {
        DatabaseName       = databaseName,
        ObjectId           = r.Get<int>("ObjectID"),
        IndexName          = $"IX_{Guid.NewGuid().ToString().Truncate(5)}_{objectName}_{columns}"
                               .Replace(",", "_")
                               .Replace("[", string.Empty)
                               .Replace("]", string.Empty)
                               .Replace(" ", string.Empty).Truncate(240),
        ObjectName         = objectName,
        SchemaName         = r.GetText(nameof(Index.SchemaName)),
        PagesCount         = r.Get<long>(nameof(Index.PagesCount)),
        RowsCount          = r.Get<long>(nameof(Index.RowsCount)),
        FileGroupName      = "PRIMARY",
        IndexType          = IndexType.MISSING_INDEX,
        IndexStats         = serverInfo.ToLocal(r.GetNullable<DateTime>(nameof(Index.IndexStats))),
        TotalSeeks         = r.GetNullable<long>(nameof(Index.TotalSeeks)),
        TotalScans         = r.GetNullable<long>(nameof(Index.TotalScans)),
        LastRead           = lastRead,
        LastUsage          = lastRead,
        DataCompression    = DataCompression.NONE,
        Fragmentation      = r.Get<double>(nameof(Index.Fragmentation)),
        IsAllowCompression = serverInfo.IsCompressionAvailable,
        IndexColumns       = columns,
        IncludedColumns    = r.GetText(nameof(Index.IncludedColumns))
      };
    }

    // The row of a command that returns exactly one, by the names of its columns; null: more, less or nothing. Read to the
    // end: an error of the last statement comes there
    private static Dictionary<string, object> ReadSingleRow(SqlConnection connection, string query, params SqlParameter[] parameters) {
      Dictionary<string, object> row = null;
      int results = 0, rows = 0;

      using (SqlCommand cmd = CreateCommand(query, connection)) {
        cmd.Parameters.AddRange(parameters);
        using (SqlDataReader r = cmd.ExecuteReader()) {
          do {
            if (r.FieldCount > 0) results++;
            while (r.Read()) {
              if (++rows == 1)
                row = Enumerable.Range(0, r.FieldCount).ToDictionary(r.GetName, r.GetValue, StringComparer.OrdinalIgnoreCase);
            }
          } while (r.NextResult());
        }
      }

      return results == 1 && rows == 1 ? row : null;
    }

    private static T Get<T>(this Dictionary<string, object> row, string column) => (T)row[column];

    private static T? GetNullable<T>(this Dictionary<string, object> row, string column) where T : struct => row[column] is DBNull ? (T?)null : (T)row[column];

    public static void GetIndexFragmentation(SqlConnection connection, Index index) {
      Dictionary<string, object> row = ReadSingleRow(connection, Query.IndexFragmentation,
        Parameter("@ObjectID",        SqlDbType.Int, index.ObjectId),
        Parameter("@IndexID",         SqlDbType.Int, index.IndexId),
        Parameter("@PartitionNumber", SqlDbType.Int, index.PartitionNumber),
        ScanMode);
      if (row == null) return;

      index.Fragmentation = row.Get<double>(nameof(Index.Fragmentation));
      index.PageSpaceUsed = row.GetNullable<double>(nameof(Index.PageSpaceUsed));
    }

    // Of all the columnstore indexes of a table at once. indexes: those of the table
    public static void GetColumnstoreFragmentation(SqlConnection connection, int objectId, List<Index> indexes) {
      SqlParameter[] parameters = ScanLimits.Concat(new[] { Parameter("@ObjectID", SqlDbType.Int, objectId) }).ToArray();

      foreach (SqlDataReader r in Rows(connection, Query.ColumnstoreIndexFragmentation, parameters)) {
        int indexId = r.Get<int>("IndexID"), partition = r.Get<int>(nameof(Index.PartitionNumber));
        Index index = indexes.Find(_ => _.IndexId == indexId && _.PartitionNumber == partition);
        if (index == null) continue;

        index.Fragmentation    = r.Get<double>(nameof(Index.Fragmentation));
        index.PagesCount       = r.Get<long>(nameof(Index.PagesCount));
        index.UnusedPagesCount = r.Get<long>(nameof(Index.UnusedPagesCount));
      }
    }

    #endregion

    public static string FixIndex(SqlConnection connection, Index ix, ServerInfo serverInfo) {
      int indexId = ix.FixType == IndexOp.CREATE_COLUMNSTORE_INDEX && ix.IndexType == IndexType.HEAP ? 1 : ix.IndexId;
      string sql;
      string query = ix.GetQuery(serverInfo);

      if (ix.FixType == IndexOp.DISABLE_INDEX || ix.FixType == IndexOp.DROP_INDEX || ix.FixType == IndexOp.DROP_TABLE || ix.FixType == IndexOp.CREATE_INDEX) {
        sql = query;
      }
      else {
        string sqlInfo;
        if (ix.IsColumnstore)
          sqlInfo = Query.AfterFixColumnstoreIndex;
        else if (serverInfo.IsFullStats && ix.IsBTree && !ix.IsPartitioned)
          sqlInfo = Query.AfterFixIndexWithStats;
        else
          sqlInfo = Query.AfterFixIndex;

        sql = $"{query} \n {string.Format(sqlInfo, ix.ObjectId, indexId, ix.PartitionNumber, Options.Current.ScanMode)}";
      }

      try {
        Dictionary<string, object> row = ReadSingleRow(connection, sql);

        if (ix.FixType == IndexOp.CREATE_INDEX) {
          ix.IndexStats = DateTime.Now;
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
          ix.PagesCountBefore = ix.PagesCount - row.Get<long>(nameof(Index.PagesCount));
          ix.Fragmentation = row.Get<double>(nameof(Index.Fragmentation));
          ix.PageSpaceUsed = row.GetNullable<double>(nameof(Index.PageSpaceUsed));
          ix.PagesCount = row.Get<long>(nameof(Index.PagesCount));
          ix.UnusedPagesCount = row.Get<long>(nameof(Index.UnusedPagesCount));
          ix.RowsCount = row.Get<long>(nameof(Index.RowsCount));
          ix.DataCompression = (DataCompression)row.Get<byte>(nameof(Index.DataCompression));
          ix.IndexStats = serverInfo.ToLocal(row.GetNullable<DateTime>(nameof(Index.IndexStats)));
          ix.StatsSampled = row.GetNullable<double>(nameof(Index.StatsSampled)) ?? ix.StatsSampled;
          ix.RowsSampled = row.GetNullable<long>(nameof(Index.RowsSampled)) ?? ix.RowsSampled;

          if (ix.FixType == IndexOp.CREATE_COLUMNSTORE_INDEX) {
            ix.IndexName = "CCL";
            ix.IndexType = IndexType.CLUSTERED_COLUMNSTORE;
          }
        }
      }
      catch (Exception ex) {
        ix.Error = ex.Message;
      }

      return query;
    }

    // Kills only the running sessions of this connection list, opened under this name: not those of other jobs of this process
    public static void KillActiveSessions(Host host, ConnectionList connections, string applicationName) {
      ICollection<short> sessions = connections.SessionIds;
      if (!host.ServerInfo.IsSysAdmin || sessions.Count == 0) return;

      using (SqlConnection connection = Connection.Create(host)) {
        try {
          connection.Open();
          using (SqlCommand cmd = CreateCommand(string.Format(Query.KillActiveSessions, string.Join(", ", sessions)), connection)) {
            cmd.Parameters.Add(new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 128) { Value = applicationName });
            cmd.ExecuteNonQuery();
          }
        }
        catch { }
      }
    }

  }

}