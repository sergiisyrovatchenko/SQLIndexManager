using DevExpress.Data.Filtering;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Drawing;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Base.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.Drawing;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraTab;
using DevExpress.XtraTab.ViewInfo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SQLIndexManager {

  [ToolboxItem(false)]
  public sealed class DetailGrid : GridControl {

    protected override BaseView CreateDefaultView() => CreateView(DetailGridView.TypeName);

    protected override void RegisterAvailableViewsCore(InfoCollection collection) {
      base.RegisterAvailableViewsCore(collection);
      collection.Add(new Registrator());
    }

    private Point _pressed;

    protected override void OnMouseDown(MouseEventArgs e) {
      _pressed = e.Location;
      base.OnMouseDown(e);
    }

    private bool _isOverTile;

    protected override void OnMouseMove(MouseEventArgs e) {
      base.OnMouseMove(e);
      bool isOverTile = e.Button == MouseButtons.None && (GetViewAt(e.Location) as DetailGridView)?.TileAt(e.Location)?.Row != null;
      if (isOverTile || _isOverTile)
        Cursor = isOverTile ? Cursors.Hand : Cursors.Default;
      _isOverTile = isOverTile;
    }

    protected override void OnMouseUp(MouseEventArgs e) {
      DetailGridView sized = Views.OfType<DetailGridView>().FirstOrDefault(_ => _.State == GridState.RowDetailSizing); // None after Esc
      int row = sized?.CalcHitInfo(_pressed).RowHandle ?? InvalidRowHandle;
      base.OnMouseUp(e);
      sized?.MakeRoomFor(row);
    }

    private sealed class Registrator : GridInfoRegistrator {
      public override string ViewName => DetailGridView.TypeName;
      public override BaseView CreateView(GridControl grid) => new DetailGridView(grid);
      public override BaseViewInfo CreateViewInfo(BaseView view) => new DetailGridViewInfo((DetailGridView)view);
      public override BaseViewPainter CreatePainter(BaseView view) => new DetailGridPainter((DetailGridView)view);
    }

  }

  public sealed class DetailGridView : GridView {

    internal const string TypeName = "DetailGridView";

    private readonly Dictionary<object, int> _heights = new Dictionary<object, int>();
    private bool _isAssigned;

    public DetailGridView() : this(null) { }

    public DetailGridView(GridControl grid) : base(grid) {
      OptionsBehavior.AllowPartialRedrawOnScrolling = false;
      DetailTabHeaderLocation = TabHeaderLocation.Left; // Above, they would take the height the rows need
    }

    protected override string ViewName => TypeName;

    // How many rows are seen when this is what a row opens to
    [DefaultValue(20)]
    public int DetailRows { get; set; } = 20;

    // Its rows are shown as a map, not as a grid: they are BiggestTile
    [DefaultValue(false)]
    public bool IsMap { get; set; }

    internal IEnumerable<BiggestTile> Tiles => IsMap && DataSource is IEnumerable<BiggestTile> tiles ? tiles : Enumerable.Empty<BiggestTile>();

    // Null: there is none
    internal BiggestTile TileAt(Point point) => IsMap ? TileMap.At(Tiles, MapBounds, point) : null;

    // Up to where the frame of a grid would be: the lines of the tiles are in its place
    internal Rectangle MapBounds {
      get {
        DetailGridViewInfo info = (DetailGridViewInfo)ViewInfo;
        return info.FrameBounds.IsEmpty ? info.ViewRects.Client : info.FrameBounds;
      }
    }

    internal Func<DetailGridView, bool> IsWaiting;

    public override void Assign(BaseView v, bool copyEvents) {
      _isAssigned = true;
      try {
        base.Assign(v, copyEvents);
      }
      finally {
        _isAssigned = false;
      }
      if (v is DetailGridView view) {
        DetailRows = view.DetailRows;
        IsWaiting = view.IsWaiting;
        IsMap = view.IsMap;
      }
    }

    public override void SynchronizeData(BaseView source) {
      if (OrderOf(this) == OrderOf((GridView)source)) return;

      CriteriaOperator filter = ActiveFilterCriteria;
      BeginDataUpdate();
      try {
        base.SynchronizeData(source);
        ActiveFilterCriteria = filter;
      }
      finally {
        EndDataUpdate();
      }
    }

    private static string OrderOf(GridView view) => string.Join(",", view.SortInfo.Cast<GridColumnSortInfo>().Select(_ => $"{_.Column.Name} {_.SortOrder}"));

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override int DetailHeight {
      get => !IsDetail ? base.DetailHeight : Master._heights.TryGetValue(SourceRow, out int height) ? height : ((DetailGridViewInfo)ViewInfo).HeightOf(DetailRows);
      set {
        if (_isAssigned || !IsDetail)
          base.DetailHeight = value;
        else {
          Master._heights[SourceRow] = value;
          OnPropertiesChanged();
        }
      }
    }

    public override bool CanExpandMasterRow(int rowHandle) => GetRelationCount(rowHandle) > 0 && base.CanExpandMasterRow(rowHandle);
    public override bool CanExpandMasterRowEx(int rowHandle, int relationIndex) => GetRelationCount(rowHandle) > 0 && base.CanExpandMasterRowEx(rowHandle, relationIndex);

    // For all that an open row shows. The outermost grid is as high as its place and is scrolled
    internal void MakeRoomFor(int rowHandle) {
      if (!IsDetail || !(GetVisibleDetailView(rowHandle) is DetailGridView open)) return;

      int missing = open.ViewRect.Top + open.DetailHeight + DetailVerticalIndent - ((GridViewInfo)ViewInfo).ViewRects.Rows.Bottom;
      if (missing > 0)
        DetailHeight += missing;
    }

    private DetailGridView Master => ParentView as DetailGridView;
    private bool IsDetail => Master != null && SourceRow != null;

    internal void Renew(Action change) {
      List<(object Row, string Tab)> open = new List<(object, string)>();
      for (int i = 0; i < DataRowCount; i++) {
        if (GetMasterRowExpanded(i))
          open.Add((GetRow(i), GetRelationName(i, GetVisibleDetailRelationIndex(i))));
      }
      int top = TopRowIndex;
      object focused = GetFocusedRow();

      BeginUpdate();
      try {
        change();
        foreach ((object row, string tab) in open) {
          int handle = HandleOf(row);
          if (!IsDataRow(handle)) continue;

          int relation = Enumerable.Range(0, GetRelationCount(handle)).FirstOrDefault(_ => GetRelationName(handle, _) == tab); // The first one, if it has no such tab any more
          SetMasterRowExpandedEx(handle, relation, true);
        }
        if (focused != null && HandleOf(focused) is int at && IsDataRow(at))
          FocusedRowHandle = at;
      }
      finally {
        EndUpdate();
      }
      TopRowIndex = top;
    }

    internal int HandleOf(object row) => GetRowHandle(((IList)DataSource).IndexOf(row));

    protected override int CalcRealViewHeight(Rectangle viewRect, bool reduceHeightOnly) => IsDetail ? Math.Min(viewRect.Height, DetailHeight) : base.CalcRealViewHeight(viewRect, reduceHeightOnly);

  }

  internal sealed class DetailGridViewInfo : GridViewInfo {

    public DetailGridViewInfo(DetailGridView view) : base(view) { }

    private const int Frame = 2; // A pixel of the field, then the line

    internal int HeightOf(int rows) => ColumnRowHeight + rows * ActualDataRowMinRowHeight + SystemInformation.HorizontalScrollBarHeight + 2 * Frame;

    protected override bool GetShowDetailButtonInCell(GridDataRowInfo row, GridColumnInfoArgs column) =>
      base.GetShowDetailButtonInCell(row, column) && View.GetRelationCount(row.RowHandle) > 0;

    protected override void UpdateDetailRects() {
      foreach (GridRowInfo row in RowsInfo) {
        if (row is GridDataRowInfo data && data.DetailBounds.Right > ViewRects.Rows.Right - View.LevelIndent)
          data.DetailBounds.Width = ViewRects.Rows.Right - View.LevelIndent - data.DetailBounds.X;
      }
      base.UpdateDetailRects();
    }

    protected override Rectangle CalcTabClientRect() {
      Rectangle place = base.CalcTabClientRect();
      FrameBounds = Rectangle.Empty;
      if (!ShowTabControl) return place;

      FrameBounds = Rectangle.Inflate(place, 1 - Frame, 1 - Frame);
      return Rectangle.Inflate(place, -Frame, -Frame);
    }

    internal void CenterTabIcons() {
      if (!ShowTabControl) return;

      foreach (BaseTabPageViewInfo tab in ((IXtraTab)TabControl).ViewInfo.HeaderInfo.AllPages)
        tab.Image = new Rectangle(tab.Bounds.X + (tab.Bounds.Width + 1 - tab.Image.Width) / 2, tab.Image.Y, tab.Image.Width, tab.Image.Height);
    }

    internal Rectangle FrameBounds { get; private set; }

  }

  internal sealed class DetailGridPainter : GridPainter {

    private static readonly Color Line = Color.FromArgb(0xAB, 0xAB, 0xAB);

    public DetailGridPainter(DetailGridView view) : base(view) { }

    protected override void DrawEmptyArea(GridViewDrawArgs e) {
      base.DrawEmptyArea(e);
      e.Cache.FillRectangle(Color.White, e.ViewInfo.ViewRects.EmptyRows);
    }

    public override void Draw(ViewDrawArgs e) {
      ((DetailGridViewInfo)e.ViewInfo).CenterTabIcons();
      base.Draw(e);
      DetailGridView view = (DetailGridView)e.ViewInfo.View;
      if (view.IsMap)
        TileMap.Draw(view.GridControl, e.Cache, view.Tiles, (view.SourceRow as DatabaseRow)?.Chosen, view.MapBounds, view.Appearance.Row.Font);

      Rectangle frame = ((DetailGridViewInfo)e.ViewInfo).FrameBounds;
      if (!frame.IsEmpty && !view.IsMap)
        e.Cache.DrawRectangle(e.Cache.GetPen(Line), new Rectangle(frame.X, frame.Y, frame.Width - 1, frame.Height - 1));

      if (view.DataRowCount == 0 && view.IsWaiting?.Invoke(view) == true)
        DrawSpinner(e.Cache.Graphics, ((DetailGridViewInfo)e.ViewInfo).ViewRects.Rows);
    }

    private const int SpinnerSize = 36;

    private static void DrawSpinner(Graphics g, Rectangle place) {
      if (place.Height < SpinnerSize) return;

      Rectangle ring = new Rectangle(place.X + (place.Width - SpinnerSize) / 2, place.Y + (place.Height - SpinnerSize) / 2, SpinnerSize, SpinnerSize);
      SmoothingMode smoothing = g.SmoothingMode;
      g.SmoothingMode = SmoothingMode.AntiAlias;
      using (Pen track = new Pen(Color.FromArgb(0xE4, 0xE4, 0xE4), 4))
        g.DrawEllipse(track, ring);
      using (Pen arc = new Pen(Color.FromArgb(0x34, 0x87, 0xC7), 4) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        g.DrawArc(arc, ring, DateTime.UtcNow.Millisecond * 0.36f, 90);
      g.SmoothingMode = smoothing;
    }

  }

}
