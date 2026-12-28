using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.UI {

  // SQLIndexManager.UI.settings: what is written comes back, two instances keep each other's changes, no file is ever lost
  [TestClass]
  public class UserSettingsTests {

    [TestMethod]
    public void AnyText_ComesBack() => Probe.InFolder(folder => {
      string file = Path.Combine(folder, "a.settings");
      UserSettings settings = new UserSettings(file);
      Assert.AreEqual("none", settings.Get("key", "none"), "no file yet: the default");
      settings.Set("key", "a=b;\r\n\tЖ");
      settings.Set("empty", null);
      Assert.IsFalse(File.Exists(file), "nothing is written before Save");
      settings.Save();

      UserSettings read = new UserSettings(file);
      Assert.AreEqual("a=b;\r\n\tЖ", read.Get("KEY"), "keys ignore the case");
      Assert.AreEqual("", read.Get("empty", "none"), "a saved empty value is not a missing one");
      CollectionAssert.AreEqual(new[] { file }, Directory.GetFiles(folder), "no temporary file is left");
    });

    [TestMethod]
    public void TwoInstances_KeepEachOthersChanges() => Probe.InFolder(folder => {
      string file = Path.Combine(folder, "a.settings");
      UserSettings first = new UserSettings(file), second = new UserSettings(file);
      first.Set("first", "1");
      first.Save();
      second.Set("second", "2");
      second.Save();

      UserSettings read = new UserSettings(file);
      Assert.AreEqual("1 2", read.Get("first") + " " + read.Get("second"));
      Assert.AreEqual("1", second.Get("first"), "the other instance's change is taken over");
    });

    [TestMethod]
    public void ALockedFile_IsKept_AndSavedLater() => Probe.InFolder(folder => {
      string file = Path.Combine(folder, "a.settings");
      UserSettings settings = new UserSettings(file);
      settings.Set("old", "1");
      settings.Save();
      byte[] before = File.ReadAllBytes(file);

      settings.Set("new", "2");
      using (new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        settings.Save();
      CollectionAssert.AreEqual(before, File.ReadAllBytes(file), "not replaced with less");

      settings.Save();
      Assert.AreEqual("1 2", new UserSettings(file).Get("old") + " " + new UserSettings(file).Get("new"), "the next save writes it");
    });

    [TestMethod]
    public void ADamagedLine_LosesItselfOnly() => Probe.InFolder(folder => {
      string file = Path.Combine(folder, "a.settings");
      File.WriteAllLines(file, new[] { "bad=###", "no separator", "=", "good=" + Convert.ToBase64String(new[] { (byte)'1' }) });
      UserSettings settings = new UserSettings(file);
      Assert.AreEqual("none", settings.Get("bad", "none"));
      Assert.AreEqual("1", settings.Get("good"));
    });

  }

  // The log of every start is its own
  [TestClass]
  public class LogFileTests {

    [TestMethod]
    public void TheLastLogs_AreKept_AndThoseBeingWritten() => Probe.InFolder(folder => {
      DateTime now = new DateTime(2026, 12, 27, 22, 36, 28);
      string Log(string name, int days) {
        string file = Path.Combine(folder, name);
        File.WriteAllText(file, name);
        File.SetLastWriteTimeUtc(file, now.AddDays(-days));
        return file;
      }
      string open = Log("SQLIndexManager.UI.5.log", 5);
      Log("SQLIndexManager.UI.log", 4); // As it was called before
      Log("SQLIndexManager.UI.3.log", 3);
      Log("SQLIndexManager.UI.2.log", 2);
      Log("SQLIndexManager.UI.1.log", 1);
      Log("other.log", 9);

      string started;
      using (new FileStream(open, FileMode.Append, FileAccess.Write, FileShare.Read))
        started = LogFile.Prepare(folder, now);
      Assert.AreEqual("SQLIndexManager.UI.2026-12-27_22-36-28.log", Path.GetFileName(started));
      Assert.AreEqual("other.log|SQLIndexManager.UI.1.log|SQLIndexManager.UI.2.log|SQLIndexManager.UI.5.log", string.Join("|", Directory.GetFiles(folder).Select(Path.GetFileName).OrderBy(_ => _)));

      File.WriteAllText(started, "");
      Assert.AreNotEqual(started, LogFile.Prepare(folder, now), "another one started within the same second");
    });

  }

  // The options in the settings. The first test finds the members itself: an option added later is tested too
  [TestClass]
  public class OptionsStoreTests {

    [TestInitialize]
    public void Reset() => Probe.ResetSettings();

    private static string Xml(Options options) {
      StringWriter writer = new StringWriter();
      new XmlSerializer(typeof(Options)).Serialize(writer, options);
      return writer.ToString();
    }

    private static Options Reload(Options options) {
      UserSettings settings = new UserSettings();
      OptionsStore.Save(settings, options);
      return OptionsStore.Load(settings);
    }

    [TestMethod]
    public void EveryOption_IsKept() {
      foreach (PropertyInfo property in typeof(Options).GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(_ => _.CanWrite)) {
        Options options = new Options();
        foreach (object value in Others(property.PropertyType, property.GetValue(options)))
          property.SetValue(options, value);
        Assert.AreNotEqual(Xml(new Options()), Xml(options), $"{property.Name} is saved at all");
        Assert.AreEqual(Xml(options), Xml(Reload(options)), property.Name);
      }

      foreach (FieldInfo field in typeof(Options).GetFields()) {
        Options options = new Options();
        field.SetValue(options, Others(field.FieldType, field.GetValue(options)).Last());
        Assert.AreNotEqual(Xml(new Options()), Xml(options), $"{field.Name} is saved at all");
        Assert.AreEqual(Xml(options), Xml(Reload(options)), field.Name);
      }
    }

    // Values that are not the default; the setters refuse those out of range
    private static object[] Others(Type type, object current) {
      if (type == typeof(bool)) return new object[] { !(bool)current };
      if (type == typeof(int)) return new object[] { (int)current + 1, (int)current - 1 };
      if (type.IsEnum) return Enum.GetValues(type).Cast<object>().Where(_ => !_.Equals(current)).ToArray();
      return new object[] { new System.Collections.Generic.List<string> { "dbo", "a;b", "%x%" } };
    }

    [TestMethod]
    public void Pairs_AreRestoredInTheRightOrder() {
      foreach (int first in new[] { 1, 5, 29, 30, 31, 60, 99 }) {
        Options read = Reload(new Options { FirstThreshold = first, SecondThreshold = first + 1 });
        Assert.AreEqual($"{first} {first + 1}", $"{read.FirstThreshold} {read.SecondThreshold}");
      }

      Options size = Reload(new Options { MinIndexSize = 0, PreDescribeSize = 3, MaxIndexSize = 512 });
      Assert.AreEqual("0 3 512", $"{size.MinIndexSize} {size.PreDescribeSize} {size.MaxIndexSize}");
    }

    [TestMethod]
    public void ValuesThatCannotBeRead_AreTheDefaults() {
      Assert.AreEqual(Xml(new Options()), Xml(OptionsStore.Load(new UserSettings())), "no settings");

      UserSettings settings = new UserSettings();
      settings.Set("options.MaxDop", "many");
      settings.Set("options.FillFactor", "999");
      settings.Set("options.ScanMode", "FAST");
      settings.Set("options.Online", "yes");
      Assert.AreEqual(Xml(new Options()), Xml(OptionsStore.Load(settings)));
    }

  }

}
