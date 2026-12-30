using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.Utils.Svg;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraGrid.Views.Grid;

namespace SQLIndexManager {

  // Keeps the columns of a grid in the settings; what the designer has changed since goes before what was saved
  public sealed class GridLayout {

    public sealed class Column {
      public string Name;
      public int Width;
      public int Position;
      public bool Frozen;
    }

    private const int SaveInterval = 500;

    public const string RestoreDefaultLayout = "Restore Default Layout";

    private readonly GridView _view;
    private readonly string _key;
    private readonly UserSettings _settings;
    private readonly Dictionary<GridColumn, Column> _designer;
    private readonly GridColumnSortInfo[] _designerSort;
    private readonly GridColumn[] _transient;
    private readonly Timer _timer = new Timer { Interval = SaveInterval };

    // transient: columns the application shows and hides itself, not a part of the layout
    public GridLayout(GridView view, string key, UserSettings settings, params string[] transient) {
      _view = view;
      _key = key;
      _settings = settings;

      List<GridColumn> columns = view.Columns.Where(_ => !transient.Contains(_.Name)).ToList();
      _transient = view.Columns.Except(columns).ToArray();
      _designer = Current(columns).ToDictionary(_ => view.Columns.ColumnByName(_.Name));
      _designerSort = view.SortInfo.Cast<GridColumnSortInfo>().Select(_ => new GridColumnSortInfo(_.Column, _.SortOrder)).ToArray();

      string saved = settings.Get(key);
      if (saved.Length > 0)
        Apply(Parse(saved));

      _timer.Tick += (s, e) => SaveNow();
      view.GridControl.Disposed += (s, e) => _timer.Dispose();
      view.ColumnWidthChanged += (s, e) => Save();
      view.ColumnPositionChanged += (s, e) => Save();

      view.OptionsCustomization.UseAdvancedCustomizationForm = DefaultBoolean.True;
      view.PopupMenuShowing += OnPopupMenuShowing;
    }

    #region The menu of a column

    // Of its items by GridStringId; one that is not here has none
    private static readonly Dictionary<GridStringId, SvgImage> MenuIcons = new Dictionary<GridStringId, SvgImage> {
      [GridStringId.MenuColumnSortAscending] = Icons.SortAscending,
      [GridStringId.MenuColumnSortDescending] = Icons.SortDescending,
      [GridStringId.MenuColumnClearSorting] = Icons.ClearSort,
      [GridStringId.MenuColumnClearAllSorting] = Icons.ClearSort,
      [GridStringId.MenuColumnRemoveColumn] = Icons.HideColumn,
      [GridStringId.MenuColumnColumnCustomization] = Icons.ColumnChooser,
      [GridStringId.MenuColumnClearFilter] = Icons.ClearFilter,
      [GridStringId.MenuColumnFilterEditor] = Icons.Filter
    };

    // Widths are the designer's or the user's, kept by the layout; the grids are not grouped
    private static readonly HashSet<GridStringId> NotInMenu = new HashSet<GridStringId> {
      GridStringId.MenuColumnBestFit, GridStringId.MenuColumnBestFitAllColumns,
      GridStringId.MenuColumnGroup, GridStringId.MenuColumnGroupBox, GridStringId.MenuGroupPanelShow
    };

    private void OnPopupMenuShowing(object sender, PopupMenuShowingEventArgs e) {
      if (e.MenuType != GridMenuType.Column) return;

      foreach (DXMenuItem item in e.Menu.Items.ToList()) {
        if (!(item.Tag is GridStringId id)) continue;

        if (NotInMenu.Contains(id)) {
          e.Menu.Items.Remove(item);
          continue;
        }

        item.ImageOptions.Image = null;
        item.ImageOptions.SvgImage = MenuIcons.TryGetValue(id, out SvgImage icon) ? icon : null;
      }

      // Not over the columns the application shows meanwhile, nor for the check box column. By the name: in a grid of the template they are others
      if (_transient.Any(_ => _.Visible) || (e.HitInfo?.Column != null && !_designer.Keys.Any(_ => _.Name == e.HitInfo.Column.Name))) return;

      e.Menu.Items.Add(RestoreDefaultLayout, Icons.ResetLayout, () => {
        ((GridView)sender).ActiveFilter.Clear(); // It is of this grid alone
        RestoreDefault();
      }, true);
    }

