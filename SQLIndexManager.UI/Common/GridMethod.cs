using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.Utils.Design;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Svg;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace SQLIndexManager {

  public static class GridMethod {

    // The focused row, as in the grids of Execution Plan Viewer
    public static readonly Color GridSelection = Color.FromArgb(0xDC, 0xDC, 0xDC);

    // The caption of the column of check boxes DevExpress adds
    public const string Selection = "Selection";

    // What the grids have in common: the bars, the texts of the values, the focused row
    public static void Apply(GridView view) {
      BarColors.Apply(view);
      view.CustomColumnDisplayText += GridColumnDisplayText;
      view.RowCellStyle += GridRowCellStyle;
    }

    private static void GridRowCellStyle(object sender, RowCellStyleEventArgs e) {
      if (e.RowHandle == ((GridView)sender).FocusedRowHandle) {
        e.Appearance.BackColor = GridSelection;
      }
    }

    // A tooltip of a cell with a script in it. key: a tooltip stays while it is the same
    public static ToolTipControlInfo Tip(GridControl grid, string key, string markup) {
      SuperToolTip tip = new SuperToolTip { AllowHtmlText = DefaultBoolean.True, MaxWidth = Screen.FromControl(grid).WorkingArea.Width * 4 / 5 };
      tip.Items.Add(markup);
      return new ToolTipControlInfo(key, markup) {
        SuperTip = tip,
        ToolTipType = ToolTipType.SuperTip,
        ToolTipAnchor = ToolTipAnchor.Cursor
      };
    }

    // The icons of a cell, side by side in its middle
    public static Rectangle IconPlace(Rectangle cell, int i = 0, int count = 1) {
      const int size = 16, step = 24;
      return new Rectangle(cell.X + (cell.Width - (count - 1) * step - size) / 2 + i * step, cell.Y + (cell.Height - size) / 2, size, size);
    }

    public static void DrawIcon(GridControl grid, GraphicsCache cache, SvgImage icon, Rectangle place) =>
      cache.DrawSvgImage(icon, place, SvgPaletteHelper.GetSvgPalette(grid.LookAndFeel, ObjectState.Normal));

    public static void GridDoubleClick(object sender, EventArgs e) {
      GridView obj = (GridView)sender;
      Point pt = obj.GridControl.PointToClient(Control.MousePosition);

      GridHitInfo info = obj.CalcHitInfo(pt);
      if (info.Column == null || info.Column.FieldName == nameof(Index.FixType) || info.Column.Caption == Selection)
        return;

      if (info.InRow || info.InRowCell) {
        if (obj.IsRowSelected(info.RowHandle))
          obj.UnselectRow(info.RowHandle);
        else
          obj.SelectRow(info.RowHandle);
      }
    }

    public static void ApplyDisplayFormats(GridView view) {
      foreach (GridColumn col in view.Columns) {
        switch (col.FieldName) {
          case "Fragmentation":
          case "PageSpaceUsed":
          case "StatsSampled":
            col.DisplayFormat.FormatType = FormatType.Numeric;
            col.DisplayFormat.FormatString = "{0:n1} % ";
            break;

          case "RowsCount":
          case "RowsSampled":
          case "TotalUpdates":
          case "TotalScans":
          case "TotalSeeks":
          case "TotalLookups":
            col.DisplayFormat.FormatType = FormatType.Numeric;
            col.DisplayFormat.FormatString = "{0:n0} ";
            break;
        }
      }
    }

    private static void GridColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e) {
      switch (e.Column.FieldName) {
        case "TotalSize":
        case "DataSize":
        case "DataFreeSize":
        case "LogSize":
        case "LogFreeSize":
        case "PagesCount":
        case "PagesCountBefore":
        case "UnusedPagesCount":
        case "CurrentSize":
          if (e.Value != null)
            e.DisplayText = Convert.ToInt64(e.Value).FormatPages() + " ";
          break;

        case "CreateDate":
        case "ModifyDate":
        case "IndexStats":
        case "LastUsage":
        case "LastWrite":
        case "LastRead":
          if (e.Value != null)
            e.DisplayText = $"{((DateTime)e.Value).ToLocalTime():dd/MM/yy HH:mm}";
          break;

        case "FixType":
          e.DisplayText = ((IndexOp)e.Value).Description();
          break;

        case "Duration":
          if (e.Value != null)
            e.DisplayText = Format.Duration(TimeSpan.FromMilliseconds(Convert.ToInt64(e.Value)));
          break;
      }
    }

  }
}
