using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.Core {

  // The scripts of an index: what runs on the server, by the kind of index, the action and the options
  [TestClass]
  public class IndexScriptTests {

    private static readonly ServerInfo Sql2022 = Server("16.0.1000");

    private static ServerInfo Server(string version, string edition = "Developer Edition (64-bit)") => new ServerInfo("S", "RTM", "", edition, version, true);

    [TestInitialize]
    public void Reset() => Options.Default = new Options();

    private static Index Rowstore(IndexOp op) => new Index {
      DatabaseName = "db", SchemaName = "dbo", ObjectName = "T", IndexName = "IX", IndexType = IndexType.NONCLUSTERED, FixType = op, PartitionNumber = 2
    };

    private static Index With(Index index, Action<Index> change) {
      change(index);
      return index;
    }

    // The script on one line
    private static string Script(Index index, ServerInfo server = null) => Line(index.GetQuery(server ?? Sql2022));
    private static string Line(string sql) => Regex.Replace(sql, @"\s+", " ");

    [TestMethod]
    public void Rebuild_ByTheDefaultOptions() {
      Assert.AreEqual("ALTER INDEX [IX] ON [dbo].[T] REBUILD PARTITION = ALL WITH (SORT_IN_TEMPDB = ON, PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, ONLINE = OFF, MAXDOP = 0);",
                      Script(Rowstore(IndexOp.REBUILD)));
      Assert.AreEqual("ALTER INDEX [IX] ON [dbo].[T] REBUILD PARTITION = 2 WITH (SORT_IN_TEMPDB = ON, ONLINE = OFF, MAXDOP = 0);",
                      Script(With(Rowstore(IndexOp.REBUILD), _ => _.IsPartitioned = true)));
      Assert.AreEqual("ALTER INDEX [IX] ON [dbo].[T] REBUILD PARTITION = 2 WITH (SORT_IN_TEMPDB = ON, MAXDOP = 0);",
                      Script(With(Rowstore(IndexOp.REBUILD), _ => _.IsPartitioned = true), Server("11.0.3000")), "2012 has no ONLINE for a partition");
      Assert.AreEqual("ALTER TABLE [dbo].[T] REBUILD PARTITION = ALL WITH (DATA_COMPRESSION = PAGE, ONLINE = OFF, MAXDOP = 0);",
                      Script(With(Rowstore(IndexOp.REBUILD_PAGE), _ => { _.IndexType = IndexType.HEAP; _.IsAllowCompression = true; })));
    }

    [TestMethod]
    public void Rebuild_ByTheOptions() {
      Options.Default = new Options {
        MaxDop = 4, FillFactor = 80, PadIndex = true, SortInTempDb = false, NoRecompute = NoRecompute.ON,
        Online = true, WaitAtLowPriority = true, MaxDuration = 3, AbortAfterWait = AbortAfterWait.SELF
      };
      Index index = With(Rowstore(IndexOp.REBUILD), _ => _.IsAllowOnlineRebuild = true);
      const string start = "ALTER INDEX [IX] ON [dbo].[T] REBUILD PARTITION = ALL WITH (SORT_IN_TEMPDB = OFF, PAD_INDEX = ON, FILLFACTOR = 80, STATISTICS_NORECOMPUTE = ON, ";
      Assert.AreEqual(start + "ONLINE = ON (WAIT_AT_LOW_PRIORITY (MAX_DURATION = 3 MINUTES, ABORT_AFTER_WAIT = SELF)), MAXDOP = 4);", Script(index));
      Assert.AreEqual(start + "ONLINE = ON, MAXDOP = 4);", Script(index, Server("11.0.3000")), "no WAIT_AT_LOW_PRIORITY before 2014");
      index.IsAllowOnlineRebuild = false;
      Assert.AreEqual(start + "ONLINE = OFF, MAXDOP = 4);", Script(index));
    }

    [TestMethod]
    public void OtherActions() {
      Assert.AreEqual("ALTER INDEX [IX] ON [dbo].[T] REORGANIZE PARTITION = ALL WITH (LOB_COMPACTION = ON);", Script(Rowstore(IndexOp.REORGANIZE)));
      Assert.AreEqual("ALTER INDEX [IX] ON [dbo].[T] DISABLE;", Script(Rowstore(IndexOp.DISABLE_INDEX)));
      Assert.AreEqual("DROP INDEX [IX] ON [dbo].[T];", Script(Rowstore(IndexOp.DROP_INDEX)));
      Assert.AreEqual("DROP TABLE [dbo].[T];", Script(Rowstore(IndexOp.DROP_TABLE)));
      Assert.AreEqual("TRUNCATE TABLE [dbo].[T];", Script(Rowstore(IndexOp.TRUNCATE_TABLE)));
      Assert.AreEqual("TRUNCATE TABLE [dbo].[T] WITH (PARTITIONS (2));", Script(With(Rowstore(IndexOp.TRUNCATE_TABLE), _ => _.IsPartitioned = true)));
      Assert.AreEqual("UPDATE STATISTICS [dbo].[T] [IX] WITH FULLSCAN;", Script(Rowstore(IndexOp.UPDATE_STATISTICS_FULL)));
      Assert.AreEqual("UPDATE STATISTICS [dbo].[T] [IX] WITH RESAMPLE, NORECOMPUTE;", Script(With(Rowstore(IndexOp.UPDATE_STATISTICS_RESAMPLE), _ => _.IsNoRecompute = true)));
      Options.Default = new Options { SampleStatsPercent = 25 };
      Assert.AreEqual("UPDATE STATISTICS [dbo].[T] [IX] WITH SAMPLE 25 PERCENT;", Script(Rowstore(IndexOp.UPDATE_STATISTICS_SAMPLE)));
      Assert.AreEqual("", Script(Rowstore(IndexOp.SKIP)), "a skipped index runs nothing");
      Assert.AreEqual("CREATE NONCLUSTERED INDEX [IX] ON [dbo].[T] ([a]) INCLUDE ([b]) WITH (SORT_IN_TEMPDB = ON, PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, ONLINE = OFF, MAXDOP = 0);",
                      Script(With(Rowstore(IndexOp.CREATE_INDEX), _ => { _.IndexType = IndexType.MISSING_INDEX; _.IndexColumns = "[a]"; _.IncludedColumns = "[b]"; })));
    }

    [TestMethod]
    public void Columnstore() {
      Index Columns(IndexOp op) => With(Rowstore(op), _ => { _.IndexType = IndexType.CLUSTERED_COLUMNSTORE; _.DataCompression = DataCompression.COLUMNSTORE; });
      Assert.AreEqual("ALTER INDEX [IX] ON [dbo].[T] REBUILD PARTITION = ALL WITH (DATA_COMPRESSION = COLUMNSTORE, MAXDOP = 0);", Script(Columns(IndexOp.REBUILD)));
      Assert.AreEqual("ALTER INDEX [IX] ON [dbo].[T] REBUILD PARTITION = ALL WITH (DATA_COMPRESSION = COLUMNSTORE_ARCHIVE, MAXDOP = 0);", Script(Columns(IndexOp.REBUILD_COLUMNSTORE_ARCHIVE)));
      Assert.AreEqual("ALTER INDEX [IX] ON [dbo].[T] REORGANIZE PARTITION = ALL;", Script(Columns(IndexOp.REORGANIZE)));
      Assert.AreEqual("ALTER INDEX [IX] ON [dbo].[T] REORGANIZE PARTITION = ALL WITH (COMPRESS_ALL_ROW_GROUPS = ON);", Script(Columns(IndexOp.REORGANIZE_COMPRESS_ALL_ROW_GROUPS)));
      StringAssert.StartsWith(Script(With(Rowstore(IndexOp.CREATE_COLUMNSTORE_INDEX), _ => _.IndexType = IndexType.HEAP)), "CREATE CLUSTERED COLUMNSTORE INDEX [CCL] ON [dbo].[T]");
    }

    [TestMethod]
    public void TheCreateScript() {
      Index index = With(Rowstore(IndexOp.REBUILD), _ => {
        _.IndexColumns = "[a]"; _.IncludedColumns = "[b]"; _.IsUnique = true; _.IsFiltered = true; _.FilterDefinition = "([a]>(0))"; _.FillFactor = 90; _.FileGroupName = "FG";
        _.DataCompression = DataCompression.NONE;
      });
      Assert.AreEqual("CREATE UNIQUE NONCLUSTERED INDEX [IX] ON [db].[dbo].[T] ([a]) INCLUDE ([b]) WHERE ([a]>(0)) WITH (FILLFACTOR = 90) ON [FG];", Line(index.GetCreateQuery()));
      index = With(Rowstore(IndexOp.REBUILD), _ => { _.IsPK = true; _.IndexColumns = "[a]"; _.IndexType = IndexType.CLUSTERED; _.DataCompression = DataCompression.PAGE; });
      Assert.AreEqual("ALTER TABLE [db].[dbo].[T] ADD CONSTRAINT [IX] PRIMARY KEY CLUSTERED ([a]) WITH (DATA_COMPRESSION = PAGE);", Line(index.GetCreateQuery()));
      Assert.IsNull(With(Rowstore(IndexOp.REBUILD), _ => _.IndexType = IndexType.HEAP).GetCreateQuery());
    }

  }

  // What is offered for an index after the scan
  [TestClass]
  public class FixChoiceTests {

    [TestInitialize]
    public void Reset() => Options.Default = new Options();

    private static IndexOp Choice(double fragmentation, Action<Index> change = null) {
      Index index = new Index { IndexType = IndexType.NONCLUSTERED, Fragmentation = fragmentation, IsAllowReorganize = true };
      change?.Invoke(index);
      IndexRules.UpdateFixType(new List<Index> { index });
      return index.FixType;
    }

    [TestMethod]
    public void TheThresholds_ChooseTheAction() {
      Assert.AreEqual("SKIP REORGANIZE REORGANIZE REBUILD", string.Join(" ", new[] { 14.9, 15, 29.9, 30 }.Select(_ => Choice(_))));
      Assert.AreEqual(IndexOp.REBUILD, Choice(20, _ => _.IsAllowReorganize = false), "one that cannot be reorganized");
      Assert.AreEqual(IndexOp.CREATE_INDEX, Choice(50, _ => _.IndexType = IndexType.MISSING_INDEX));
      Assert.AreEqual(IndexOp.REORGANIZE, Choice(20, _ => { _.IndexType = IndexType.CLUSTERED_COLUMNSTORE; _.IsAllowReorganize = false; }));
    }

    [TestMethod]
    public void TheOptions_ChooseTheKindOfRebuild() {
      Options.Default = new Options { Online = true, DataCompression = DataCompression.PAGE };
      Assert.AreEqual(IndexOp.REBUILD_ONLINE, Choice(50, _ => _.IsAllowOnlineRebuild = true));
      Assert.AreEqual(IndexOp.REBUILD, Choice(50));
      Assert.AreEqual(IndexOp.REBUILD_PAGE, Choice(50, _ => { _.IsAllowCompression = true; _.DataCompression = DataCompression.NONE; }));

      Options.Default = new Options { SecondOperation = IndexOp.UPDATE_STATISTICS_FULL };
      Assert.AreEqual(IndexOp.UPDATE_STATISTICS_FULL, Choice(50));
      Assert.AreEqual(IndexOp.UPDATE_STATISTICS_FULL, Choice(50, _ => _.IndexType = IndexType.CLUSTERED));

      // No rebuild in place of the statistics they do not have
      Assert.AreEqual(IndexOp.SKIP, Choice(50, _ => _.IndexType = IndexType.HEAP));
      Assert.AreEqual(IndexOp.SKIP, Choice(50, _ => _.IsPartitioned = true));
      Assert.AreEqual(IndexOp.SKIP, Choice(50, _ => _.IndexType = IndexType.CLUSTERED_COLUMNSTORE));
      Assert.AreEqual(IndexOp.SKIP, Choice(50, _ => _.IndexType = IndexType.NONCLUSTERED_COLUMNSTORE));
      Assert.AreEqual(IndexOp.CREATE_INDEX, Choice(50, _ => _.IndexType = IndexType.MISSING_INDEX));
      Assert.AreEqual(IndexOp.REORGANIZE, Choice(20, _ => _.IsPartitioned = true), "by the other operation");
    }

    [TestMethod]
    public void TheWorst_GoFirst() {
      Index[] indexes = {
        new Index { IndexName = "small", Fragmentation = 90, PagesCount = 10 }, new Index { IndexName = "reorganize", Fragmentation = 20, PagesCount = 100000 },
        new Index { IndexName = "big", Fragmentation = 40, PagesCount = 1000 }, new Index { IndexName = "skip", Fragmentation = 1, PagesCount = 900000 }
      };
      Assert.AreEqual("big small reorganize skip", string.Join(" ", IndexRules.OrderByPriority(indexes).Select(_ => _.IndexName)));
    }

    [TestMethod]
    public void DuplicatesAndOverlaps() {
      Index Ix(string name, string columns, string included = "", int table = 1) =>
        new Index { IndexName = name, DatabaseName = "db", ObjectId = table, IndexType = IndexType.NONCLUSTERED, IndexColumns = columns, IncludedColumns = included };

      List<Index> indexes = new List<Index> {
        Ix("a", "[x]", "[p], [q]"), Ix("b", "[x]", "[q], [p]"), Ix("c", "[x], [y]"), Ix("d", "[z]"), Ix("other table", "[x]", "[p], [q]", 2)
      };
      IndexRules.FindDuplicateIndexes(indexes);
      Assert.AreEqual("a:DUPLICATE:b b:DUPLICATE:a c:OVERLAP:a,b d:: other table::",
                      string.Join(" ", indexes.Select(_ => $"{_.IndexName}:{_.Warning}:{string.Join(",", (_.Duplicates ?? new List<Index>()).Select(d => d.IndexName))}")));
    }

    [TestMethod]
    public void Unused_IsWrittenAndHardlyRead() {
      Index Ix(long updates, long seeks) => new Index { IndexType = IndexType.NONCLUSTERED, TotalUpdates = updates, TotalSeeks = seeks };
      List<Index> indexes = new List<Index> { Ix(60000, 10), Ix(60000, 3000), Ix(50000, 0) };
      IndexRules.FindUnusedIndexes(indexes);
      Assert.AreEqual("UNUSED,,", string.Join(",", indexes.Select(_ => _.Warning)));
    }

  }

}
