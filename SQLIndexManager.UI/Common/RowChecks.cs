using System;
using System.ComponentModel;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace SQLIndexManager {

  // Keeps the check boxes of the rows a search or a filter hides: DevExpress forgets them
  internal sealed class RowChecks {

    private readonly GridView _view;
    private readonly Func<object, bool> _isChecked;
    private readonly Action<object, bool> _check;
    private readonly Action _changed;

    private bool _isOther; // The rows are being filtered or checked here: it is not the user who changes the check boxes

    // Сhanged: after the user has checked or unchecked some
    public RowChecks(GridView view, Func<object, bool> isChecked, Action<object, bool> check, Action changed) {
      _view = view;
      _isChecked = isChecked;
      _check = check;
      _changed = changed;

      view.SelectionChanged += OnSelectionChanged;
      view.SubstituteFilter += (s, e) => _isOther = true;
      view.RowCountChanged += (s, e) => Show(); // After every filter, also when as many rows are shown as before
      view.ColumnFilterChanged += (s, e) => _isOther = false;
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) {
      if (_isOther) return;

      if (e.Action == CollectionChangeAction.Refresh) {
        for (int i = 0; i < _view.DataRowCount; i++)
          _check(_view.GetRow(i), _view.IsRowSelected(i));
      }
      else if (_view.IsDataRow(e.ControllerRow))
        _check(_view.GetRow(e.ControllerRow), e.Action == CollectionChangeAction.Add);

      _changed();
    }

    private void Show() {
      _isOther = true;
      _view.BeginSelection();
      try {
        for (int i = 0; i < _view.DataRowCount; i++) {
          if (_isChecked(_view.GetRow(i)))
            _view.SelectRow(i);
        }
      }
      finally {
        _view.EndSelection();
        _isOther = false;
      }
    }

  }

}
