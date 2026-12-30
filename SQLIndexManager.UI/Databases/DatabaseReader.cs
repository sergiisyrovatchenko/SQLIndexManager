using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace SQLIndexManager {

  // Reads what the Databases tab shows. Every command is of the job it is run in, so that can be stopped
  internal static class DatabaseReader {

    public static List<DatabaseRow> GetDatabases(SqlConnection connection, ServerInfo serverInfo) =>
      Read(connection, QueryOf(serverInfo), r => Rows(r, () => new DatabaseRow {
        DatabaseId    = r.Get<int>(nameof(DatabaseRow.DatabaseId)),
        DatabaseName  = r.Get<string>(nameof(DatabaseRow.DatabaseName)),
        State         = r.Get<string>(nameof(DatabaseRow.State)),
        RecoveryModel = r.Get<string>(nameof(DatabaseRow.RecoveryModel)),
        LogReuseWait  = r.Get<string>(nameof(DatabaseRow.LogReuseWait)),
        IsReadOnly    = r.Get<bool>(nameof(DatabaseRow.IsReadOnly)),
        IsAutoClose   = r.Get<bool>(nameof(DatabaseRow.IsAutoClose)),
        HasAccess     = r.Get<bool>(nameof(DatabaseRow.HasAccess)),
        Durability    = r.Get<string>(nameof(DatabaseRow.Durability)),
        UserAccess    = r.Get<string>(nameof(DatabaseRow.UserAccess)),
        Compatibility = r.Get<byte>("Compatibility"),
        CreatedAt     = serverInfo.ToLocal(r.Get<DateTime>(nameof(DatabaseRow.CreatedAt))),
        TotalSize     = r.Get<long?>(nameof(DatabaseRow.TotalSize)),
        DataSize      = r.Get<long?>(nameof(DatabaseRow.DataSize)),
        LogSize       = r.Get<long?>(nameof(DatabaseRow.LogSize))
      }));

    internal static string QueryOf(ServerInfo serverInfo) =>
      serverInfo.IsAzure ? DatabaseQuery.ListAzure : serverInfo.MajorVersion >= ServerVersion.Sql2014 ? DatabaseQuery.List2014 : DatabaseQuery.List2008;

    // Of these databases; one that cannot be read now is left out
    public static (List<DatabaseSize> Sizes, ILookup<int, DatabaseFile> Files) GetFiles(SqlConnection connection, IEnumerable<int> databases) =>
      Read(connection, string.Format(DatabaseQuery.Files, string.Join(", ", databases)), r => {
        List<DatabaseSize> sizes = Rows(r, () => new DatabaseSize {
          DatabaseId = r.Get<int>("DatabaseID"),
          Total      = r.Get<long?>("TotalSize"),
          Data       = r.Get<long?>("DataFileSize"),
          DataUsed   = r.Get<long?>("DataUsedSize"),
          Log        = r.Get<long?>("LogFileSize"),
          LogUsed    = r.Get<long?>("LogUsedSize"),
          Stats      = StatsOf(r)
        });

        r.NextResult();
        List<DatabaseFile> files = Rows(r, () => new DatabaseFile {
          DatabaseId      = r.Get<int>("DatabaseID"),
          FileName        = r.Get<string>("FileName"),
          FilePath        = r.Get<string>("FilePath"),
          FileType        = r.Get<string>("FileType"),
          FileGroupName   = r.Get<string>("FileGroupName"),
          FileState       = r.Get<string>("FileState"),
          IsReadOnly      = r.Get<bool>("IsReadOnly"),
          IsPercentGrowth = r.Get<bool>("IsPercentGrowth"),
          MaxPages        = r.Get<int>("FileMaxSize"),
          GrowthValue     = r.Get<int>("FileGrowthType"),
          FileSize        = r.Get<long>("FileSize"),
          UsedSize        = r.Get<long?>("UsedSize"),
          Stats           = StatsOf(r)
        });
        return (sizes, files.ToLookup(_ => _.DatabaseId));
      });

    // Null: the login may not see them
    private static FileStats StatsOf(SqlDataReader r) => r.Get<long?>("SampleMs") is long sample ? new FileStats {
      SampleMs     = sample,
      ReadCount    = r.Get<long>("ReadCount"),
      ReadBytes    = r.Get<long>("ReadBytes"),
      ReadStall    = r.Get<long>("ReadStall"),
      WriteCount   = r.Get<long>("WriteCount"),
      WrittenBytes = r.Get<long>("WrittenBytes"),
      WriteStall   = r.Get<long>("WriteStall")
    } : null;

    public static List<DatabaseBackup> GetBackups(SqlConnection connection, ServerInfo serverInfo) =>
      Read(connection, DatabaseQuery.Backups, r => Rows(r, () => new DatabaseBackup {
        DatabaseName = r.Get<string>("DatabaseName"),
        BackupType   = TypeOf(r.Get<string>("BackupType")),
        FinishDate   = serverInfo.ToLocal(r.Get<DateTime>("FinishDate")),
        BackupSize   = r.Get<long?>("BackupSize") ?? 0
      }));

    // How many objects of a database are read, the biggest
    public const int MaxObjects = 10000;

    // Of the database it is connected to
    public static DatabaseObjects GetObjects(SqlConnection connection, ServerInfo serverInfo, int compatibility) =>
      Read(connection, DatabaseQuery.ObjectsOf(serverInfo, MaxObjects, compatibility), r => {
        DatabaseObjects read = new DatabaseObjects();
        read.Objects = Rows(r, () => {
          read.Total = r.Get<int>("ObjectCount");
          return Storage(r, serverInfo, new DatabaseObject {
            ObjectId      = r.Get<int>("ObjectID"),
            ObjectType    = r.Get<string>("ObjectType"),
            IsSystem      = r.Get<bool>("IsSystem"),
            StorageType   = r.Get<string>("StorageType"),
            IndexCount    = r.Get<int>("IndexCount"),
            IsPartitioned = r.Get<bool>("IsPartitioned"),
            DataSize      = r.Get<long?>("DataSize"),
            CreatedAt     = serverInfo.ToLocal(r.Get<DateTime>("CreateDate")),
            ModifiedAt    = serverInfo.ToLocal(r.Get<DateTime>("ModifyDate"))
          });
        });

        r.NextResult();
        read.Indexes = Rows(r, () => Storage(r, serverInfo, new DatabaseIndex {
          ObjectId            = r.Get<int>("ObjectID"),
          IndexId             = r.Get<int>("IndexID"),
          TotalSize           = r.Get<long?>("TotalSize"),
          IndexName           = r.Get<string>("IndexName"),
          IndexType           = r.Get<string>("IndexType"),
          IsPartitioned       = r.Get<bool>("IsPartitioned"),
          FileGroupName       = r.Get<string>("FileGroupName"),
          PartitionCount      = r.Get<int?>("PartitionCount"),
          IsPK                = r.Get<bool>("IsPK"),
          IsUnique            = r.Get<bool>("IsUnique"),
          IsDisabled          = r.Get<bool>("IsDisabled"),
          IndexFillFactor     = r.Get<int>("IndexFillFactor"),
          IndexFilter         = r.Get<string>("IndexFilter"),
          StatsUpdatedAt      = serverInfo.ToLocal(r.Get<DateTime?>("StatsDate")),
          StatsRows           = r.Get<long?>("StatsRows"),
          RowsSampled         = r.Get<long?>("RowsSampled"),
          Steps               = r.Get<int?>("Steps"),
          ModificationCounter = r.Get<long?>("ModificationCounter")
        }));

        r.NextResult();
        ILookup<(int, int), IndexColumn> columns = Rows(r, () => (Index: (r.Get<int>("ObjectID"), r.Get<int>("IndexID")), Column: new IndexColumn {
          Name         = r.Get<string>("ColumnName"),
          IsKey        = r.Get<bool>("IsKey"),
          IsDescending = r.Get<bool>("IsDescending")
        })).ToLookup(_ => _.Index, _ => _.Column);

        foreach (DatabaseIndex index in read.Indexes) {
          index.SetColumns(columns[(index.ObjectId, index.IndexId)]);
          index.IsUsageKnown &= index.IndexId < FirstXmlIndex;
        }
        DatabaseIndex.FindDuplicates(read.Indexes);
        read.HasColumnstore = DatabaseQuery.IsFrom(serverInfo, ServerVersion.Sql2014) && read.Indexes.Any(_ => _.IsColumnstore); // Read-only before, all of it is known
        return read;
      });

    // XML, spatial, vector and JSON indexes are numbered from here; how they are used is not counted
    private const int FirstXmlIndex = 256000;

    public static List<ColumnstoreSize> GetColumnstoreSizes(SqlConnection connection) =>
      Read(connection, DatabaseQuery.ColumnstoreSizes, r => Rows(r, () => new ColumnstoreSize {
        ObjectId    = r.Get<int>("ObjectID"),
        IndexId     = r.Get<int>("IndexID"),
        Size        = r.Get<long>("Size"),
        UnusedSpace = r.Get<long>("UnusedSpace")
      }));

    public static List<DatabaseColumn> GetColumns(SqlConnection connection, int objectId) =>
      Read(connection, DatabaseQuery.Columns, r => Rows(r, () => new DatabaseColumn {
        ColumnId   = r.Get<int>("ColumnID"),
        ColumnName = r.Get<string>("ColumnName"),
        DataType   = DatabaseColumn.TypeOf(r.Get<string>("TypeName"), r.Get<bool>("IsUserDefined"), r.Get<int>("MaxLength"), r.Get<int>("Precision"), r.Get<int>("Scale")),
        IsNullable = r.Get<bool>("IsNullable"),
        IsIdentity = r.Get<bool>("IsIdentity"),
        IsComputed = r.Get<bool>("IsComputed"),
        Definition = r.Get<string>("Definition"),
        Collation  = r.Get<string>("Collation")
      }), new SqlParameter("@ObjectID", SqlDbType.Int) { Value = objectId });

    public static List<DatabasePartition> GetPartitions(SqlConnection connection, ServerInfo serverInfo, int objectId) =>
      Read(connection, DatabaseQuery.PartitionsOf(serverInfo), r => Rows(r, () => new DatabasePartition {
        IndexName       = r.Get<string>("IndexName"),
        IndexType       = r.Get<string>("IndexType"),
        PartitionNumber = r.Get<int>("PartitionNumber"),
        ColumnName      = r.Get<string>("ColumnName"),
        IsRangeRight    = r.Get<bool>("IsRangeRight"),
        LowerBoundary   = r.Get<object>("LowerBoundary"),
        UpperBoundary   = r.Get<object>("UpperBoundary"),
        TotalRows       = r.Get<long>("TotalRows"),
        Size        = r.Get<long?>("Size"),
        UnusedSpace     = r.Get<long?>("UnusedSpace"),
        DataCompression = r.Get<string>("DataCompression"),
        FileGroupName   = r.Get<string>("FileGroupName"),
        SchemeName      = r.Get<string>("SchemeName"),
        FunctionName    = r.Get<string>("FunctionName")
      }), new SqlParameter("@ObjectID", SqlDbType.Int) { Value = objectId });

    private static T Storage<T>(SqlDataReader r, ServerInfo serverInfo, T storage) where T : DatabaseStorage {
      storage.SchemaName       = r.Get<string>("SchemaName");
      storage.ObjectName       = r.Get<string>("ObjectName");
      storage.Size             = r.Get<long?>("Size");
      storage.UncompressedSize = r.Get<long?>("UncompressedSize");
      storage.UnusedSpace      = r.Get<long?>("UnusedSpace");
      storage.TotalRows        = r.Get<long?>("TotalRows");
      storage.TotalSeeks       = r.Get<long?>("TotalSeeks");
      storage.TotalScans       = r.Get<long?>("TotalScans");
      storage.TotalLookups     = r.Get<long?>("TotalLookups");
      storage.TotalUpdates     = r.Get<long?>("TotalUpdates");
      storage.LastReadAt       = serverInfo.ToLocal(r.Get<DateTime?>("LastRead"));
      storage.LastWriteAt      = serverInfo.ToLocal(r.Get<DateTime?>("LastWrite"));
      storage.IsUsageKnown     = r.Get<bool>("IsUsageKnown");
      return storage;
    }

    private static BackupType TypeOf(string type) => type == "D" ? BackupType.Full : type == "I" ? BackupType.Differential : BackupType.Log;

    private static T Read<T>(SqlConnection connection, string query, Func<SqlDataReader, T> read, params SqlParameter[] parameters) {
      using (SqlCommand command = new SqlCommand(query, connection) { CommandTimeout = Options.Current.CommandTimeout }) {
        command.Parameters.AddRange(parameters);
        Job.Current?.Watch(command);
        using (SqlDataReader reader = command.ExecuteReader())
          return read(reader);
      }
    }

    // Those of the result it stands at
    private static List<T> Rows<T>(SqlDataReader reader, Func<T> read) {
      List<T> rows = new List<T>();
      while (reader.Read())
        rows.Add(read());
      return rows;
    }

    // NULL is the default of the type
    private static T Get<T>(this SqlDataReader reader, string column) {
      object value = reader[column];
      return value is DBNull ? default(T) : (T)value;
    }

  }

}
