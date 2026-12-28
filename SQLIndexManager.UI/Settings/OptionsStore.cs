using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SQLIndexManager {

  // The options in the settings, a key for each ("options.MaxDop"); one that cannot be read keeps its default
  public static class OptionsStore {

    private const string Prefix = "options.";

    public static Options Load(UserSettings settings) {
      Options options = new Options();
      foreach (Member member in Member.Of(typeof(Options))) {
        if (settings.Get(Prefix + member.Name, null) is string text && Parse(text, member.Type) is object value)
          member.Set(options, value);
      }
      return options;
    }

    public static void Save(UserSettings settings, Options options) {
      foreach (Member member in Member.Of(typeof(Options)))
        settings.Set(Prefix + member.Name, Format(member.Get(options)));
    }

    private static string Format(object value) {
      if (value is bool flag) return flag ? "1" : "0";
      if (value is List<string> list) return string.Join("\n", list);
      return Convert.ToString(value, CultureInfo.InvariantCulture);
    }

    // null: it cannot be read
    private static object Parse(string text, Type type) {
      if (type == typeof(bool))
        return text == "1" ? true : text == "0" ? false : (object)null;
      if (type == typeof(int))
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) ? number : (object)null;
      if (type.IsEnum)
        return Enum.IsDefined(type, text) ? Enum.Parse(type, text) : null;
      return text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).ToList();
    }

  }

}
