using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.UI {

  // How values are shown
  [TestClass]
  public class FormatTests {

    [TestMethod]
    public void EveryAction_IsFoundByItsDescription() {
      foreach (IndexOp op in Enum.GetValues(typeof(IndexOp)))
        Assert.AreEqual(op, Format.Operation(op.Description()));
    }

    [TestMethod]
    public void TheTooltipsScript_IsColouredAndEscaped() {
      string markup = SqlHighlighter.ToMarkup("ALTER INDEX [a<b]", "x & y");
      StringAssert.Contains(markup, "<color=0,0,255>ALTER</color>");
      StringAssert.Contains(markup, "[a&lt;b]");
      StringAssert.Contains(markup, "x && y");
      Assert.IsNull(SqlHighlighter.ToMarkup(""));
    }

    [TestMethod]
    public void ATime_HasDaysInItsHours() => Assert.AreEqual("00:00:59|01:02:03|26:00:00", string.Join("|", new[] { 59.9, 3723, 93600 }.Select(_ => Format.Time(TimeSpan.FromSeconds(_)))));

    [TestMethod]
    public void ADuration_HasHoursOnlyWhenThereAreAny() =>
      Assert.AreEqual("00:00.007|59:59.999|1:00:00.000|1:05:00.250|24:00:00.000", string.Join("|", new[] { 7, 3599999, 3600000, 3900250, 86400000 }.Select(_ => Format.Duration(TimeSpan.FromMilliseconds(_)))));

    [TestMethod]
    public void HowLongAgo() {
      DateTime now = new DateTime(2026, 12, 27, 12, 0, 0);
      Assert.AreEqual("Just now|5 min ago|2 h ago|Yesterday, 17:42|3 days ago|9 Dec|9 Dec 2025", string.Join("|", new[] {
        now.AddSeconds(-5), now.AddMinutes(-5), now.AddHours(-2), new DateTime(2026, 12, 26, 17, 42, 0), now.AddDays(-3), new DateTime(2026, 12, 9), new DateTime(2025, 12, 9)
      }.Select(_ => Format.When(_, now))));
    }

  }

}
