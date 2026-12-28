using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace SQLIndexManager {

  // A key=value file in AppInfo.DataFolder, values in base64. Only the changed keys are written over the file of now, under a mutex
  // and through a temp file: neither another instance nor a crash loses anything. One that cannot be read is left as it is
  public sealed class UserSettings {

    private readonly string _filePath;
    private readonly Dictionary<string, string> _values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _dirty = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    // In-memory settings that are never saved (the tests)
    public UserSettings() : this(null) { }

    // Read from the file (none yet: empty, the defaults)
    public UserSettings(string filePath) {
      _filePath = filePath;
      if (filePath != null)
        ReadInto(filePath, _values);
    }

    // Reads the file into target; true when it was read (or does not exist), false when it could not be
    private static bool ReadInto(string filePath, Dictionary<string, string> target) {
      for (int attempt = 0; ; attempt++) {
        try {
          if (!File.Exists(filePath)) return true;

          foreach (string line in File.ReadAllLines(filePath)) {
            int i = line.IndexOf('=');
            if (i <= 0) continue;

            try {
              target[line.Substring(0, i)] = Encoding.UTF8.GetString(Convert.FromBase64String(line.Substring(i + 1)));
            }
            catch (FormatException) { }
          }
          return true;
        }
        catch (IOException) when (attempt < 3) { Thread.Sleep(50); } // The other instance is writing it right now
        catch (Exception ex) when (IsFileError(ex)) { Log("read", ex); return false; }
      }
    }

    public void Save() {
      if (_filePath == null || _dirty.Count == 0) return;

      Mutex mutex;
      try {
        mutex = new Mutex(false, MutexName(_filePath));
      }
      catch (UnauthorizedAccessException) { // Another user's instance made it: saved unguarded
        Write();
        return;
      }

      using (mutex) {
        try {
          if (!mutex.WaitOne(2000)) { // Kept dirty: the next save writes it
            Log("save", new TimeoutException("Another instance holds the settings file."));
            return;
          }
        }
        catch (AbandonedMutexException) { } // The other instance died while saving: the mutex is ours now

        try {
          Write();
        }
        finally {
          mutex.ReleaseMutex();
        }
      }
    }

    private void Write() {
      string temp = $"{_filePath}.{Guid.NewGuid():N}.tmp";

      try {
        // What is on disk now (another instance may have saved since we loaded), with our changes on top
        Dictionary<string, string> merged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!ReadInto(_filePath, merged)) return; // Unreadable right now: better to keep the file than to replace it with less

        foreach (string key in _dirty)
          merged[key] = _values[key];

        StringBuilder sb = new StringBuilder();
        foreach (KeyValuePair<string, string> kv in merged)
          sb.Append(kv.Key).Append('=').AppendLine(Convert.ToBase64String(Encoding.UTF8.GetBytes(kv.Value)));

        File.WriteAllText(temp, sb.ToString());
        if (File.Exists(_filePath))
          File.Replace(temp, _filePath, null);
        else
          File.Move(temp, _filePath);

        foreach (KeyValuePair<string, string> kv in merged) // Adopt the other instance's changes too
          _values[kv.Key] = kv.Value;

        _dirty.Clear();
      }
      catch (Exception ex) when (IsFileError(ex)) {
        Log("save", ex);
      }
      finally {
        try {
          File.Delete(temp); // Left over only when the write failed
        }
        catch (Exception ex) when (IsFileError(ex)) { }
      }
    }

    // One mutex per settings file for all sessions on the machine: the path folded into a name (it cannot have a '\')
    private static string MutexName(string filePath) {
      uint hash = 2166136261u; // FNV-1a: stable across processes and bitness, unlike string.GetHashCode
      foreach (char c in filePath.ToUpperInvariant())
        hash = unchecked((hash ^ c) * 16777619u);

      return $@"Global\SQLIndexManager.settings.{hash:x8}";
    }

    private static bool IsFileError(Exception ex) => ex is IOException || ex is UnauthorizedAccessException;

    private static void Log(string what, Exception ex) => Output.Add($"Failed to {what} settings", ex.Message);

    public string Get(string key, string defaultValue = "") => _values.TryGetValue(key, out string v) ? v : defaultValue;

    // "1,2,3"; null: not all of them are numbers
    internal static int[] Ints(string value) {
      int[] numbers = value.Split(',').Select(_ => int.TryParse(_, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) ? number : int.MinValue).ToArray();
      return numbers.Contains(int.MinValue) ? null : numbers;
    }

    public void Set(string key, string value) {
      value = value ?? string.Empty;
      if (_values.TryGetValue(key, out string old) && old == value) return;

      _values[key] = value;
      _dirty.Add(key);
    }

  }

}
