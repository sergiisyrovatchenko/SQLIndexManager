namespace SQLIndexManager {

  // The queries of the Databases tab; those of the maintenance are in Core
  internal static class DatabaseQuery {

    // {0}: columns by version, {1}: source of the sizes
    private const string List = @"
SET NOCOUNT ON

SELECT DatabaseId    = d.[database_id]
     , DatabaseName  = d.[name]
     , [State]       = d.[state_desc]
     , RecoveryModel = d.[recovery_model_desc]
     , LogReuseWait  = d.[log_reuse_wait_desc]
     , IsReadOnly    = d.[is_read_only]
     , IsAutoClose   = d.[is_auto_close_on]
     , UserAccess    = d.[user_access_desc]
     , Compatibility = d.[compatibility_level]
     , CreatedAt     = CAST(d.[create_date] AS DATETIME2(0))
     , {0}
FROM sys.databases d WITH(NOLOCK)
{1}";

    // Offline databases too. Not exact: tempdb has its startup sizes, FILESTREAM zero
    private const string MasterFiles = @"
LEFT JOIN (
    SELECT [database_id]
         , TotalSize = SUM(CAST([size] AS BIGINT))
         , DataSize  = SUM(CASE WHEN [type] = 0 THEN CAST([size] AS BIGINT) ELSE 0 END)
         , LogSize   = SUM(CASE WHEN [type] = 1 THEN CAST([size] AS BIGINT) ELSE 0 END)
    FROM sys.master_files WITH(NOLOCK)
    GROUP BY [database_id]
) f ON f.[database_id] = d.[database_id]
";

    private const string Sizes = @"HasAccess     = CAST(ISNULL(HAS_DBACCESS(d.[name]), 0) AS BIT)
     , TotalSize     = f.TotalSize
     , DataSize      = f.DataSize
     , LogSize       = f.LogSize
     , ";

    private const string Durability = "Durability    = d.[delayed_durability_desc]";

    // 2008 - 2012: no delayed durability
    public static readonly string List2008 = string.Format(List, Sizes + "Durability    = CAST(NULL AS NVARCHAR(60))", MasterFiles);

    public static readonly string List2014 = string.Format(List, Sizes + Durability, MasterFiles);

    // No sys.master_files, access to other databases is unknown
    public static readonly string ListAzure = string.Format(List, @"HasAccess     = CAST(ISNULL(HAS_DBACCESS(d.[name]), 1) AS BIT)
     , TotalSize     = CAST(NULL AS BIGINT)
     , DataSize      = CAST(NULL AS BIGINT)
     , LogSize       = CAST(NULL AS BIGINT)
     , " + Durability, string.Empty);

    // {0}: database ids. The space used and the I/O since the server start: by database, then by file. The I/O is asked for once the databases
    // are open (AUTO_CLOSE has none before); without the right to it the sizes are still returned
    public const string Files = @"
SET NOCOUNT ON
SET ARITHABORT ON
SET NUMERIC_ROUNDABORT OFF

IF OBJECT_ID('tempdb.dbo.#DatabaseFiles') IS NOT NULL
    DROP TABLE #DatabaseFiles

CREATE TABLE #DatabaseFiles (
      DatabaseID      INT           NOT NULL
    , FileID          INT           NOT NULL
    , FileName        SYSNAME       NOT NULL
    , FilePath        NVARCHAR(512) NULL
    , FileTypeID      TINYINT       NOT NULL
    , FileType        NVARCHAR(128) NULL
    , FileGroupName   SYSNAME       NULL
    , FileState       NVARCHAR(128) NULL
    , IsReadOnly      BIT           NOT NULL
    , IsPercentGrowth BIT           NOT NULL
    , FileMaxSize     INT           NOT NULL
    , FileGrowthType  INT           NOT NULL
    , FileSize        BIGINT        NOT NULL
    , UsedSize        BIGINT        NULL
)

DECLARE @SQL NVARCHAR(MAX)
SET @SQL = (
    SELECT '
USE ' + QUOTENAME([name]) + '
INSERT INTO #DatabaseFiles
SELECT DatabaseID      = DB_ID()
     , FileID          = df.[file_id]
     , FileName        = df.[name]
     , FilePath        = df.[physical_name]
     , FileTypeID      = df.[type]
     , FileType        = df.[type_desc]
     , FileGroupName   = dds.[name]
     , FileState       = df.[state_desc]
     , IsReadOnly      = df.[is_read_only]
     , IsPercentGrowth = df.[is_percent_growth]
     , FileMaxSize     = df.[max_size]
     , FileGrowthType  = df.[growth]
     , FileSize        = CAST(df.[size] AS BIGINT)
     , UsedSize        = CAST(FILEPROPERTY(df.[name], ''SpaceUsed'') AS BIGINT)
FROM sys.database_files   AS df  WITH(NOLOCK)
LEFT JOIN sys.data_spaces AS dds WITH(NOLOCK) ON dds.[data_space_id] = df.[data_space_id]
WHERE df.[state] = 0;'
    FROM sys.databases WITH(NOLOCK)
    WHERE [state] = 0
        AND [user_access] <> 1
        AND [database_id] IN ({0})
        AND HAS_DBACCESS([name]) = 1
    FOR XML PATH(''), TYPE).value('(./text())[1]', 'NVARCHAR(MAX)')

EXEC sys.sp_executesql @SQL

IF OBJECT_ID('tempdb.dbo.#FileStats') IS NOT NULL
    DROP TABLE #FileStats

CREATE TABLE #FileStats (
      DatabaseID   INT NOT NULL
    , FileID       INT NOT NULL
    , SampleMs     BIGINT NOT NULL
    , ReadCount    BIGINT NOT NULL
    , ReadBytes    BIGINT NOT NULL
    , ReadStall    BIGINT NOT NULL
    , WriteCount   BIGINT NOT NULL
    , WrittenBytes BIGINT NOT NULL
    , WriteStall   BIGINT NOT NULL
    , PRIMARY KEY (DatabaseID, FileID)
)

BEGIN TRY
    INSERT INTO #FileStats
    SELECT [database_id]
         , [file_id]
         , [sample_ms]
         , [num_of_reads]
         , [num_of_bytes_read]
         , [io_stall_read_ms]
         , [num_of_writes]
         , [num_of_bytes_written]
         , [io_stall_write_ms]
    FROM sys.dm_io_virtual_file_stats(NULL, NULL)
    WHERE [database_id] IN (SELECT DatabaseID FROM #DatabaseFiles)
END TRY
BEGIN CATCH
END CATCH

SELECT DatabaseID   = f.DatabaseID
     , TotalSize    = SUM(FileSize)
     , DataFileSize = SUM(CASE WHEN FileTypeID = 0 THEN FileSize END)
     , LogFileSize  = SUM(CASE WHEN FileTypeID = 1 THEN FileSize END)
     , DataUsedSize = SUM(CASE WHEN FileTypeID = 0 THEN UsedSize END)
     , LogUsedSize  = SUM(CASE WHEN FileTypeID = 1 THEN UsedSize END)
     , SampleMs     = MAX(s.SampleMs)
     , ReadCount    = SUM(s.ReadCount)
     , ReadBytes    = SUM(s.ReadBytes)
     , ReadStall    = SUM(s.ReadStall)
     , WriteCount   = SUM(s.WriteCount)
     , WrittenBytes = SUM(s.WrittenBytes)
     , WriteStall   = SUM(s.WriteStall)
FROM #DatabaseFiles f
LEFT JOIN #FileStats s ON s.DatabaseID = f.DatabaseID
                      AND s.FileID = f.FileID
GROUP BY f.DatabaseID

SELECT DatabaseID = f.DatabaseID
     , FileName
     , FilePath
     , FileType
     , FileGroupName
     , FileState
     , IsReadOnly
     , IsPercentGrowth
     , FileMaxSize
     , FileGrowthType
     , FileSize
     , UsedSize
     , s.SampleMs
     , s.ReadCount
     , s.ReadBytes
     , s.ReadStall
     , s.WriteCount
     , s.WrittenBytes
     , s.WriteStall
FROM #DatabaseFiles f
LEFT JOIN #FileStats s ON s.DatabaseID = f.DatabaseID
                      AND s.FileID = f.FileID
ORDER BY f.DatabaseID, FileTypeID, FileName
";

    public const string Backups = @"
SET NOCOUNT ON

SELECT DatabaseName = [database_name]
     , BackupType   = [type]
     , FinishDate   = [backup_finish_date]
     , BackupSize   = [size]
FROM (
    SELECT [database_name]
         , [type]
         , [backup_finish_date]
         , [size] = CAST(CEILING(ISNULL([compressed_backup_size], [backup_size]) / 8192.) AS BIGINT)
         , RN = ROW_NUMBER() OVER (PARTITION BY [database_name], [type] ORDER BY [backup_finish_date] DESC)
    FROM msdb.dbo.backupset b WITH(NOLOCK)
    WHERE [type] IN ('D', 'L', 'I')
        AND [is_copy_only] = 0
        AND [backup_finish_date] IS NOT NULL
        AND NOT (
                [server_name] <> CAST(SERVERPROPERTY('ServerName') AS NVARCHAR(128))
            AND EXISTS(
                    SELECT *
                    FROM msdb.dbo.restorehistory r WITH(NOLOCK)
                    WHERE r.[backup_set_id] = b.[backup_set_id]
                )
        )
) t
WHERE RN = 1
";

    // The {0} biggest tables and indexed views, then all their indexes, then the index columns row by row: concatenated here, they would take
    // longer than all the rest. Sizes in pages, usage since the server start; without the right to it (IsUsageKnown = 0) the rest is still returned
    // XML (3), spatial (4), vector (8) and JSON (9) indexes are kept in internal tables, secondary XML ones in that of the primary
    // {1}: columns of the statistics, {2}: their source, {3}: order of a key column
    private const string Objects = @"
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

IF OBJECT_ID('tempdb.dbo.#Sizes') IS NOT NULL
    DROP TABLE #Sizes

CREATE TABLE #Sizes (
      ObjectID         INT NOT NULL
    , IndexID          INT NOT NULL
    , PartitionCount   INT NOT NULL
    , Size             BIGINT NULL
    , UncompressedSize BIGINT NULL
    , UnusedSpace      BIGINT NULL
    , TotalRows        BIGINT NULL
    , MinDataSpaceID   INT NULL
    , MaxDataSpaceID   INT NULL
    , PRIMARY KEY (ObjectID, IndexID)
)

INSERT INTO #Sizes
SELECT p.[object_id]
     , p.[index_id]
     , SUM(CASE WHEN a.[type] IN (2, 3) THEN 0 ELSE p.[is_counted] END)
     , SUM(a.[total_pages])
     , SUM(CASE WHEN p.[data_compression] = 0 THEN a.[total_pages] ELSE 0 END)
     , SUM(a.[total_pages] - a.[used_pages])
     , SUM(CASE WHEN a.[type] IN (2, 3) THEN 0 ELSE p.[is_counted] * p.[rows] END)
     , MIN(a.[data_space_id])
     , MAX(a.[data_space_id])
FROM (
    SELECT p.[object_id]
         , p.[index_id]
         , p.[partition_id]
         , p.[rows]
         , p.[data_compression]
         , [is_counted] = 1
    FROM sys.partitions AS p WITH(NOLOCK)
    JOIN sys.objects    AS o WITH(NOLOCK) ON o.[object_id] = p.[object_id]
    WHERE o.[type] IN ('U', 'V')

    UNION ALL

    SELECT i.[object_id]
         , CASE WHEN i.[type] = 3 AND p.[index_id] > 1 THEN x.[index_id] ELSE i.[index_id] END
         , p.[partition_id]
         , p.[rows]
         , p.[data_compression]
         , CASE WHEN i.[type] = 3 OR (p.[index_id] = 1 AND it.[internal_type] <> 30) THEN 1 ELSE 0 END
    FROM sys.internal_tables AS it WITH(NOLOCK)
    JOIN sys.indexes         AS i  WITH(NOLOCK) ON i.[object_id] = it.[parent_id]
                                               AND i.[index_id] = it.[parent_minor_id]
                                               AND i.[type] IN (3, 4, 8, 9)
    JOIN sys.partitions      AS p  WITH(NOLOCK) ON p.[object_id] = it.[object_id]
    LEFT JOIN sys.indexes    AS n  WITH(NOLOCK) ON n.[object_id] = p.[object_id]
                                               AND n.[index_id] = p.[index_id]
    LEFT JOIN sys.indexes    AS x  WITH(NOLOCK) ON x.[object_id] = i.[object_id]
                                               AND x.[name] = n.[name]
                                               AND x.[type] = 3
) AS p
LEFT JOIN sys.allocation_units AS a WITH(NOLOCK) ON a.[container_id] = p.[partition_id]
GROUP BY p.[object_id]
       , p.[index_id]
OPTION (MAXDOP 1)

IF OBJECT_ID('tempdb.dbo.#Objects') IS NOT NULL
    DROP TABLE #Objects

CREATE TABLE #Objects (
      ObjectID         INT PRIMARY KEY
    , SchemaName       NVARCHAR(128) NOT NULL
    , ObjectName       NVARCHAR(128) NOT NULL
    , ObjectType       VARCHAR(5) NOT NULL
    , IsSystem         BIT NOT NULL
    , CreateDate       DATETIME NOT NULL
    , ModifyDate       DATETIME NOT NULL
    , Size             BIGINT NULL
    , DataSize         BIGINT NULL
    , UncompressedSize BIGINT NULL
    , UnusedSpace      BIGINT NULL
    , TotalRows        BIGINT NULL
    , ObjectCount      INT NOT NULL
)

