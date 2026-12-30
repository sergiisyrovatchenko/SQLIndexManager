using System;

namespace SQLIndexManager {

  internal sealed class FileStats {

    public long SampleMs;
    public long ReadCount, ReadBytes, ReadStall;
    public long WriteCount, WrittenBytes, WriteStall;

  }

  public abstract class DiskRow : ComparedRow {

    private FileStats _stats;

    // In bytes
    public long? ReadSize { get; private set; }
    public long? WrittenSize { get; private set; }

    // Bytes a second
    public long? ReadRate { get; private set; }
    public long? WriteRate { get; private set; }

    // How long one waited for the disk on average, in milliseconds. Null too when there was nothing to wait for
    public double? ReadLatency { get; private set; }
    public double? WriteLatency { get; private set; }

    internal void SetStats(FileStats stats, DiskRow before) {
      FileStats last = before?._stats;
      _stats = stats;

      // The counters may have begun anew since: a restart, AUTO_CLOSE
      bool isKnown = stats != null && last != null && stats.SampleMs > last.SampleMs && stats.ReadBytes >= last.ReadBytes && stats.WrittenBytes >= last.WrittenBytes;
      long? Since(Func<FileStats, long> counter) => isKnown ? counter(stats) - counter(last) : (long?)null;
      long? Rate(long? bytes) => (long?)(bytes * 1000.0 / Since(_ => _.SampleMs));
      double? Latency(long? stall, long? count) => count > 0 ? Math.Round((double)stall.Value / count.Value, 1) : (double?)null;

      ReadSize     = Since(_ => _.ReadBytes);
      WrittenSize  = Since(_ => _.WrittenBytes);
      ReadRate     = Rate(ReadSize);
      WriteRate    = Rate(WrittenSize);
      ReadLatency  = Latency(Since(_ => _.ReadStall), Since(_ => _.ReadCount));
      WriteLatency = Latency(Since(_ => _.WriteStall), Since(_ => _.WriteCount));
    }

  }

}
