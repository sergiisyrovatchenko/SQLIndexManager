using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace SQLIndexManager {

  // How a value differs from the one before the refresh
  internal enum Change {
    None,
    More,
    Less,
    Other // Not a number: a text, a date, a flag
  }

  // A row that remembers what it was before the last refresh. Compared only when a cell is painted: of thousands of rows a few are seen
  public abstract class ComparedRow {

    private ComparedRow _previous;

    // Null: it was not there, or was never refreshed. Only one step back is kept
    internal ComparedRow Previous {
      get => _previous;
      set {
        _previous = value;
        IsNew = false;
        if (value != null)
          value._previous = null;
        Touch();
      }
    }

    // It came with the last refresh: nothing to compare with, all of it is news
    internal bool IsNew { get; private set; }

    internal void MarkNew() {
      IsNew = true;
      Touch();
    }

    // How long a change is seen
    internal static readonly TimeSpan FadeTime = TimeSpan.FromSeconds(3);

    internal DateTime ComparedAt;

    // More of it has just been read
    internal void Touch() => ComparedAt = DateTime.UtcNow;

    // 1: just now, 0: faded
    internal double Freshness => Previous == null && !IsNew ? 0 : Math.Max(0, Math.Min(1, 1 - (DateTime.UtcNow - ComparedAt).TotalSeconds / FadeTime.TotalSeconds));

    private static readonly ConcurrentDictionary<(Type, string), PropertyInfo> Properties = new ConcurrentDictionary<(Type, string), PropertyInfo>();

    private PropertyInfo InfoOf(string property) => Properties.GetOrAdd((GetType(), property), _ => _.Item1.GetProperty(_.Item2));

    // value: that of the property now
    internal Change ChangeOf(string property, object value) {
      if (Previous == null || !(InfoOf(property) is PropertyInfo info)) return Change.None;

      object before = info.GetValue(Previous);
      Type type = Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType;
      if (type == typeof(long) || type == typeof(int) || type == typeof(double)) {
        int sign = Convert.ToDecimal(value ?? 0).CompareTo(Convert.ToDecimal(before ?? 0)); // Nothing known of it is nothing: a table not used yet
        return sign > 0 ? Change.More : sign < 0 ? Change.Less : Change.None;
      }
      return Equals(before, value) || (before as string ?? string.Empty) == (value as string ?? string.Empty) && type == typeof(string) ? Change.None : Change.Other;
    }

    // Gives the rows read again those they were before; the others are new. Before: null when they are read for the first time
    internal static void Compare<T, TKey>(IEnumerable<T> rows, IEnumerable<T> before, Func<T, TKey> key) where T : ComparedRow {
      if (before == null) return;

      Dictionary<TKey, T> byKey = new Dictionary<TKey, T>();
      foreach (T row in before)
        byKey[key(row)] = row;

      foreach (T row in rows) {
        if (byKey.TryGetValue(key(row), out T previous))
          row.Previous = previous;
        else
          row.MarkNew();
      }
    }

  }

}