    #endregion

    // The designer's columns and sort, nothing frozen, no filter
    public void RestoreDefault() {
      _view.BeginUpdate();
      try {
        _view.ActiveFilter.Clear();
        _view.SortInfo.ClearAndAddRange(_designerSort);
        Apply(_designer.Values.ToList());
      }
      finally {
        _view.EndUpdate();
      }
      Save();
    }

    // The last change, when it is not written yet: the tab closes
    public void Flush() {
      if (_timer.Enabled)
        SaveNow();
    }

    // Half a second after the last call: a drag fires a change per pixel
    public void Save() {
      _timer.Stop();
      _timer.Start();
    }

    public void SaveNow() {
      _timer.Stop();

      Dictionary<string, Column> designers = _designer.Values.ToDictionary(_ => _.Name);
      string value = string.Join(";", Current(_designer.Keys).Select(_ => {
        Column designer = designers[_.Name];
        return string.Format(CultureInfo.InvariantCulture, "{0}={1},{2},{3},{4},{5}",
                             _.Name, _.Width, _.Position, designer.Width, designer.Position, _.Frozen ? 1 : 0);
      }));

      _settings.Set(_key, value);
      _settings.Save();
    }

    // Places are counted among these columns alone: the check box column and the transient ones shift VisibleIndex
    private static List<Column> Current(IEnumerable<GridColumn> columns) {
      int position = 0;
      return columns.OrderBy(_ => _.VisibleIndex)
                    .Select(_ => new Column {
                      Name = _.Name,
                      Width = _.Width,
                      Position = _.Visible ? position++ : -1,
                      Frozen = _.Fixed != FixedStyle.None
                    })
                    .ToList();
    }

    private void Apply(List<Column> layout) {
      Dictionary<string, Column> saved = new Dictionary<string, Column>();
      foreach (Column column in layout)
        saved[column.Name] = column;

      _view.BeginUpdate();
      try {
        List<KeyValuePair<GridColumn, Column>> order = new List<KeyValuePair<GridColumn, Column>>();
        foreach (KeyValuePair<GridColumn, Column> kv in _designer) {
          if (!saved.TryGetValue(kv.Key.Name, out Column column))
            column = kv.Value; // A column added since

          if (column.Width >= 10 && column.Width <= 4000)
            kv.Key.Width = column.Width;

          kv.Key.Fixed = column.Frozen ? FixedStyle.Left : FixedStyle.None;

          if (column.Position < 0)
            kv.Key.VisibleIndex = -1;
          else
            order.Add(new KeyValuePair<GridColumn, Column>(kv.Key, column));
        }

        // Frozen ones first, as the grid shows them, then left to right: each place set once the ones before it are taken
        // Of two for one place, the saved one is before the one added since
        int next = 0;
        foreach (KeyValuePair<GridColumn, Column> kv in order.OrderBy(_ => _.Value.Frozen ? 0 : 1)
                                                             .ThenBy(_ => _.Value.Position)
                                                             .ThenBy(_ => saved.ContainsKey(_.Key.Name) ? 0 : 1))
          kv.Key.VisibleIndex = next++;
      }
      finally {
        _view.EndUpdate();
      }
    }

    private List<Column> Parse(string saved) {
      List<Column> layout = new List<Column>();

      foreach (string entry in saved.Split(';')) {
        int eq = entry.LastIndexOf('=');
        if (eq <= 0) continue;

        GridColumn column = _view.Columns.ColumnByName(entry.Substring(0, eq));
        if (column == null || !_designer.TryGetValue(column, out Column designer)) continue;

        int[] parts = UserSettings.Ints(entry.Substring(eq + 1));
        if (parts == null || parts.Length < 5) continue;

        // Only over the designer's figure it was saved over: one the designer changed since is the designer's
        layout.Add(new Column {
          Name = column.Name,
          Width = parts[2] == designer.Width ? parts[0] : designer.Width,
          Position = parts[3] == designer.Position ? parts[1] : designer.Position,
          Frozen = parts[4] == 1
        });
      }

      return layout;
    }

  }

}