INSERT INTO #Objects
SELECT TOP({0})
       o.[object_id]
     , s.[name]
     , o.[name]
     , CASE WHEN o.[type] = 'V' THEN 'VIEW' ELSE 'TABLE' END
     , o.[is_ms_shipped]
     , o.[create_date]
     , o.[modify_date]
     , p.Size
     , p.DataSize
     , p.UncompressedSize
     , p.UnusedSpace
     , p.TotalRows
     , COUNT(*) OVER ()
FROM sys.objects AS o WITH(NOLOCK)
JOIN sys.schemas AS s WITH(NOLOCK) ON s.[schema_id] = o.[schema_id]
LEFT JOIN (
    SELECT ObjectID
         , Size             = SUM(Size)
         , DataSize         = SUM(CASE WHEN IndexID IN (0, 1) THEN Size END)
         , UncompressedSize = SUM(UncompressedSize)
         , UnusedSpace      = SUM(UnusedSpace)
         , TotalRows        = SUM(CASE WHEN IndexID IN (0, 1) THEN TotalRows ELSE 0 END)
    FROM #Sizes
    GROUP BY ObjectID
) AS p ON p.ObjectID = o.[object_id]
WHERE (o.[type] = 'U' OR (o.[type] = 'V' AND p.Size IS NOT NULL))
    AND (DB_NAME() <> 'tempdb' OR o.[object_id] NOT IN (OBJECT_ID('tempdb.dbo.#Sizes'), OBJECT_ID('tempdb.dbo.#Objects')))
