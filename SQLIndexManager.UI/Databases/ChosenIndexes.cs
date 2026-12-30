using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLIndexManager {

  // An index to be maintained: for the application it is its ids, the names are only for the log
  internal sealed class ChosenIndex {

    public string Database;
    public string SchemaName;
    public string ObjectName;
    public string IndexName;
    public int ObjectId;
    public int IndexId;
    public HashSet<int> Partitions; // Null: all of it

    public IEnumerable<IndexKey> Keys =>
      (Partitions?.Select(_ => (int?)_) ?? new int?[] { null }).Select(_ => new IndexKey { DatabaseName = Database, ObjectId = ObjectId, IndexId = IndexId, PartitionNumber = _ });

    // They are wanted whatever the options leave out: the small, the not fragmented
    public static Options WithoutLimits(Options options) {
      Options o = options.Clone();
      o.ExcludeSchemas = o.ExcludeObject = new List<string>();
      o.MinIndexSize = 0;
      o.MaxIndexSize = 524288;
      o.ScanHeap = o.ScanClusteredIndex = o.ScanNonClusteredIndex = o.ScanClusteredColumnstore = o.ScanNonClusteredColumnstore = true;
      o.ScanMissingIndex = o.IgnoreHeapWithCompression = false;
      o.IgnorePermissions = o.IgnoreReadOnlyFL = true;
      if (o.SkipOperation == IndexOp.IGNORE)
        o.SkipOperation = IndexOp.NO_ACTION; // Not left out, though nothing is proposed for it
      return o;
    }

    // All that was read with what is proposed. Of one whose fragmentation is not known nothing is
    public static List<Index> Describe(IEnumerable<Index> read) {
      List<Index> indexes = IndexRules.OrderByPriority(read);
      IndexRules.UpdateFixType(indexes);
      foreach (Index index in indexes.Where(_ => _.Fragmentation == null))
        index.FixType = IndexOp.SKIP;
      IndexRules.FindDuplicateIndexes(indexes);
      IndexRules.FindUnusedIndexes(indexes);
      return indexes;
    }

    public bool Has(Index index) => index.ObjectId == ObjectId && index.IndexId == IndexId && Partitions?.Contains(index.PartitionNumber) != false;

    public override string ToString() => $"[{Database}].[{SchemaName}].[{ObjectName}]{(IndexName == null ? null : $".[{IndexName}]")}{(Partitions == null ? null : $" ({string.Join(", ", Partitions.OrderBy(_ => _))})")}";

  }

  // What is chosen on a tab of databases, each index once wherever it is shown: whole or some of its partitions. A table is
  // chosen when all its indexes are
  internal sealed class ChosenIndexes {

    private sealed class Item {
      public DatabaseIndex Index;
      public Dictionary<int, long> Partitions; // Their pages by the number. Null: all of it
    }

    private readonly Dictionary<(string Database, int ObjectId, int IndexId), Item> _items = new Dictionary<(string, int, int), Item>();

    public event Action Changed;

    public int Count => _items.Count;

    public long Size => _items.Values.Sum(_ => _.Partitions?.Values.Sum() ?? _.Index.Size ?? 0);

    public List<ChosenIndex> ToList() => _items.Select(_ => new ChosenIndex {
      Database = _.Key.Database, ObjectId = _.Key.ObjectId, IndexId = _.Key.IndexId,
      SchemaName = _.Value.Index.SchemaName, ObjectName = _.Value.Index.ObjectName, IndexName = _.Value.Index.IndexName,
      Partitions = _.Value.Partitions == null ? null : new HashSet<int>(_.Value.Partitions.Keys)
    }).ToList();

    private static (string, int, int) KeyOf(string database, DatabaseIndex index) => (database, index.ObjectId, index.IndexId);

    // Null: a part of it
    public bool? StateOf(string database, DatabaseIndex index) => !_items.TryGetValue(KeyOf(database, index), out Item item) ? false : item.Partitions == null ? true : (bool?)null;

    public bool? StateOf(string database, DatabaseObject table) {
      bool? all = null;
      bool isFirst = true;
      foreach (DatabaseIndex index in table.Indexes.Where(_ => _.CanBeMaintained)) {
        bool? state = StateOf(database, index);
        if (state == null || (!isFirst && state != all)) return null;
        (all, isFirst) = (state, false);
      }
      return all ?? false;
    }

    public bool StateOf(string database, DatabaseIndex index, int partition) =>
      _items.TryGetValue(KeyOf(database, index), out Item item) && item.Partitions?.ContainsKey(partition) != false;

    public void Choose(string database, IEnumerable<DatabaseIndex> indexes, bool isChosen) {
      foreach (DatabaseIndex index in indexes.Where(_ => _.CanBeMaintained)) {
        if (isChosen)
          _items[KeyOf(database, index)] = new Item { Index = index };
        else
          _items.Remove(KeyOf(database, index));
      }
      Changed?.Invoke();
    }

    // all: the partitions of the index. When each that can be is chosen, it is the index itself
    public void Choose(string database, DatabaseIndex index, IEnumerable<int> partitions, bool isChosen, IEnumerable<DatabasePartition> all) {
      if (!index.CanBeMaintained) return;

      Dictionary<int, long> pages = all.Where(_ => _.CanBeMaintained).ToDictionary(_ => _.PartitionNumber, _ => _.Size ?? 0);
      Dictionary<int, long> chosen = !_items.TryGetValue(KeyOf(database, index), out Item item) ? new Dictionary<int, long>()
                                   : new Dictionary<int, long>(item.Partitions ?? pages);
      foreach (int partition in partitions.Where(pages.ContainsKey)) {
        if (isChosen)
          chosen[partition] = pages[partition];
        else
          chosen.Remove(partition);
      }

      if (chosen.Count == 0)
        _items.Remove(KeyOf(database, index));
      else
        _items[KeyOf(database, index)] = new Item { Index = index, Partitions = pages.Keys.All(chosen.ContainsKey) ? null : chosen };
      Changed?.Invoke();
    }

    // The indexes of a database were read again: those that are gone, or cannot be maintained any more, are chosen no longer
    public void Retain(string database, IEnumerable<DatabaseIndex> read) {
      Dictionary<(string, int, int), DatabaseIndex> byKey = read.Where(_ => _.CanBeMaintained).ToDictionary(_ => KeyOf(database, _));
      foreach ((string Database, int ObjectId, int IndexId) key in _items.Keys.Where(_ => _.Database == database).ToList()) {
        if (byKey.TryGetValue(key, out DatabaseIndex index))
          _items[key].Index = index;
        else
          _items.Remove(key);
      }
      Changed?.Invoke();
    }

    public void Forget(string database) {
      foreach (var key in _items.Keys.Where(_ => _.Database == database).ToList())
        _items.Remove(key);
      Changed?.Invoke();
    }

  }

}
