using DevExpress.Data.Filtering;
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace SQLIndexManager {

  // The filter of a grid: a row under the headers and a list of values in each header, both are of the same filter. In the row a text is
  // looked for anywhere in the cell, a number or a date is the least one; the sign in the cell changes that. A size is typed as it is shown
  internal static class GridFilter {

    private static readonly HashSet<string> Sizes = new HashSet<string> { "TotalSize", "DataSize", "Size", "IndexSize", "UncompressedSize", "UnusedSpace", "PagesCount", "PagesCountBefore", "UnusedPagesCount" };

    // With the row always there. row: the type of what the grid shows
    public static void Apply(GridView view, Type row) {
      ApplyRow(view, row);
      view.OptionsCustomization.AllowFilter = true;
      view.OptionsView.ShowAutoFilterRow = true;
      view.OptionsFilter.AllowFilterEditor = false;

      foreach (GridColumn column in view.Columns) {
        Type type = TypeOf(column, row);
        column.OptionsFilter.FilterPopupMode = type == typeof(bool) ? FilterPopupMode.List
                                             : type == typeof(DateTime) ? FilterPopupMode.DateSmart
                                             : type == typeof(string) || Sizes.Contains(column.FieldName) ? FilterPopupMode.CheckedList : FilterPopupMode.Excel;
      }
    }

    private static Type TypeOf(GridColumn column, Type row) {
      Type type = row.GetProperty(column.FieldName).PropertyType;
      return Nullable.GetUnderlyingType(type) ?? type;
    }

    // How its row works, when it is shown. What is chosen of a list (an enum) is filtered by the text shown
    public static void ApplyRow(GridView view, Type row) {
      view.OptionsFilter.AllowAutoFilterConditionChange = DefaultBoolean.True;

      foreach (GridColumn column in view.Columns) {
        Type type = TypeOf(column, row);
        if (type.IsEnum)
          column.FilterMode = ColumnFilterMode.DisplayText;
        if (type == typeof(double) || Sizes.Contains(column.FieldName))
          column.OptionsFilter.AllowAutoFilter = true;
        column.OptionsFilter.AutoFilterCondition = ConditionOf(column, type);
      }

      // The grid keeps the sign of the last filter of a column, also of one by a value or by the list: what is typed later would be looked for
      // as the whole text. Not while it is being typed: then the sign is the user's
      view.ColumnFilterChanged += (s, e) => {
        GridView changed = (GridView)s;
        foreach (GridColumn column in changed.Columns.Where(_ => _.OptionsFilter.AllowAutoFilter)) {
          AutoFilterCondition condition = ConditionOf(column, TypeOf(column, row));
          if (column.OptionsFilter.AutoFilterCondition != condition && column.FilterInfo.Type == ColumnFilterType.None && !(changed.ActiveEditor != null && changed.FocusedColumn == column))
            column.OptionsFilter.AutoFilterCondition = condition;
        }
      };

      RepositoryItemTextEdit text = new RepositoryItemTextEdit(), size = new RepositoryItemTextEdit();
      view.GridControl.RepositoryItems.Add(text);
      size.ParseEditValue += ParseSize;
      size.FormatEditValue += FormatSize;
      view.GridControl.RepositoryItems.Add(size);
      view.CustomRowCellEdit += (s, e) => {
        if (e.RowHandle != GridControl.AutoFilterRowHandle) return;

        if (Sizes.Contains(e.Column.FieldName))
          e.RepositoryItem = size;
        else if (e.Column.FilterMode == ColumnFilterMode.DisplayText)
          e.RepositoryItem = text;
      };
    }

    private static AutoFilterCondition ConditionOf(GridColumn column, Type type) =>
      type == typeof(string) || type.IsEnum ? AutoFilterCondition.Contains
      : type == typeof(bool) || column.FieldName.EndsWith("Id") || column.FieldName == nameof(Index.PartitionNumber) ? AutoFilterCondition.Equals : AutoFilterCondition.GreaterOrEqual;

    // Shows the row or hides it; what is filtered stays so. A column that cannot have the focus could not be typed in: it can while the row is there
    public static void ToggleRow(GridView view) {
      bool isShown = view.OptionsView.ShowAutoFilterRow;
      view.BeginUpdate();
      try {
        if (isShown && view.FocusedRowHandle == GridControl.AutoFilterRowHandle)
          view.FocusedRowHandle = 0;
        view.OptionsView.ShowAutoFilterRow = !isShown;
        foreach (GridColumn column in view.Columns.Where(_ => _.OptionsFilter.AllowAutoFilter)) {
          if (!isShown && !column.OptionsColumn.AllowFocus) {
            column.OptionsColumn.AllowFocus = true;
            Unlocked.Add(column, null);
          }
          else if (isShown && Unlocked.Remove(column))
            column.OptionsColumn.AllowFocus = false;
        }
      }
      finally {
        view.EndUpdate();
      }
      if (!isShown)
        view.FocusedRowHandle = GridControl.AutoFilterRowHandle;
    }

    // The columns that have the focus only meanwhile. Weak: it does not hold a closed grid
    private static readonly ConditionalWeakTable<GridColumn, object> Unlocked = new ConditionalWeakTable<GridColumn, object>();

    // Only the rows with this value in the column, or with none; of a date, those of the same day
    public static void ByValue(GridView view, GridColumn column, int rowHandle) {
      object value = column.FilterMode == ColumnFilterMode.DisplayText ? view.GetRowCellDisplayText(rowHandle, column) : view.GetRowCellValue(rowHandle, column);
      OperandProperty field = new OperandProperty(column.FieldName);
      column.FilterInfo = new ColumnFilterInfo(value == null ? new NullOperator(field)
                                               : value is DateTime date ? (CriteriaOperator)(field >= date.Date & field < date.Date.AddDays(1)) : field == new OperandValue(value));
    }

    private static void ParseSize(object sender, ConvertEditValueEventArgs e) {
      if (!(e.Value is string text)) return;

      e.Value = PagesOf(text);
      e.Handled = true;
    }

    private static void FormatSize(object sender, ConvertEditValueEventArgs e) {
      if (!(e.Value is long pages)) return;

      e.Value = pages.FormatPages();
      e.Handled = true;
    }

    // "1.5 GB", "100mb"; a number alone is in megabytes. Null: it is not a size
    internal static long? PagesOf(string text) {
      Match match = Regex.Match(text, @"^\s*([\d.,]+)\s*([KMGT]?)B?\s*$", RegexOptions.IgnoreCase);
      if (!match.Success || !decimal.TryParse(match.Groups[1].Value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out decimal value)) return null;

      string unit = match.Groups[2].Value.ToUpperInvariant();
      for (int i = "KMGT".IndexOf(unit.Length == 0 ? "M" : unit); i > 0; i--)
        value *= 1024;
      return value / 8 > long.MaxValue ? (long?)null : (long)Math.Round(value / 8);
    }

  }

}
