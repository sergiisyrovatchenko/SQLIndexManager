using System;
using System.Collections.Generic;
using System.Threading;

namespace SQLIndexManager {

  // How indexes are scanned and fixed. The setters keep a value that is out of its range as it was
  public class Options {

    private static readonly AsyncLocal<Options> _used = new AsyncLocal<Options>();

    // Those of the work being done (Use), else Default. They go with the work to other threads
    public static Options Current => _used.Value ?? Default;

    public static Options Default { get; set; } = new Options();

    public static T Use<T>(Options options, Func<T> work) {
      Options outer = _used.Value;
      _used.Value = options;
      try {
        return work();
      }
      finally {
        _used.Value = outer;
      }
    }

    public static void Use(Options options, Action work) => Use(options, () => {
      work();
      return true;
    });

    private IndexOp _skipOperation = IndexOp.IGNORE;
    private IndexOp _firstOperation = IndexOp.REORGANIZE;
    private IndexOp _secondOperation = IndexOp.REBUILD;
    private int _firstThreshold = 15;
    private int _secondThreshold = 30;
    private int _minIndexSize = 6;
    private int _preDescribeSize = 128;
    private int _maxIndexSize = 8192;
    private int _connectionTimeout = 15;
    private int _commandTimeout = 120;
    private int _maxDop;
    private int _fillFactor;
    private int _sampleStatsPercent = 100;
    private int _statsIgnoreHours = 24;
    private int _statsIgnoreSampledPercent = 95;
    private int _maxDuration = 1;
    private DataCompression _dataCompression = DataCompression.DEFAULT;
    private List<string> _includeSchemas = new List<string>();
    private List<string> _excludeSchemas = new List<string>();
    private List<string> _includeObject = new List<string>();
    private List<string> _excludeObject = new List<string>();

    public int ConnectionTimeout         { get => _connectionTimeout;         set => Set(ref _connectionTimeout, value, 0, 600); }
    public int CommandTimeout            { get => _commandTimeout;            set => Set(ref _commandTimeout, value, 0, 86400); }

    // What is done under the first threshold (IGNORE: such indexes are not looked for), from it on, from the second one on
    public IndexOp SkipOperation {
      get => _skipOperation;
      set => _skipOperation = value == IndexOp.NO_ACTION || value == IndexOp.IGNORE || IsOperation(value) ? value : _skipOperation;
    }
    public IndexOp FirstOperation        { get => _firstOperation;            set => _firstOperation = IsOperation(value) ? value : _firstOperation; }
    public IndexOp SecondOperation       { get => _secondOperation;           set => _secondOperation = IsOperation(value) ? value : _secondOperation; }

    // The second one may be set after the first: moved, not in the way
    public int FirstThreshold            { get => _firstThreshold;            set => UpdateThreshold(value, Math.Max(_secondThreshold, value + 1)); }
    public int SecondThreshold           { get => _secondThreshold;           set => UpdateThreshold(_firstThreshold, value); }

    // Megabytes. The fragmentation of those up to PreDescribeSize is read with the list, of the others one by one
    public int MinIndexSize              { get => _minIndexSize;              set => UpdateSize(value, _preDescribeSize, _maxIndexSize); }
    public int PreDescribeSize           { get => _preDescribeSize;           set => UpdateSize(_minIndexSize, value, _maxIndexSize); }
    public int MaxIndexSize              { get => _maxIndexSize;              set => UpdateSize(_minIndexSize, _preDescribeSize, value); }

    public int MaxDop                    { get => _maxDop;                    set => Set(ref _maxDop, value, 0, 64); }
    public int FillFactor                { get => _fillFactor;                set => Set(ref _fillFactor, value, 0, 100); }
    public int SampleStatsPercent        { get => _sampleStatsPercent;        set => Set(ref _sampleStatsPercent, value, 1, 100); }
    public int StatsIgnoreHours          { get => _statsIgnoreHours;          set => Set(ref _statsIgnoreHours, value, 1, 100); }
    public int StatsIgnoreSampledPercent { get => _statsIgnoreSampledPercent; set => Set(ref _statsIgnoreSampledPercent, value, 1, 99); }
    public int MaxDuration               { get => _maxDuration;               set => Set(ref _maxDuration, value, 1, 10); }

    public List<string> IncludeSchemas   { get => _includeSchemas;            set => _includeSchemas = value.RemoveInvalidTokens(); }
    public List<string> ExcludeSchemas   { get => _excludeSchemas;            set => _excludeSchemas = value.RemoveInvalidTokens(); }
    public List<string> ExcludeObject    { get => _excludeObject;             set => _excludeObject = value.RemoveInvalidTokens(); }
    public List<string> IncludeObject    { get => _includeObject;             set => _includeObject = value.RemoveInvalidTokens(); }

    public DataCompression DataCompression {
      get => _dataCompression;
      set => _dataCompression = value != DataCompression.COLUMNSTORE && value != DataCompression.COLUMNSTORE_ARCHIVE ? value : _dataCompression;
    }

    public bool StatsIgnoreHoursEnabled;
    public bool StatsIgnoreSampledPercentEnabled;
    public bool Online;
    public bool PadIndex;
    public bool SortInTempDb = true;
    public bool LobCompaction = true;
    public bool WaitAtLowPriority;
    public bool ScanHeap = true;
    public bool ScanClusteredIndex = true;
    public bool ScanNonClusteredIndex = true;
    public bool ScanClusteredColumnstore = true;
    public bool ScanNonClusteredColumnstore = true;
    public bool ScanMissingIndex;
    public bool IgnorePermissions = true;
    public bool IgnoreReadOnlyFL = true;
    public bool IgnoreHeapWithCompression;
    public bool ShowOnlyMore1000Rows;
    public NoRecompute NoRecompute = NoRecompute.DEFAULT;
    public AbortAfterWait AbortAfterWait = AbortAfterWait.NONE;
    public ScanMode ScanMode = ScanMode.LIMITED;

    // The lists are shared: they are replaced, never changed
    public Options Clone() => (Options)MemberwiseClone();

    public int ScanThreshold => SkipOperation == IndexOp.IGNORE ? FirstThreshold : 0;

    private static bool IsOperation(IndexOp op) => op == IndexOp.REBUILD || op == IndexOp.REORGANIZE || op.IsUpdateStatistics();

    private static void Set(ref int option, int value, int minimum, int maximum) {
      if (value.IsBetween(minimum, maximum))
        option = value;
    }

    private void UpdateThreshold(int first, int second) {
      Set(ref _firstThreshold, first, 1, 99);
      Set(ref _secondThreshold, second, 2, 100);

      if (_firstThreshold > _secondThreshold)
        _secondThreshold = _firstThreshold + 1;

      if (_firstThreshold == _secondThreshold) {
        if (_firstThreshold > 0)
          _firstThreshold -= 1;
        else
          _secondThreshold += 1;
      }
    }

    private void UpdateSize(int min, int pre, int max) {
      Set(ref _minIndexSize, min, 0, 255);
      Set(ref _preDescribeSize, pre, _minIndexSize, 256);
      Set(ref _maxIndexSize, max, 512, 524288);

      if (_minIndexSize > _preDescribeSize)
        _preDescribeSize = _minIndexSize + 1;
    }

  }

}
