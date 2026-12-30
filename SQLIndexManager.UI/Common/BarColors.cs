using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Helpers;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Helpers;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace SQLIndexManager {

  // The bars under the figures of the grids: the palette of Execution Plan Viewer, so that both look the same
  internal static class BarColors {

    private static readonly Color Red = Color.FromArgb(0xF8, 0xC6, 0xC5); // There of the elapsed time
    private static readonly Color Blue = Color.FromArgb(0xC2, 0xDB, 0xF8); // CPU
    private static readonly Color Green = Color.FromArgb(0xCF, 0xEC, 0xC2); // Reads
    private static readonly Color Teal = Color.FromArgb(0xC0, 0xEC, 0xE7); // A thread's part
    private static readonly Color Lavender = Color.FromArgb(0xDC, 0xCE, 0xF1); // Waits
    private static readonly Color Yellow = Color.FromArgb(0xFB, 0xF0, 0xB0); // Executions, modifications

    // Half of the colour: the used part of what has the whole one, and how often something is used
    private static Color Pale(Color color) => Color.FromArgb((color.R + 255) / 2, (color.G + 255) / 2, (color.B + 255) / 2);

    // Of the map of a database
    public static Color Of(BiggestGroup group) => group == BiggestGroup.TableSize ? Red : group == BiggestGroup.IndexSize ? Blue : Green;

    // part: of the biggest value. As deep as its square root, so that a middling one is still seen
    public static Color Tint(Color color, double part) {
      int Mix(int to) => (int)Math.Round(255 + (to - 255) * Math.Sqrt(part));
      return Color.FromArgb(Mix(color.R), Mix(color.G), Mix(color.B));
    }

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
      ["TotalUpdates"] = Pale(Green),
      ["TotalSeeks"] = Pale(Yellow),
      ["TotalScans"] = Pale(Yellow),
      ["TotalLookups"] = Pale(Yellow),
      // The databases
      ["TotalSize"] = Red,
      ["DataSize"] = Blue,
      ["DataUsedSize"] = Pale(Blue),
      ["LogSize"] = Teal,
      ["LogUsedSize"] = Pale(Teal),
      // The tabs of the Overview
      ["Elapsed"] = Green // By Percent, a hidden column
    };

    // What a full bar means of these: the size in the same row the space is a part of. Of the others, the biggest value
    private static readonly Dictionary<string, Func<object, long?>> Wholes = new Dictionary<string, Func<object, long?>> {
      ["DataUsedSize"] = row => row is DatabaseRow r ? r.DataSize : (row as Database)?.DataSize,
      ["LogUsedSize"] = row => row is DatabaseRow r ? r.LogSize : (row as Database)?.LogSize,
      ["UnusedPagesCount"] = row => (row as Index)?.PagesCount,
      ["UnusedSpace"] = row => (row as DatabaseStorage)?.Size
    };

    public static void Apply(GridView view) {
      foreach (var rule in view.FormatRules.Where(_ => _.Rule is FormatConditionRuleDataBar)) {
        CellBar bar = new CellBar();
        bar.Assign(rule.Rule);
        Paint(bar, Fields[rule.ColumnApplyTo.FieldName]);
        Wholes.TryGetValue(rule.ColumnApplyTo.FieldName, out bar.WholeOf);
        rule.Rule = bar;
      }
    }

    // The databases: the biggest value of each column of sizes, a full bar there. Told, not left to the grid: read bit by bit, it would
    // keep that of what came first
    public static void Scale(GridView view, long total, long data, long log) {
      foreach (GridFormatRule rule in view.FormatRules) {
        string field = rule.ColumnApplyTo.FieldName;
        if (!Wholes.ContainsKey(field))
          ((FormatConditionRuleDataBar)rule.Rule).Maximum = field == "TotalSize" ? total : field == "DataSize" ? data : log;
      }
    }

    private static void Paint(CellBar bar, Color color) {
      bar.Appearance.BackColor = bar.Appearance.BackColor2 = color;
      bar.Appearance.BorderColor = Color.FromArgb(color.R * 4 / 5, color.G * 4 / 5, color.B * 4 / 5);
      bar.Appearance.Options.UseBackColor = bar.Appearance.Options.UseBorderColor = true;
    }

    // The objects and the indexes of a database: the colours of the grid of the indexes and the values its bars begin from
    // (pages, rows, times used), each column up to its biggest one or to its whole. isSameHidden: no bars in a column where all the values are equal
    public static void ApplyStorage(GridView view, bool isSameHidden = false) {
      bool isObjects = view.Columns[nameof(DatabaseObject.DataSize)] != null; // There Size is of the whole table
      foreach (GridColumn column in view.Columns) {
        switch (column.FieldName) {
          case nameof(DatabaseIndex.TotalSize):
            Add(column, Red, 64);
            break;
          case nameof(DatabaseObject.DataSize):
            Add(column, Yellow, 64);
            break;
          case nameof(DatabaseStorage.Size):
            Add(column, isObjects ? Red : Blue, 64);
            break;
          case nameof(DatabaseObject.IndexSize):
            Add(column, Blue, 64);
            break;
          case nameof(DatabaseStorage.UnusedSpace):
            Add(column, Teal, 64);
            break;
          case nameof(DatabaseStorage.TotalRows):
            Add(column, Green, 100);
            break;
          case nameof(DatabaseStorage.TotalUpdates):
          case nameof(DatabaseStorage.TotalSeeks):
          case nameof(DatabaseStorage.TotalScans):
          case nameof(DatabaseStorage.TotalLookups):
            Add(column, Fields[column.FieldName], 1000);
            break;
        }
      }

      void Add(GridColumn column, Color color, decimal from) {
        CellBar bar = new CellBar {
          AllowNegativeAxis = false,
          DrawAxis = false,
          MinimumType = FormatConditionValueType.Number,
          Minimum = from,
          MaximumType = FormatConditionValueType.Percent,
          Maximum = 100,
          IsSameHidden = isSameHidden
        };
        Paint(bar, color);
        Wholes.TryGetValue(column.FieldName, out bar.WholeOf);
        view.FormatRules.Add(new GridFormatRule { Name = column.FieldName, Column = column, ColumnApplyTo = column, Rule = bar });
      }
    }

    private sealed class CellBar : FormatConditionRuleDataBar, IFormatRuleDraw {

      // By the row. Null: the bar is of the column's scale
      public Func<object, long?> WholeOf;

      // Nothing to compare: the bars would only fill the column
      public bool IsSameHidden { get; set; }

      public override FormatConditionRuleBase CreateInstance() => new CellBar();

      protected override void AssignCore(FormatConditionRuleBase rule) {
        base.AssignCore(rule);
        if (rule is CellBar bar)
          (WholeOf, IsSameHidden) = (bar.WholeOf, bar.IsSameHidden);
      }

      protected override FormatConditionRuleState GetQueryKindStateCore() =>
        IsSameHidden ? new FormatConditionRuleState(this, FormatRuleValueQueryKind.Minimum | FormatRuleValueQueryKind.Maximum) : base.GetQueryKindStateCore();

      private bool IsSame(IFormatConditionRuleValueProvider values) =>
        Equals(CheckQueryNumericValue(values.GetQueryValue(this, FormatRuleValueQueryKind.Minimum)), CheckQueryNumericValue(values.GetQueryValue(this, FormatRuleValueQueryKind.Maximum)));

      private static object RowOf(IFormatConditionRuleValueProvider values) {
        GridFormatRuleValueProvider cell = (GridFormatRuleValueProvider)values;
        GridView view = (GridView)cell.Format.Column.View;
        return view.GetRow(view.GetRowHandle(cell.ListSourceRow));
      }

      protected override bool CanAnimate => false;

      bool IFormatRuleDraw.AllowDrawValue => true;

      object IFormatRuleDraw.QueryState(IFormatConditionRuleValueProvider valueProvider) => null;

      void IFormatRuleDraw.DrawOverlay(FormatRuleDrawArgs e) {
        if (!(CheckQueryNumericValue(e.ValueProvider) is decimal value)) return;

        decimal min = 0, max;
        if (WholeOf != null) {
          if (value <= Minimum) return;
          max = WholeOf(RowOf(e.ValueProvider)) ?? 0;
        }
        else if (!GetMinMaxRange(e.ValueProvider, out min, out max)) return;

        if (max <= min || (IsSameHidden && IsSame(e.ValueProvider))) return;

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
