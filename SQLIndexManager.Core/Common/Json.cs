using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace SQLIndexManager {

  // The public fields and properties of an object as JSON: texts, numbers, flags, names of enums, lists of texts
  // Read strictly: a name that is not known or a value that does not fit is said, not passed over
  internal static class Json {

    // Comments are allowed, though JSON knows none: // to the end of the line, not within a text
    public static XElement Parse(string json) {
      json = Regex.Replace(json ?? string.Empty, @"(""(?:\\.|[^""\\])*"")|//[^\r\n]*", "$1");
      try {
        using (XmlDictionaryReader reader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(json), XmlDictionaryReaderQuotas.Max))
          return XElement.Load(reader);
      }
      catch (XmlException ex) {
        throw new ArgumentException($"The settings are not JSON: {ex.Message}");
      }
    }

    public static string Write(Action<XmlDictionaryWriter> write) {
      using (MemoryStream stream = new MemoryStream()) {
        using (XmlDictionaryWriter writer = JsonReaderWriterFactory.CreateJsonWriter(stream, Encoding.UTF8, false, true)) {
          writer.WriteStartElement("root");
          writer.WriteAttributeString("type", "object");
          write(writer);
          writer.WriteEndElement();
        }
        return Encoding.UTF8.GetString(stream.ToArray());
      }
    }

    // In the order of the members, not of the text: a setter checks its value against the ones before it, and a hashtable of PowerShell has no order
    public static void Fill(object target, IEnumerable<XElement> values) {
      Member[] members = Member.Of(target.GetType());
      int PositionOf(XElement value) => Array.FindIndex(members, _ => string.Equals(_.Name, value.Name.LocalName, StringComparison.OrdinalIgnoreCase));

      foreach (XElement value in values.OrderBy(PositionOf)) { // -1, the unknown ones, first
        int position = PositionOf(value);
        Member member = position >= 0 ? members[position] : throw new ArgumentException($"Unknown setting \"{value.Name.LocalName}\"");
        object wanted = Read(value, member);
        member.Set(target, wanted);

        // The object checks its ranges by itself
        if (!(wanted is List<string>) && !Equals(member.Get(target), wanted))
          throw new ArgumentException($"{member.Name}: {value.Value} is not allowed");
      }
    }

    public static void Write(XmlDictionaryWriter writer, object source, Type type) {
      foreach (Member member in Member.Of(type)) {
        object value = member.Get(source);
        if (value == null) continue;

        writer.WriteStartElement(member.Name);
        if (value is List<string> list) {
          writer.WriteAttributeString("type", "array");
          foreach (string item in list)
            writer.WriteElementString("item", item);
        }
        else {
          writer.WriteAttributeString("type", value is bool ? "boolean" : value is int ? "number" : "string");
          writer.WriteString(value is bool flag ? (flag ? "true" : "false") : Convert.ToString(value, CultureInfo.InvariantCulture));
        }
        writer.WriteEndElement();
      }
    }

    private static object Read(XElement value, Member member) {
      string kind = (string)value.Attribute("type") ?? "string", text = value.Value;
      Type type = Nullable.GetUnderlyingType(member.Type) ?? member.Type;

      if (type == typeof(string) && kind == "string") return text;
      if (kind == "null" && (type == typeof(string) || type != member.Type)) return null;
      if (type == typeof(bool) && kind == "boolean") return text == "true";
      if (type == typeof(int) && kind == "number" && int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int number)) return number;
      if (type.IsEnum && kind == "string" && Enum.GetNames(type).FirstOrDefault(_ => string.Equals(_, text, StringComparison.OrdinalIgnoreCase)) is string name) return Enum.Parse(type, name);
      if (type == typeof(List<string>) && kind == "array") return value.Elements().Select(_ => _.Value).ToList();
      if (type == typeof(List<string>) && kind == "string") return new List<string> { text };

      string expected = type.IsEnum ? string.Join(", ", Enum.GetNames(type)) : type == typeof(int) ? "a number" : type == typeof(bool) ? "true or false" : type == typeof(string) ? "a text" : "a list of texts";
      throw new ArgumentException($"{member.Name}: {expected} expected, not {(text.Length == 0 ? kind : text)}");
    }

  }

}