ORDER BY p.Size DESC, s.[name], o.[name]
OPTION (MAXDOP 1)

IF OBJECT_ID('tempdb.dbo.#Usage') IS NOT NULL
    DROP TABLE #Usage

CREATE TABLE #Usage (
      ObjectID     INT NOT NULL
    , IndexID      INT NOT NULL
    , TotalSeeks   BIGINT NOT NULL
    , TotalScans   BIGINT NOT NULL
    , TotalLookups BIGINT NOT NULL
    , TotalUpdates BIGINT NOT NULL
    , LastRead     DATETIME NULL
    , LastWrite    DATETIME NULL
    , PRIMARY KEY (ObjectID, IndexID)
)

DECLARE @IsUsageKnown BIT
SET @IsUsageKnown = 1

BEGIN TRY
    INSERT INTO #Usage
    SELECT [object_id]
         , [index_id]
         , [user_seeks]
         , [user_scans]
         , [user_lookups]
         , [user_updates]
         , (
               SELECT MAX(t.[last_action])
               FROM (
                   VALUES ([last_user_seek])
                        , ([last_user_scan])
                        , ([last_user_lookup])
               ) t ([last_action])
           )
         , [last_user_update]
    FROM sys.dm_db_index_usage_stats WITH(NOLOCK)
    WHERE [database_id] = DB_ID()
        AND [object_id] IN (SELECT ObjectID FROM #Objects)
END TRY
BEGIN CATCH
    SET @IsUsageKnown = 0
END CATCH

SELECT o.*
     , u.TotalSeeks
     , u.TotalScans
     , u.TotalLookups
     , u.TotalUpdates
     , u.LastRead
     , u.LastWrite
     , IsUsageKnown = @IsUsageKnown
     , i.IndexCount
     , i.StorageType
     , i.IsPartitioned
FROM #Objects o
LEFT JOIN (
    SELECT ObjectID
         , TotalSeeks   = SUM(TotalSeeks)
         , TotalScans   = SUM(TotalScans)
         , TotalLookups = SUM(TotalLookups)
         , TotalUpdates = SUM(TotalUpdates)
         , LastRead     = MAX(LastRead)
         , LastWrite    = MAX(LastWrite)
    FROM #Usage
    GROUP BY ObjectID
) u ON u.ObjectID = o.ObjectID
LEFT JOIN (
    SELECT ObjectID      = i.[object_id]
         , IndexCount    = SUM(CASE WHEN i.[type] > 0 THEN 1 ELSE 0 END)
         , StorageType   = MAX(CASE i.[type]
                                   WHEN 0 THEN 'HEAP'
                                   WHEN 1 THEN 'B-TREE'
                                   WHEN 5 THEN 'COLUMNSTORE'
                               END)
         , IsPartitioned = CAST(MAX(CASE WHEN ps.[data_space_id] IS NULL THEN 0 ELSE 1 END) AS BIT)
    FROM sys.indexes AS i WITH(NOLOCK)
    LEFT JOIN sys.partition_schemes AS ps WITH(NOLOCK) ON ps.[data_space_id] = i.[data_space_id]
                                                      AND i.[type] NOT IN (3, 4, 8, 9)
    WHERE i.[object_id] IN (SELECT ObjectID FROM #Objects)
    GROUP BY i.[object_id]
) i ON i.ObjectID = o.ObjectID
ORDER BY o.Size DESC, o.SchemaName, o.ObjectName

SELECT ObjectID         = i.[object_id]
     , IndexID          = i.[index_id]
     , SchemaName       = o.SchemaName
     , ObjectName       = o.ObjectName
     , TotalSize        = o.Size
     , IndexName        = i.[name]
     , IndexType        = CASE WHEN i.[type] = 3 THEN 'XML ' + ISNULL(x.[secondary_type_desc], 'PRIMARY') ELSE i.[type_desc] END
     , FileGroupName    = CASE WHEN p.MinDataSpaceID = p.MaxDataSpaceID THEN ds1.[name] ELSE ds1.[name] + ', ' + ds2.[name] END
     , Size             = p.Size
     , UncompressedSize = p.UncompressedSize
     , UnusedSpace      = p.UnusedSpace
     , TotalRows        = p.TotalRows
     , PartitionCount   = p.PartitionCount
     , TotalSeeks       = u.TotalSeeks
     , TotalScans       = u.TotalScans
     , TotalLookups     = u.TotalLookups
     , TotalUpdates     = u.TotalUpdates
     , LastRead         = u.LastRead
     , LastWrite        = u.LastWrite
     , IsUsageKnown     = @IsUsageKnown
     , IsPartitioned    = CAST(CASE WHEN ps.[data_space_id] IS NULL THEN 0 ELSE 1 END AS BIT)
     , IsPK             = ISNULL(i.[is_primary_key], 0)
     , IsUnique         = ISNULL(i.[is_unique], 0)
     , IsDisabled       = ISNULL(i.[is_disabled], 0)
     , IndexFillFactor  = CAST(i.[fill_factor] AS INT)
     , IndexFilter      = i.[filter_definition]
{1}FROM #Objects AS o
JOIN sys.indexes          AS i   WITH(NOLOCK) ON i.[object_id] = o.ObjectID
LEFT JOIN #Sizes          AS p                ON p.ObjectID = i.[object_id]
                                             AND p.IndexID = i.[index_id]
LEFT JOIN #Usage          AS u                ON u.ObjectID = i.[object_id]
                                             AND u.IndexID = i.[index_id]
LEFT JOIN sys.data_spaces AS ds1 WITH(NOLOCK) ON ds1.[data_space_id] = p.MinDataSpaceID
LEFT JOIN sys.data_spaces AS ds2 WITH(NOLOCK) ON ds2.[data_space_id] = p.MaxDataSpaceID
LEFT JOIN sys.partition_schemes AS ps WITH(NOLOCK) ON ps.[data_space_id] = i.[data_space_id]
                                                  AND i.[type] NOT IN (3, 4, 8, 9)
LEFT JOIN sys.xml_indexes AS x   WITH(NOLOCK) ON x.[object_id] = i.[object_id]
                                             AND x.[index_id] = i.[index_id]
{2}ORDER BY o.Size DESC, o.SchemaName, o.ObjectName, p.Size DESC, i.[index_id]
OPTION (MAXDOP 1)

SELECT ObjectID     = i.[object_id]
     , IndexID      = i.[index_id]
     , ColumnName   = c.[name]
     , IsKey        = CAST(CASE WHEN {3} > 0 OR i.[type] IN (3, 4, 8, 9) THEN 1 ELSE 0 END AS BIT)
     , IsDescending = ISNULL(ic.[is_descending_key], 0)
FROM #Objects          AS o
JOIN sys.indexes       AS i  WITH(NOLOCK) ON i.[object_id] = o.ObjectID
JOIN sys.index_columns AS ic WITH(NOLOCK) ON ic.[object_id] = i.[object_id]
                                         AND ic.[index_id] = i.[index_id]
JOIN sys.columns       AS c  WITH(NOLOCK) ON c.[object_id] = ic.[object_id]
                                         AND c.[column_id] = ic.[column_id]
WHERE {3} > 0
    OR i.[type] IN (3, 4, 8, 9)
    OR (ic.[is_included_column] = 1 AND i.[type] <> 5)
ORDER BY i.[object_id], i.[index_id], {3}, ic.[index_column_id]
OPTION (MAXDOP 1)
";

    public const string Columns = @"
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

SELECT ColumnID      = c.[column_id]
     , ColumnName    = c.[name]
     , TypeName      = t.[name]
     , IsUserDefined = t.[is_user_defined]
     , MaxLength     = CAST(c.[max_length] AS INT)
     , [Precision]   = CAST(c.[precision] AS INT)
     , Scale         = CAST(c.[scale] AS INT)
     , IsNullable    = ISNULL(c.[is_nullable], 0)
     , IsIdentity    = c.[is_identity]
     , IsComputed    = c.[is_computed]
     , [Definition]  = ISNULL(cc.[definition] + CASE WHEN cc.[is_persisted] = 1 THEN ' PERSISTED' ELSE '' END, dc.[definition])
     , Collation     = c.[collation_name]
FROM sys.columns AS c WITH(NOLOCK)
JOIN sys.types                    AS t  WITH(NOLOCK) ON t.[user_type_id] = c.[user_type_id]
LEFT JOIN sys.computed_columns    AS cc WITH(NOLOCK) ON cc.[object_id] = c.[object_id]
                                                    AND cc.[column_id] = c.[column_id]
LEFT JOIN sys.default_constraints AS dc WITH(NOLOCK) ON dc.[object_id] = c.[default_object_id]
WHERE c.[object_id] = @ObjectID
ORDER BY c.[column_id]
";

    // The partitions of a table by index, boundaries in their own type. {0}: the rest of a columnstore
    private const string Partitions = @"
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

SELECT IndexName       = i.[name]
     , IndexType       = i.[type_desc]
     , PartitionNumber = p.[partition_number]
     , ColumnName      = c.[name]
     , IsRangeRight    = pf.[boundary_value_on_right]
     , LowerBoundary   = l.[value]
     , UpperBoundary   = u.[value]
     , TotalRows       = p.[rows]
     , Size            = a.[total_pages]
     , UnusedSpace     = a.[total_pages] - a.[used_pages]
     , DataCompression = p.[data_compression_desc]
     , FileGroupName   = fg.[name]
     , SchemeName      = ps.[name]
     , FunctionName    = pf.[name]
FROM sys.indexes AS i WITH(NOLOCK)
JOIN sys.partition_schemes             AS ps  WITH(NOLOCK) ON ps.[data_space_id] = i.[data_space_id]
JOIN sys.partition_functions           AS pf  WITH(NOLOCK) ON pf.[function_id] = ps.[function_id]
JOIN sys.partitions                    AS p   WITH(NOLOCK) ON p.[object_id] = i.[object_id]
                                                          AND p.[index_id] = i.[index_id]
LEFT JOIN sys.index_columns            AS ic  WITH(NOLOCK) ON ic.[object_id] = i.[object_id]
                                                          AND ic.[index_id] = i.[index_id]
                                                          AND ic.[partition_ordinal] = 1
LEFT JOIN sys.columns                  AS c   WITH(NOLOCK) ON c.[object_id] = ic.[object_id]
                                                          AND c.[column_id] = ic.[column_id]
LEFT JOIN sys.partition_range_values   AS l   WITH(NOLOCK) ON l.[function_id] = pf.[function_id]
                                                          AND l.[parameter_id] = 1
                                                          AND l.[boundary_id] = p.[partition_number] - 1
LEFT JOIN sys.partition_range_values   AS u   WITH(NOLOCK) ON u.[function_id] = pf.[function_id]
                                                          AND u.[parameter_id] = 1
                                                          AND u.[boundary_id] = p.[partition_number]
LEFT JOIN sys.destination_data_spaces  AS dds WITH(NOLOCK) ON dds.[partition_scheme_id] = ps.[data_space_id]
                                                          AND dds.[destination_id] = p.[partition_number]
LEFT JOIN sys.data_spaces              AS fg  WITH(NOLOCK) ON fg.[data_space_id] = dds.[data_space_id]
LEFT JOIN (
    SELECT t.[index_id]
         , t.[partition_number]
         , [total_pages] = SUM(au.[total_pages])
         , [used_pages]  = SUM(au.[used_pages])
    FROM (
        SELECT [index_id]
             , [partition_number]
             , [partition_id]
        FROM sys.partitions WITH(NOLOCK)
        WHERE [object_id] = @ObjectID{0}
    ) AS t
    JOIN sys.allocation_units AS au WITH(NOLOCK) ON au.[container_id] = t.[partition_id]
    GROUP BY t.[index_id]
           , t.[partition_number]
) AS a ON a.[index_id] = p.[index_id]
      AND a.[partition_number] = p.[partition_number]
WHERE i.[object_id] = @ObjectID
    AND i.[type] NOT IN (3, 4)
ORDER BY i.[index_id], p.[partition_number]
";

    public static string PartitionsOf(ServerInfo serverInfo) => string.Format(Partitions, IsFrom(serverInfo, ServerVersion.Sql2016) ? @"
        UNION ALL
        SELECT [index_id]
             , [partition_number]
             , [partition_id]
        FROM sys.internal_partitions WITH(NOLOCK)
        WHERE [object_id] = @ObjectID" : string.Empty);

    internal static bool IsFrom(ServerInfo serverInfo, int version) => serverInfo.IsAzure || serverInfo.MajorVersion >= version;

    private const string Stats = @"     , StatsDate        = dd.[last_updated]
     , StatsRows        = dd.[rows]
     , RowsSampled      = dd.[rows_sampled]
     , Steps            = dd.[steps]
     , ModificationCounter = dd.[modification_counter]
";

    private const string StatsSource = @"OUTER APPLY sys.dm_db_stats_properties(i.[object_id], i.[index_id]) AS dd
";

    // Before 2008 R2 SP2 and 2012 SP1: only the date
    private const string StatsDate = @"     , StatsDate        = STATS_DATE(i.[object_id], i.[index_id])
     , StatsRows        = CAST(NULL AS BIGINT)
     , RowsSampled      = CAST(NULL AS BIGINT)
     , Steps            = CAST(NULL AS INT)
     , ModificationCounter = CAST(NULL AS BIGINT)
";

    // Since 2022 a columnstore may be ordered
    private const string KeyOrder = "ic.[key_ordinal]";
    private const string KeyOrColumnstoreOrder = "(ic.[key_ordinal] + ic.[column_store_order_ordinal])"; // One is always 0

    // Сompatibility: of the database; at 80 a function cannot be applied to every row
    public static string ObjectsOf(ServerInfo serverInfo, int limit, int compatibility) {
      bool isFullStats = serverInfo.IsFullStats && compatibility > 80;
      return string.Format(Objects, limit,
                           isFullStats ? Stats : StatsDate,
                           isFullStats ? StatsSource : string.Empty,
                           IsFrom(serverInfo, ServerVersion.Sql2022) ? KeyOrColumnstoreOrder : KeyOrder);
    }

    // Since 2014: full sizes of columnstore, with the rows not compressed yet and the marks of deleted ones. May be slow: read after the rest
    public const string ColumnstoreSizes = @"
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

SELECT ObjectID    = p.[object_id]
     , IndexID     = p.[index_id]
     , Size        = SUM(p.[reserved_page_count])
     , UnusedSpace = SUM(p.[reserved_page_count] - p.[used_page_count])
FROM sys.indexes AS i WITH(NOLOCK)
JOIN sys.dm_db_partition_stats AS p WITH(NOLOCK) ON p.[object_id] = i.[object_id]
                                                AND p.[index_id] = i.[index_id]
WHERE i.[type] IN (5, 6)
GROUP BY p.[object_id]
       , p.[index_id]
OPTION (MAXDOP 1)
";

  }

}
