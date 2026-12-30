using DevExpress.Utils;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SQLIndexManager {

  internal sealed class ChosenColumn {

    public const string FieldName = "Chosen";

    private readonly Func<GridView, object, CheckState?> _stateOf; // Null: no check box
    private readonly Action<GridView, List<object>, bool> _choose;
    private readonly RepositoryItemCheckEdit _check = new RepositoryItemCheckEdit { AllowGrayed = true, AutoHeight = false };
    private readonly RepositoryItemTextEdit _none = new RepositoryItemTextEdit { AutoHeight = false };

    public ChosenColumn(GridView view, int width, Func<GridView, object, CheckState?> stateOf, Action<GridView, List<object>, bool> choose) {
      _stateOf = stateOf;
      _choose = choose;
      view.GridControl.RepositoryItems.AddRange(new RepositoryItem[] { _check, _none });

      GridColumn column = new GridColumn { FieldName = FieldName, Name = $"{view.Name}{FieldName}", Caption = " ", UnboundDataType = typeof(bool), ColumnEdit = _check, Width = width, MinWidth = width, MaxWidth = width };
      column.OptionsColumn.AllowEdit = column.OptionsColumn.AllowSize = column.OptionsColumn.AllowMove = column.OptionsColumn.ShowCaption = column.OptionsColumn.AllowShowHide = column.OptionsColumn.ShowInCustomizationForm = false;
      column.OptionsColumn.AllowSort = column.OptionsColumn.Printable = DefaultBoolean.False;
      column.OptionsFilter.AllowFilter = column.OptionsFilter.AllowAutoFilter = false;
      view.Columns.Insert(0, column);
      column.VisibleIndex = 0;

      view.CustomUnboundColumnData += OnGetValue;
      view.CustomRowCellEdit += OnGetEditor;
      view.CustomDrawColumnHeader += OnDrawHeader;
      view.RowCellClick += OnCellClick;
      view.Click += OnClick;
      view.KeyDown += OnKeyDown;
    }

    private static bool IsOf(GridColumn column) => column?.FieldName == FieldName;

    private void OnGetValue(object sender, CustomColumnDataEventArgs e) {
      if (e.IsGetData && IsOf(e.Column))
        e.Value = ValueOf(_stateOf((GridView)sender, e.Row));
    }

    // Null is the third state
    private static object ValueOf(CheckState? state) => state == CheckState.Checked ? true : state == CheckState.Unchecked ? (object)false : null;

    private void OnGetEditor(object sender, CustomRowCellEditEventArgs e) {
      GridView view = (GridView)sender;
      if (IsOf(e.Column) && !(view.GetRow(e.RowHandle) is object row && _stateOf(view, row) != null))
        e.RepositoryItem = _none;
    }

    private List<(object Row, CheckState State)> Shown(GridView view) {
      List<(object, CheckState)> shown = new List<(object, CheckState)>();
      for (int i = 0; i < view.DataRowCount; i++) {
        object row = view.GetRow(i);
        if (_stateOf(view, row) is CheckState state)
          shown.Add((row, state));
      }
      return shown;
    }

    private void OnDrawHeader(object sender, ColumnHeaderCustomDrawEventArgs e) {
      if (!IsOf(e.Column)) return;

      e.DefaultDraw();
      e.Handled = true;
      List<(object Row, CheckState State)> shown = Shown((GridView)sender);
      if (shown.Count == 0) return;

      CheckState state = shown.TrueForAll(_ => _.State == shown[0].State) ? shown[0].State : CheckState.Indeterminate;
      const int size = 18;
      Rectangle place = new Rectangle(e.Bounds.X + (e.Bounds.Width - size) / 2, e.Bounds.Y + (e.Bounds.Height - size) / 2, size, size);
      BaseEditViewInfo info = _check.CreateViewInfo();
      info.EditValue = ValueOf(state);
      info.Bounds = place;
      info.CalcViewInfo(e.Cache.Graphics);
      _check.CreatePainter().Draw(new ControlGraphicsInfoArgs(info, e.Cache, place));
    }

    private void OnCellClick(object sender, RowCellClickEventArgs e) {
      GridView view = (GridView)sender;
      if (e.Button == MouseButtons.Left && IsOf(e.Column) && !IsBeforeBox(view, e.RowHandle, e.X))
        Toggle(view, e.RowHandle);
    }

    // On the button that opens the row, in the same cell: opened or closed, nothing is chosen
    internal static bool IsBeforeBox(GridView view, int rowHandle, int x) =>
      ((GridViewInfo)view.GetViewInfo()).GetGridCellInfo(rowHandle, view.Columns[FieldName])?.CellButtonRect is Rectangle button && !button.IsEmpty && x <= button.Right + 2;

    private void OnClick(object sender, EventArgs e) {
      GridView view = (GridView)sender;
      if (!(e is MouseEventArgs mouse) || mouse.Button != MouseButtons.Left) return;

      GridHitInfo hit = view.CalcHitInfo(mouse.Location);
      if (!hit.InColumn || !IsOf(hit.Column)) return;

      List<(object Row, CheckState State)> shown = Shown(view);
      if (shown.Count > 0)
        _choose(view, shown.Select(_ => _.Row).ToList(), shown.Exists(_ => _.State != CheckState.Checked));
    }

    private void OnKeyDown(object sender, KeyEventArgs e) {
      GridView view = (GridView)sender;
      if (e.KeyData == Keys.Space && view.IsDataRow(view.FocusedRowHandle))
        e.Handled = Toggle(view, view.FocusedRowHandle);
    }

    // A part becomes all of it
    private bool Toggle(GridView view, int rowHandle) {
      object row = view.GetRow(rowHandle);
      if (row == null || !(_stateOf(view, row) is CheckState state)) return false;

      _choose(view, new List<object> { row }, state != CheckState.Checked);
      return true;
    }

  }

}
