using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Helpers;
using DevExpress.XtraGrid.Views.Grid;

namespace SQLIndexManager {

  // The bars under the figures of the grids: the palette of Execution Plan Viewer, so that both look the same
  internal static class BarColors {

    private static readonly Color Red = Color.FromArgb(0xF8, 0xC6, 0xC5); // There of the elapsed time
    private static readonly Color Blue = Color.FromArgb(0xC2, 0xDB, 0xF8); // CPU
    private static readonly Color Green = Color.FromArgb(0xCF, 0xEC, 0xC2); // Reads
    private static readonly Color Teal = Color.FromArgb(0xC0, 0xEC, 0xE7); // A thread's part
    private static readonly Color Lavender = Color.FromArgb(0xDC, 0xCE, 0xF1); // Waits
    private static readonly Color Yellow = Color.FromArgb(0xFB, 0xF0, 0xB0); // Executions, modifications

    // By the field of the column
    private static readonly Dictionary<string, Color> Fields = new Dictionary<string, Color> {
      // The indexes
      ["Fragmentation"] = Red,
      ["Duration"] = Green,
      ["PagesCount"] = Blue,
      ["UnusedPagesCount"] = Teal,
      ["PagesCountBefore"] = Teal,
      ["PageSpaceUsed"] = Lavender,
      ["RowsCount"] = Green,
      ["StatsSampled"] = Green,
      ["TotalUpdates"] = Green,
      ["TotalSeeks"] = Yellow,
      ["TotalScans"] = Yellow,
      ["TotalLookups"] = Yellow,
      // The databases
      ["TotalSize"] = Red,
      ["DataSize"] = Blue,
      ["DataFreeSize"] = Blue,
      ["LogSize"] = Teal,
      ["LogFreeSize"] = Teal,
      // The tabs of the Overview
      ["Elapsed"] = Green // By Percent, a hidden column
    };

    public static void Apply(GridView view) {
      foreach (var rule in view.FormatRules.Where(_ => _.Rule is FormatConditionRuleDataBar)) {
        Color color = Fields[rule.ColumnApplyTo.FieldName];
        CellBar bar = new CellBar();
        bar.Assign(rule.Rule);
        bar.Appearance.BackColor = bar.Appearance.BackColor2 = color;
        bar.Appearance.BorderColor = Color.FromArgb(color.R * 4 / 5, color.G * 4 / 5, color.B * 4 / 5);
        bar.Appearance.Options.UseBackColor = bar.Appearance.Options.UseBorderColor = true;
        rule.Rule = bar;
      }
    }

    private sealed class CellBar : FormatConditionRuleDataBar, IFormatRuleDraw {

      public override FormatConditionRuleBase CreateInstance() => new CellBar();

      protected override bool CanAnimate => false;

      bool IFormatRuleDraw.AllowDrawValue => true;

      object IFormatRuleDraw.QueryState(IFormatConditionRuleValueProvider valueProvider) => null;

      void IFormatRuleDraw.DrawOverlay(FormatRuleDrawArgs e) {
        if (!(CheckQueryNumericValue(e.ValueProvider) is decimal value) || !GetMinMaxRange(e.ValueProvider, out decimal min, out decimal max) || max <= min) return;

        Rectangle cell = e.Bounds;
        int width = (int)Math.Round((cell.Width - 3) * Math.Max(0, Math.Min(1, (value - min) / (max - min))));
        if (width <= 0) return;

        Rectangle bar = new Rectangle(cell.X + 1, cell.Y + 1, width, cell.Height - 2); // The outline adds a pixel right and below
        e.Cache.FillRectangle(e.Cache.GetSolidBrush(Appearance.BackColor), bar);
        e.Cache.DrawRectangle(e.Cache.GetPen(Appearance.BorderColor), bar);
      }

    }

  }

}
