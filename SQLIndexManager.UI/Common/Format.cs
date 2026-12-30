using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace SQLIndexManager {

  public static class Format {

    private static readonly Dictionary<IndexOp, string> Operations =
      ((IndexOp[])Enum.GetValues(typeof(IndexOp))).ToDictionary(_ => _, _ => typeof(IndexOp).GetField(_.ToString()).GetCustomAttribute<DescriptionAttribute>().Description);

    public static string Description(this IndexOp op) => Operations[op];

    public static IndexOp Operation(string description) => Operations.First(_ => _.Value == description).Key;

    public static string When(DateTime time, DateTime now) {
      CultureInfo culture = CultureInfo.InvariantCulture;
      TimeSpan ago = now - time;
      if (ago < TimeSpan.FromMinutes(1)) return "Just now";
      if (ago < TimeSpan.FromHours(1)) return $"{(int)ago.TotalMinutes} min ago";

      int days = (now.Date - time.Date).Days;
      if (days == 0) return $"{(int)ago.TotalHours} h ago";
      if (days == 1) return "Yesterday, " + time.ToString("HH:mm", culture);
      if (days < 7) return $"{days} days ago";
      return time.ToString(time.Year == now.Year ? "d MMM" : "d MMM yyyy", culture);
    }

    // "01:02:03", days in the hours
    public static string Time(TimeSpan time) => $"{(int)time.TotalHours:00}:{time:mm\\:ss}";

    // How long an index took: "05:00.000", the hours only when there are any: "1:05:00.000"
    public static string Duration(TimeSpan time) => $"{(time.TotalHours < 1 ? null : $"{(int)time.TotalHours}:")}{time:mm\\:ss\\.fff}";

    // "128 MB", "8 GB"
    public static string Megabytes(int value) => value > 1000 ? $"{Number(value / 1024m)} GB" : $"{Number(value)} MB";

    // "0.5 KB", "12.3 MB"
    public static string Bytes(long bytes) {
      string[] units = { "KB", "MB", "GB" };
      decimal value = bytes / 1024m;
      int unit = 0;
      for (; value >= 1024 && unit < units.Length - 1; unit++)
        value /= 1024;
      return $"{value:N1} {units[unit]}";
    }

    private static string Number(decimal value) => value.ToString(value == Math.Truncate(value) ? "N0" : "N2");

  }

}
