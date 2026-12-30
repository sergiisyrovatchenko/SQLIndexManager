using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SQLIndexManager {

  public sealed class DatabaseRow : DiskRow {

    public int DatabaseId { get; set; }
    public string DatabaseName { get; set; }
    public string State { get; set; }
    public string RecoveryModel { get; set; }
    public string LogReuseWait { get; set; }
    public bool IsReadOnly { get; set; }
    public bool IsAutoClose { get; set; }
    public bool HasAccess { get; set; }
    public string Durability { get; set; }
    public string UserAccess { get; set; }
    internal int Compatibility;
    public DateTime CreatedAt { get; set; }

    public long? TotalSize { get; set; }
    public long? DataSize { get; set; }
    public long? DataUsedSize { get; set; }
    public long? LogSize { get; set; }
    public long? LogUsedSize { get; set; }

    public DateTime? FullBackupDate { get; private set; }
    public long? FullBackupSize { get; private set; }
    public DateTime? DiffBackupDate { get; private set; }
    public long? DiffBackupSize { get; private set; }
    public DateTime? LogBackupDate { get; private set; }
    public long? LogBackupSize { get; private set; }

    // Never replaced: an open row listens to them. The tabs of an open row are in this order
    public BindingList<DatabaseObject> Objects { get; } = new BindingList<DatabaseObject>();
    public BindingList<DatabaseIndex> Indexes { get; } = new BindingList<DatabaseIndex>();
    public BindingList<DatabaseFile> Files { get; } = new BindingList<DatabaseFile>();
    public BindingList<BiggestTile> Biggest { get; } = new BindingList<BiggestTile>(); // Of the objects and the indexes

    // The one last clicked on the map. Null: none
    internal DatabaseStorage Chosen { get; private set; }

    // By the tab they are on: those it has yet to go to, once it is looked at
    private readonly Dictionary<string, DatabaseStorage> _toFocus = new Dictionary<string, DatabaseStorage>();

    internal static string TabOf(DatabaseStorage row) => row is DatabaseIndex ? nameof(Indexes) : nameof(Objects);

    internal void Choose(DatabaseStorage row) => Chosen = _toFocus[TabOf(row)] = row;

    // Once: then the tab keeps its row by itself
    internal DatabaseStorage TakeChosen(string tab) {
      if (_toFocus.TryGetValue(tab, out DatabaseStorage row))
        _toFocus.Remove(tab);
      return row;
    }

    private bool _hasFiles; // Read already, though there may be none

    // One can look inside: USE of any other fails, or takes the only connection of a single user
    internal bool IsReadable => State == "ONLINE" && UserAccess != "SINGLE_USER" && HasAccess;

    // Read already, though there may be none
    internal bool HasObjects { get; private set; }

    internal void SetObjects(IEnumerable<DatabaseObject> objects, IEnumerable<DatabaseIndex> indexes) {
      List<DatabaseIndex> all = indexes.ToList();
      ILookup<int, DatabaseIndex> byObject = all.ToLookup(_ => _.ObjectId);
      List<DatabaseObject> read = objects.ToList();
      foreach (DatabaseObject o in read) {
        o.Indexes = byObject[o.ObjectId].ToList();
        o.Warning = o.Indexes.Max(_ => _.Warning);
      }

      Compare(read, HasObjects ? Objects : null, _ => _.ObjectId);
      Compare(all, HasObjects ? Indexes : null, _ => (_.ObjectId, _.IndexName));

      HasObjects = true;
      Fill(Objects, read);
      Fill(Indexes, all);
      Fill(Biggest, BiggestTile.Of(Objects, Indexes));
    }

    // The sizes of some have become known: the biggest first again
    internal void SortObjects() {
      Fill(Objects, Objects.OrderByDescending(_ => _.Size).ToList());
      Fill(Indexes, Objects.SelectMany(_ => _.Indexes.OrderByDescending(ix => ix.Size)).ToList());
      Fill(Biggest, BiggestTile.Of(Objects, Indexes));
    }

    // Read again when the row is opened
    internal void ForgetObjects() {
      if (!HasObjects) return;

      HasObjects = false;
      Chosen = null;
      _toFocus.Clear();
      Fill(Objects, new DatabaseObject[0]);
      Fill(Indexes, new DatabaseIndex[0]);
      Fill(Biggest, new BiggestTile[0]);
    }

    internal bool IsSame(DatabaseRow other) => DatabaseId == other.DatabaseId && DatabaseName == other.DatabaseName;

    // The list was read again. What is read after it stays as it was until then, but for a database that cannot be read any more
    internal void Renew(DatabaseRow read) {
      Previous = (DatabaseRow)MemberwiseClone();

      State         = read.State;
      RecoveryModel = read.RecoveryModel;
      LogReuseWait  = read.LogReuseWait;
      IsReadOnly    = read.IsReadOnly;
      IsAutoClose   = read.IsAutoClose;
      HasAccess     = read.HasAccess;
      Durability    = read.Durability;
      UserAccess    = read.UserAccess;
      Compatibility = read.Compatibility;
      CreatedAt     = read.CreatedAt;
      if (IsReadable) return;

      TotalSize = read.TotalSize;
      DataSize  = read.DataSize;
      LogSize   = read.LogSize;
      DataUsedSize = LogUsedSize = null;
      SetStats(null, null);
      Fill(Files, new DatabaseFile[0]);
      ForgetObjects();
    }

    internal void SetFiles(DatabaseSize size, IEnumerable<DatabaseFile> files) {
      TotalSize    = size.Total;
      DataSize     = size.Data;
      DataUsedSize = size.DataUsed;
      LogSize      = size.Log;
      LogUsedSize  = size.LogUsed;
      SetStats(size.Stats, this);
      Touch();
      List<DatabaseFile> read = files.ToList();
      Compare(read, _hasFiles ? Files : null, _ => _.FileName);
      foreach (DatabaseFile file in read)
        file.SetStats(file.Stats, file.Previous as DiskRow);
      _hasFiles = true;
      Fill(Files, read);
    }

    // The last one of each type
    internal void SetBackups(IEnumerable<DatabaseBackup> backups) {
      List<DatabaseBackup> sorted = backups.OrderByDescending(_ => _.FinishDate).ToList();
      DatabaseBackup Last(BackupType type) => sorted.Find(_ => _.BackupType == type);

      DatabaseBackup full = Last(BackupType.Full), diff = Last(BackupType.Differential), log = Last(BackupType.Log);
      FullBackupDate = full?.FinishDate;
      FullBackupSize = full?.BackupSize;
      DiffBackupDate = diff?.FinishDate;
      DiffBackupSize = diff?.BackupSize;
      LogBackupDate  = log?.FinishDate;
      LogBackupSize  = log?.BackupSize;
      Touch();
    }

    // Told of once, not with every item
    private static void Fill<T>(BindingList<T> list, IEnumerable<T> items) {
      list.RaiseListChangedEvents = false;
      list.Clear();
      foreach (T item in items)
        list.Add(item);
      list.RaiseListChangedEvents = true;
      list.ResetBindings();
    }

  }

  // Of all the files of a database
  internal sealed class DatabaseSize {
    public int DatabaseId;
    public long? Total, Data, DataUsed, Log, LogUsed;
    public FileStats Stats;
  }

  public sealed class DatabaseFile : DiskRow {

    private const int NoLimit = -1;

    internal int DatabaseId;
    internal bool IsPercentGrowth;
    internal int GrowthValue; // Percent or pages
    internal int MaxPages;
    internal FileStats Stats;

    public string FileName { get; set; }
    public string FilePath { get; set; }
    public string FileType { get; set; }
    public string FileGroupName { get; set; }
    public string FileState { get; set; }
    public bool IsReadOnly { get; set; }
    public long FileSize { get; set; }
    public long? UsedSize { get; set; }
    public long? FreeSize => FileSize - UsedSize;

    public string Growth => GrowthValue == 0 ? "None" : IsPercentGrowth ? $"{GrowthValue} %" : ((long)GrowthValue).FormatPages();
    public string MaxSize => MaxPages == NoLimit ? "Unlimited" : MaxPages == 0 ? "No growth" : ((long)MaxPages).FormatPages();

  }

  internal enum BackupType {
    Full,
    Differential,
    Log
  }

  internal sealed class DatabaseBackup {
    public string DatabaseName;
    public BackupType BackupType;
    public DateTime FinishDate;
    public long BackupSize;
  }

}
