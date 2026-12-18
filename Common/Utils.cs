using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace SQLIndexManager {

  public static class Utils {

    // The server, when known, goes into the error report
    public static void ShowErrorFrom(Exception e, string message = "Error", ServerInfo serverInfo = null) {
      Output.Current.Add($"{message}: {e.Source}", e.Message);
      using (ErrorBox errorBox = new ErrorBox(e, serverInfo)) {
        errorBox.ShowDialog();
      }
    }

    private static readonly ConcurrentDictionary<Enum, string> _descriptions = new ConcurrentDictionary<Enum, string>();

    public static string Description(this Enum value) {
      if (_descriptions.TryGetValue(value, out string description))
        return description;

      var da = (DescriptionAttribute[])(value.GetType().GetField(value.ToString())).GetCustomAttributes(typeof(DescriptionAttribute), false);
      description = da.Length > 0 ? da[0].Description : value.ToString();
      _descriptions.TryAdd(value, description);
      return description;
    }

    private static readonly string[] _indexOpDescriptions = BuildIndexOpDescriptions();

    private static string[] BuildIndexOpDescriptions() {
      IndexOp[] values = (IndexOp[])Enum.GetValues(typeof(IndexOp));
      string[] descriptions = new string[values.Max(_ => (int)_) + 1];

      foreach (IndexOp value in values)
        descriptions[(int)value] = ((Enum)value).Description();

      return descriptions;
    }

    public static string Description(this IndexOp value) {
      int i = (int)value;
      return i >= 0 && i < _indexOpDescriptions.Length && _indexOpDescriptions[i] != null
               ? _indexOpDescriptions[i]
               : ((Enum)value).Description();
    }

    private static class EnumDescriptions<T> {

      public static readonly Dictionary<string, T> Values = Build();

      private static Dictionary<string, T> Build() {
        Dictionary<string, T> values = new Dictionary<string, T>();
        foreach (var field in typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static)) {
          string key = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute
                          ? attribute.Description
                          : field.Name;

          if (key != null && !values.ContainsKey(key))
            values.Add(key, (T)field.GetValue(null));
        }
        return values;
      }

    }

    public static T ToEnum<T>(this object value) {
      return (T)Enum.Parse(typeof(T), value.ToString(), true);
    }

    public static T GetValueFromDescription<T>(string description) {
      var type = typeof(T);
      if (!type.IsEnum) throw new InvalidOperationException();
      return description != null && EnumDescriptions<T>.Values.TryGetValue(description, out T value) ? value : default(T);
    }

    public static string OnOff(this bool value) {
      return value ? "ON" : "OFF";
    }

    public static bool IsBetween(this int value, int minimum, int maximum) {
      return value >= minimum && value <= maximum;
    }

    public static string Sort(this string value) {
      if (string.IsNullOrEmpty(value))
        return string.Empty;

      return string.Concat(value.Replace("], ", "],").Split(',').OrderBy(_ => _));
    }

    public static string Left(this string value, int maxLength) {
      if (string.IsNullOrEmpty(value))
        return value;

      maxLength = Math.Abs(maxLength);
      return value.Length <= maxLength ? value : value.Substring(0, maxLength);
    }

    public static List<string> RemoveInvalidTokens(this List<string> value) {
      List<string> items = new List<string>();
      foreach (string item in value) {
        string t = item.Replace("'", "").Trim();
        if (!string.IsNullOrEmpty(t))
          items.Add(t);
      }
      return items;
    }

    public static string ToQuota(this string value) {
      return $"[{value?.Replace("[", "[[").Replace("]", "]]")}]";
    }

    public static string Truncate(this string value, int maxLength) {
      if (string.IsNullOrEmpty(value)) return value;
      return value.Length <= maxLength ? value : value.Substring(0, maxLength);
    }

    public static int PageSize(this int val) {
      return val * 1024 / 8;
    }

    public static string FormatSize(this decimal val) {
      decimal aval = Math.Abs(val);
      string dimension = "KB";

      if (aval > 1024 * 1024 * 1024) {
        val = val / 1024 / 1024 / 1024;
        dimension = "TB";
      }
      else if (aval > 1024 * 1024) {
        val = val / 1024 / 1024;
        dimension = "GB";
      }
      else if (aval > 1024) {
        val = val / 1024;
        dimension = "MB";
      }

      return $"{ (val.ToString(val - Math.Truncate(val) == 0 ? "N0" : "N2")) } {dimension}";
    }

    public static string FormatMbSize(this int val) {
      decimal value = val;
      string dimension = "MB";

      if (value > 1000) {
        value = value / 1024;
        dimension = "GB";
      }

      return $"{ (value.ToString(value - Math.Truncate(value) == 0 ? "N0" : "N2")) } {dimension}";
    }

  }

}