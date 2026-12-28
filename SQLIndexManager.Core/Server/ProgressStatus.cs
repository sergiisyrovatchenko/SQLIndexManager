using System;
using System.Diagnostics;

namespace SQLIndexManager {

  public class ProgressStatus {

    public int Databases;
    public int DatabasesDone;
    public int Fixed;
    public string Database;
    public int Errors;
    public int Indexes;
    public int IndexesTotal;
    public long IndexesSize;
    public long SavedSpace; // By a fix

    public long TotalSize; // Of all that is chosen for a fix, before it
    public long UnusedSpace; // Found by a scan
    public Stopwatch Duration = Stopwatch.StartNew();

    // How much is done, 0 to 100: of a scan the databases and the indexes of the one it is at, of a fix the indexes
    public int Percent {
      get {
        double Part(int count) => IndexesTotal > 0 ? Math.Min(1.0, (double)count / IndexesTotal) : 0;
        double done = Database == null ? Part(Fixed) : Databases > 0 ? (DatabasesDone + Part(Indexes)) / Databases : 0;
        return (int)(Math.Min(1.0, done) * 100);
      }
    }

    // Sums over the indexes done, sizes before and milliseconds
    private double _n, _size, _time, _sizeSize, _sizeTime;

    public void AddDone(long size, long milliseconds) {
      _n++;
      _size += size;
      _time += milliseconds;
      _sizeSize += (double)size * size;
      _sizeTime += (double)size * milliseconds;
    }

    // The rest of a fix by those done: a time per page and one per index (least squares), for the big ones go first and size hardly
    // matters among the small. null: too few done. current: the size of the index it is at; one that takes too long is nearly done
    public TimeSpan? GetTimeLeft(long? current, TimeSpan currentTime) {
      if (_n < 2) return null;

      double spread = _n * _sizeSize - _size * _size;
      double perPage = spread > 0 ? Math.Max(0, (_n * _sizeTime - _size * _time) / spread) : 0;
      double perIndex = (_time - perPage * _size) / _n;
      if (perIndex < 0) {
        perIndex = 0;
        perPage = _time / _size;
      }

      int restCount = IndexesTotal - Fixed - (current == null ? 0 : 1);
      double rest = Math.Max(0, TotalSize - IndexesSize - (current ?? 0)) * perPage + Math.Max(0, restCount) * perIndex;
      double ofCurrent = current == null ? 0 : Math.Max(0, current.Value * perPage + perIndex - currentTime.TotalMilliseconds);
      return TimeSpan.FromMilliseconds(rest + ofCurrent);
    }

    // "20 / 1901", "1901" at the last one; null: none yet
    public string IndexesText => IndexesTotal == 0 ? null : Indexes == IndexesTotal ? $"{Indexes}" : $"{Indexes} / {IndexesTotal}";

    public ProgressStatus Snapshot() => (ProgressStatus)MemberwiseClone();

  }

}
