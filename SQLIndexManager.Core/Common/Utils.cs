using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLIndexManager {

  public static class Utils {

    public static string OnOff(this bool value) => value ? "ON" : "OFF";

    public static bool IsBetween(this int value, int minimum, int maximum) => value >= minimum && value <= maximum;

    public static string Sort(this string value) =>
      string.IsNullOrEmpty(value) ? string.Empty : string.Concat(value.Replace("], ", "],").Split(',').OrderBy(_ => _));

    public static List<string> RemoveInvalidTokens(this List<string> value) =>
      value.Select(_ => _.Replace("'", "").Trim()).Where(_ => _.Length > 0).ToList();

    public static string ToQuota(this string value) => $"[{value?.Replace("[", "[[").Replace("]", "]]")}]";

    public static string Truncate(this string value, int maxLength) =>
      string.IsNullOrEmpty(value) || value.Length <= maxLength ? value : value.Substring(0, maxLength);

    public static int PageSize(this int val) => val * 1024 / 8;

    public static string FormatPages(this long pages) {
      decimal val = pages * 8m;
      string[] units = { "KB", "MB", "GB", "TB" };
      int unit = 0;
      while (Math.Abs(val) > 1024 && unit < units.Length - 1) {
        val /= 1024;
        unit++;
      }

      return $"{val.ToString(val == Math.Truncate(val) ? "N0" : "N2")} {units[unit]}";
    }

  }

}
