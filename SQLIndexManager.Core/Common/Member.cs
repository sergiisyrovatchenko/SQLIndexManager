using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SQLIndexManager {

  internal sealed class Member {

    private static readonly ConcurrentDictionary<Type, Member[]> Known = new ConcurrentDictionary<Type, Member[]>();

    public readonly string Name;
    public readonly Type Type;
    public readonly Func<object, object> Get;
    public readonly Action<object, object> Set;

    private Member(string name, Type type, Func<object, object> get, Action<object, object> set) {
      Name = name;
      Type = type;
      Get = get;
      Set = set;
    }

    public static Member[] Of(Type type) => Known.GetOrAdd(type, Read);

    private static Member[] Read(Type type) {
      const BindingFlags instance = BindingFlags.Public | BindingFlags.Instance;
      return type.GetFields(instance).OrderBy(_ => _.MetadataToken).Select(_ => new Member(_.Name, _.FieldType, _.GetValue, _.SetValue))
                 .Concat(type.GetProperties(instance).Where(_ => _.CanWrite).OrderBy(_ => _.MetadataToken).Select(_ => new Member(_.Name, _.PropertyType, _.GetValue, _.SetValue)))
                 .Where(_ => IsKnown(_.Type))
                 .ToArray();
    }

    private static bool IsKnown(Type type) =>
      type == typeof(string) || type == typeof(bool) || type == typeof(int) || type == typeof(int?) || type.IsEnum || type == typeof(List<string>);

  }

}
