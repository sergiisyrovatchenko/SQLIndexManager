using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLIndexManager {

  // What is told of the indexes read and what is proposed for each, by the options. Nothing is asked of the server
  public static class IndexRules {

    // Those worth showing, the most important first, with their operation and warning
    public static List<Index> FindFragmented(IEnumerable<Index> scanned) {
      Options o = Options.Current;

      List<Index> indexes = OrderByPriority(scanned.Where(_ => _.Fragmentation >= o.ScanThreshold && HasSizeOf(_, o)));

      UpdateFixType(indexes);
      FindDuplicateIndexes(indexes);
      FindUnusedIndexes(indexes);
      indexes.RemoveAll(_ => HasGoodStatistics(_, o));

      return indexes;
    }

    public static bool HasSizeOf(Index ix, Options o) => ix.PagesCount >= o.MinIndexSize.PageSize() && ix.PagesCount <= o.MaxIndexSize.PageSize();

    // Its statistics would be updated, but it was done lately or from enough rows: each only when it is switched on
    private static bool HasGoodStatistics(Index ix, Options o) =>
      ix.IndexStats != null && ix.FixType.IsUpdateStatistics()
      && ((o.StatsIgnoreHoursEnabled && (DateTime.UtcNow - ix.IndexStats.Value).TotalHours < o.StatsIgnoreHours)
          || (o.StatsIgnoreSampledPercentEnabled && ix.StatsSampled > o.StatsIgnoreSampledPercent));

    public static void FindUnusedIndexes(List<Index> indexes) {
      foreach (Index ix in indexes.Where(
                  _ => !_.IsPartitioned
                    && _.Warning == null
                    && _.TotalUpdates > 50000
                    && (_.TotalScans ?? 0) + (_.TotalSeeks ?? 0) < (_.TotalUpdates ?? 0) / 20
                    && (_.IsBTree || _.IndexType == IndexType.HEAP))) {
        ix.Warning = WarningType.UNUSED;
      }
    }

    public static void FindDuplicateIndexes(List<Index> indexes) {
      var data = indexes.Where(_ => !_.IsPartitioned
                                 && _.Warning == null
                                 && _.IsBTree)
                        .GroupBy(_ => new { _.DatabaseName, _.ObjectId })
                        .Select(_ => new { _.Key.DatabaseName, _.Key.ObjectId, Indexes = _.ToList() })
                        .Where(_ => _.Indexes.Count > 1);

      foreach (var item in data) {
        Dictionary<Index, string> sortedIncluded = item.Indexes.ToDictionary(_ => _, _ => _.IncludedColumns.Sort());

        bool IsDuplicate(Index a, Index b) => a.IndexColumns == b.IndexColumns && sortedIncluded[a] == sortedIncluded[b];

        bool IsOverlap(Index a, Index b) {
          int len = Math.Min(a.IndexColumns.Length, b.IndexColumns.Length);
          return string.CompareOrdinal(a.IndexColumns, 0, b.IndexColumns, 0, len) == 0;
        }

        foreach (Index a in item.Indexes) {
          if (a.Warning != null) continue;
          foreach (Index b in item.Indexes) {
            if (a != b && b.Warning == null && IsDuplicate(a, b))
              a.Warning = b.Warning = WarningType.DUPLICATE;
          }
        }

        foreach (Index a in item.Indexes) {
          foreach (Index b in item.Indexes) {
            if (a != b && b.Warning == null && IsOverlap(a, b))
              b.Warning = WarningType.OVERLAP;
          }
        }

        foreach (Index a in item.Indexes.Where(_ => _.Warning == WarningType.DUPLICATE || _.Warning == WarningType.OVERLAP)) {
          a.Duplicates = item.Indexes.Where(b => a != b && (a.Warning == WarningType.DUPLICATE ? IsDuplicate(a, b) : IsOverlap(a, b)))
                                     .ToList();
        }
      }
    }

    private static IndexOp CorrectIndexOp(IndexOp op, Index ix, Options o) {
      if (op == IndexOp.NO_ACTION || op == IndexOp.IGNORE || (ix.IsColumnstore && ix.Fragmentation == 0))
        return IndexOp.SKIP;

      if (ix.IndexType == IndexType.MISSING_INDEX)
        return IndexOp.CREATE_INDEX;

      if (op == IndexOp.REORGANIZE && (ix.IsAllowReorganize || ix.IsColumnstore))
        return IndexOp.REORGANIZE;

      if (op == IndexOp.REBUILD && !ix.IsColumnstore && ix.IsAllowCompression && ix.DataCompression != o.DataCompression) {
        switch (o.DataCompression) {
          case DataCompression.NONE: return IndexOp.REBUILD_NONE;
          case DataCompression.ROW:  return IndexOp.REBUILD_ROW;
          case DataCompression.PAGE: return IndexOp.REBUILD_PAGE;
        }
      }

      // A heap, a columnstore and a partitioned index have none that is updated here: a rebuild is not what was asked for
      if (op.IsUpdateStatistics())
        return !ix.IsPartitioned && ix.IsBTree ? op : IndexOp.SKIP;

      return o.Online && ix.IsAllowOnlineRebuild ? IndexOp.REBUILD_ONLINE : IndexOp.REBUILD;
    }

    public static List<Index> OrderByPriority(IEnumerable<Index> indexes) {
      Options o = Options.Current;

      return indexes.OrderBy(_ => _.Fragmentation < o.FirstThreshold && o.SkipOperation != o.FirstOperation
                                    ? 3
                                    : _.Fragmentation < o.SecondThreshold && o.FirstOperation != o.SecondOperation
                                        ? 2 : 1)
                    .ThenByDescending(_ => (_.Fragmentation + 0.1) * _.PagesCount)
                    .ToList();
    }

    public static void UpdateFixType(List<Index> indexes) {
      Options o = Options.Current;
      foreach (Index ix in indexes)
        ix.FixType = CorrectIndexOp(ix.Fragmentation < o.FirstThreshold ? o.SkipOperation : ix.Fragmentation < o.SecondThreshold ? o.FirstOperation : o.SecondOperation, ix, o);
    }

    internal static bool IsUpdateStatistics(this IndexOp op) =>
      op == IndexOp.UPDATE_STATISTICS_FULL || op == IndexOp.UPDATE_STATISTICS_RESAMPLE || op == IndexOp.UPDATE_STATISTICS_SAMPLE;

  }

}
