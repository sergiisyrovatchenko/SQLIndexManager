using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Menu;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.UI {

  // The columns of the main grid from one start to the next
  [TestClass]
  public class GridLayoutTests {

    private const string Key = "grid.indexes";

    [TestInitialize]
    public void Reset() => Probe.ResetSettings();

    // Left to right: name:width, F for a frozen one; without the check box column
    private static string Columns(GridView view) => string.Join(" ",
      view.VisibleColumns.Cast<GridColumn>().Where(_ => view.Columns.Contains(_)).Select(_ => $"{_.Name}:{_.Width}{(_.Fixed == FixedStyle.None ? "" : "F")}"));

    private static string Shown() {
      string columns = null;
      Probe.WithTab((tab, view) => columns = Columns(view));
      return columns;
    }

    private static void Change(GridView view) {
      view.Columns["ObjectName"].Width = 333;
      view.Columns["TotalSeeks"].VisibleIndex = 2;
      view.Columns["PartitionNumber"].Visible = false;
      view.Columns["IsPK"].Visible = true;
      view.Columns["IndexName"].Fixed = FixedStyle.Left;
    }

    [TestMethod]
    public void AChangedLayout_ComesBack() => Probe.OnStaThread(() => {
      string designer = null, changed = null;
      Probe.WithTab((tab, view) => {
        designer = Columns(view);
        Change(view);
        changed = Columns(view);
      });

      StringAssert.StartsWith(designer, "FixType:");
      StringAssert.StartsWith(changed, "IndexName:220F ");
      StringAssert.Contains(changed, "ObjectName:333");
      Assert.AreEqual(changed, Shown(), "the next start");
      Assert.AreEqual(changed, Shown(), "and the one after it");
    });

    // The menu of a column's header as the grid shows it
    private static GridViewColumnMenu HeaderMenu(GridView view, string column) {
      Rectangle header = ((GridViewInfo)view.GetViewInfo()).ColumnsInfo[view.Columns[column]].Bounds;
      GridViewColumnMenu menu = new GridViewColumnMenu(view);
      menu.Init(view.Columns[column]);
      Probe.Call(view, "RaisePopupMenuShowing", new PopupMenuShowingEventArgs(GridMenuType.Column, menu, view.CalcHitInfo(new Point(header.X + header.Width / 2, header.Y + header.Height / 2)), true));
      return menu;
    }

    internal static string Icon(DXMenuItem item) =>
      typeof(Icons).GetFields().FirstOrDefault(_ => _.GetValue(null) is object icon && icon == item.ImageOptions.SvgImage)?.Name;

    private static string Items(DXPopupMenu menu) =>
      string.Join("|", menu.Items.Cast<DXMenuItem>().Where(_ => _.Visible).Select(_ => $"{(_.BeginGroup ? "- " : "")}{_.Caption}: {Icon(_)}"));

    // As in Execution Plan Viewer, in both grids
    [TestMethod]
    public void TheMenuOfAColumn_IsTheViewers() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      GridView overview = (GridView)Probe.Field<OverviewPage>(form, "overview").Grid.MainView;
      Assert.AreEqual("Sort Ascending: SortAscending|Sort Descending: SortDescending|- Hide This Column: HideColumn|Column Chooser: ColumnChooser|- Filter Editor...: Filter|- Restore Default Layout: ResetLayout",
                      Items(HeaderMenu(overview, "Server")));

      GridView view = (GridView)form.Open(Probe.Server("TEST")).Grid.MainView;
      Application.DoEvents();
      view.Columns["RowsCount"].SortOrder = ColumnSortOrder.Ascending;
      Assert.AreEqual("Sort Ascending: SortAscending|Sort Descending: SortDescending|Clear All Sorting: ClearSort|- Hide This Column: HideColumn|Column Chooser: ColumnChooser|- Filter Editor...: Filter|- Freeze Column: AutoHide|- Show Filter Row: Filter|- Restore Default Layout: ResetLayout",
                      Items(HeaderMenu(view, "RowsCount")));

      view.Columns["Progress"].Visible = true;
      Assert.IsFalse(Items(HeaderMenu(view, "RowsCount")).Contains(GridLayout.RestoreDefaultLayout), "not over the columns of a fix");
    }));

    // Every column has a check box in it; those of a fix are not the user's to show, those always there are greyed
    [TestMethod]
    public void TheColumnChooser_ListsTheColumns() => Probe.OnStaThread(() => {
      Probe.WithTab((tab, view) => {
        Assert.AreEqual(DefaultBoolean.True, view.OptionsCustomization.UseAdvancedCustomizationForm);
        Assert.AreEqual("Duration|PagesCountBefore|Progress", string.Join("|", view.Columns.Where(_ => !_.OptionsColumn.ShowInCustomizationForm).Select(_ => _.FieldName).OrderBy(_ => _)));
        Assert.AreEqual("DatabaseName|FixType|Fragmentation|IndexName|ObjectName|PagesCount|PartitionNumber|SchemaName",
                        string.Join("|", view.Columns.Where(_ => _.OptionsColumn.ShowInCustomizationForm && !_.OptionsColumn.AllowShowHide).Select(_ => _.FieldName).OrderBy(_ => _)));

        view.ShowCustomization();
        Application.DoEvents();
        Assert.IsTrue(view.CustomizationForm.Visible);
        view.Columns["RowsCount"].Visible = false;
        view.Columns["FillFactor"].Visible = true;
        view.DestroyCustomization();
      });
      Probe.WithTab((tab, view) => Assert.IsTrue(!view.Columns["RowsCount"].Visible && view.Columns["FillFactor"].Visible, "what was chosen stays"));
    });

    [TestMethod]
    public void RestoreDefaultLayout_IsTheDesigners() => Probe.OnStaThread(() => {
      string designer = Shown();
      Probe.WithTab((tab, view) => Change(view));
      Probe.WithTab((tab, view) => {
        view.Columns["RowsCount"].SortOrder = ColumnSortOrder.Descending;
        view.ActiveFilterString = "[RowsCount] > 1";
        HeaderMenu(view, "ObjectName").Items.Cast<DXMenuItem>().Single(_ => _.Caption == GridLayout.RestoreDefaultLayout).GenerateClickEvent();
        Assert.AreEqual(designer, Columns(view));
        Assert.AreEqual(0, view.SortInfo.Count, "no sort");
        Assert.IsTrue(view.ActiveFilter.IsEmpty, "no filter");
      });
      Assert.AreEqual(designer, Shown(), "the next start");
    });

    // A crash or a kill loses nothing: the layout is written soon after the change
    [TestMethod]
    public void AChange_IsSavedWithoutClosing() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      Probe.Field<Timer>(Probe.Field<GridLayout>(tab, "_layout"), "_timer").Interval = 10; // "soon" is not waited for
      view.Columns["ObjectName"].Width = 555;
      view.Columns["ObjectName"].BestFit(); // Tells of its change, as a drag does
      string width = $"ObjectName={view.Columns["ObjectName"].Width},";
      Assert.IsTrue(Probe.WaitFor(() => Settings.Store.Get(Key).Contains(width)), "a width");

      GridColumn index = view.Columns["IndexName"];
      HeaderMenu(view, "IndexName").Items.Cast<DXMenuItem>().Single(_ => _.Caption == "Freeze Column").GenerateClickEvent();
      Assert.AreEqual(FixedStyle.Left, index.Fixed);
      Assert.IsTrue(Probe.WaitFor(() => Settings.Store.Get(Key).Split(';').Any(_ => _.StartsWith("IndexName=") && _.EndsWith(",1"))), "Freeze Column");
    }));

    // Progress, Duration and Saved Space are shown while indexes are fixed, and the check boxes are gone: not the user's layout
    [TestMethod]
    public void TheColumnsOfAFix_AreNotTheLayout() => Probe.OnStaThread(() => {
      string designer = Shown();
      Probe.WithTab((tab, view) => {
        foreach (string name in new[] { "Duration", "Progress" }) {
          view.Columns[name].Visible = true;
          view.Columns[name].VisibleIndex = 0;
        }
        view.Columns["PagesCountBefore"].Visible = true;
        view.OptionsSelection.MultiSelect = false;
      });
      Assert.AreEqual(designer, Shown());
      Assert.IsFalse(Settings.Store.Get(Key).Contains("Progress="));
    });

    // The entries: width, place, the designer's width and place they were saved over, frozen
    [TestMethod]
    public void AColumnTheDesignerChanged_IsTheDesigners() => Probe.OnStaThread(() => {
      string designer = Shown();
      Settings.Store.Set(Key, "ObjectName=400,0,154,3,0;Gone=50,1,50,1,0;IndexName=300,-1,220,99,0;SchemaName=junk;TotalScans=1");
      Assert.AreEqual(designer.Replace("IndexName:220", "IndexName:300").Replace("ObjectName:160 ", "").Insert(0, "ObjectName:160 "), Shown(),
                      "the width and the place are taken apart from each other, what cannot be read is left out");
    });

    [TestMethod]
    public void AColumnThatIsGone_DoesNotStopTheWindowFromClosing() => Probe.OnStaThread(() => {
      Probe.WithTab((tab, view) => {
        view.Columns["ObjectName"].Width = 321;
        view.Columns["RowsCount"].Visible = false; // A change the grid tells of
        view.Columns.Remove(view.Columns["LastUsage"]);
      });
      StringAssert.Contains(Shown(), "ObjectName:321", "the others are saved");
    });

  }

  // Where the main window opens
  [TestClass]
  public class WindowBoundsTests {

    [TestInitialize]
    public void Reset() {
      Probe.ResetSettings();
      foreach (string key in new[] { "win.bounds", "win.state" })
        Settings.Store.Set(key, "");
    }

    private static Rectangle SomeBounds() => new Rectangle(Screen.PrimaryScreen.WorkingArea.Location + new Size(20, 30), new Size(1000, 640));

    [TestMethod]
    public void SizeAndPlace_ComeBack() => Probe.OnStaThread(() => {
      Probe.WithWindow(form => {
        Assert.AreEqual(FormWindowState.Maximized, form.WindowState, "the first start");
        form.WindowState = FormWindowState.Normal;
        form.Bounds = SomeBounds();
      });
      Probe.WithWindow(form => {
        Assert.AreEqual($"Normal {SomeBounds()}", $"{form.WindowState} {form.Bounds}");
        form.WindowState = FormWindowState.Maximized;
      });
      Probe.WithWindow(form => {
        Assert.AreEqual(FormWindowState.Maximized, form.WindowState);
        form.WindowState = FormWindowState.Normal;
        Assert.AreEqual(SomeBounds(), form.Bounds, "the size under the maximized one");
      });
    });

    [TestMethod]
    public void BoundsThatDoNotFit_AreNotUsed() => Probe.OnStaThread(() => {
      foreach (string bounds in new[] { "90000,90000,1200,800", "10,10,300,200", "10,10", "a,b,c,d" }) {
        Settings.Store.Set("win.bounds", bounds);
        Settings.Store.Set("win.state", "Normal");
        Probe.WithWindow(form => Assert.AreEqual(FormWindowState.Maximized, form.WindowState, bounds));
      }
    });

  }

  // The look of Execution Plan Viewer in every window
  [TestClass]
  public class LookTests {

    private const string Skin = "Office 2016 Colorful";

    [TestInitialize]
    public void Reset() => Probe.ResetSettings();

    private static List<Form> Forms() => new List<Form> {
      new MainBox(), new ConnectionBox(), new SettingsBox(new Options()), new ErrorBox(new Exception("test"), "test", null), new SplashScreenBox(), Databases()
    };

    [TestMethod]
    public void EveryForm_HasTheSkinAndTheFont() => Probe.OnStaThread(() => {
      foreach (Form form in Forms())
        using (form) {
          form.CreateControl();
          if (form is XtraForm window)
            Assert.AreEqual(Skin, window.LookAndFeel.ActiveSkinName, form.Name);
          foreach (Control control in Probe.AllControls(form)) {
            if (!(form is ErrorBox && control is MemoEdit || control.Parent is MemoEdit)) // The details are in Consolas
              Assert.AreEqual("Segoe UI", control.Font.Name, $"{form.Name}.{control.Name}");
            if (control is BaseControl drawn)
              Assert.AreEqual(Skin, drawn.LookAndFeel.ActiveSkinName, $"{form.Name}.{control.Name}");
          }
        }
    });

    // The font makes the buttons higher, a checkbox with a height of its own would stay above their middle
    [TestMethod]
    public void TheCheckboxOfSettings_IsInLineWithTheButtons() => Probe.OnStaThread(() => {
      using (SettingsBox form = new SettingsBox(new Options())) {
        form.Show();
        Control box = form.Controls["boxShowSettingsWhenConnectionChanged"], button = form.Controls["buttonOK"];
        Assert.AreEqual($"{button.Top} {button.Height}", $"{box.Top} {box.Height}");
      }
    });

    // As in Execution Plan Viewer: only the font gives the height of rows and headers, no grid and no column editor
    [TestMethod]
    public void TheRowsOfEveryGrid_AreAsHighAsTheirText() => Probe.OnStaThread(() => {
      string plain;
      using (Form form = new Form())
      using (GridControl grid = new GridControl { Dock = DockStyle.Fill }) {
        GridView view = new GridView(grid);
        view.OptionsView.ShowIndicator = false;
        view.Columns.Add(new GridColumn { FieldName = "IndexName", Visible = true });
        grid.MainView = view;
        form.Controls.Add(grid);
        form.Show();
        plain = Heights(view, new List<Index> { new Index() });
      }

      Probe.WithTab((form, view) => Assert.AreEqual(plain, Heights(view, new List<Index> { new Index() }), "indexes"));

      using (DatabaseBox form = Databases()) {
        typeof(DatabaseBox).GetField("_scanning", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(form, true); // No server is asked
        form.Show();
        Assert.AreEqual(plain, Heights(Probe.Field<GridView>(form, "view"), new List<Database> { new Database() }), "databases");
      }
    });

    private static string Heights(GridView view, object rows) {
      view.GridControl.DataSource = rows;
      Application.DoEvents();
      GridViewInfo info = (GridViewInfo)view.GetViewInfo();
      Assert.AreEqual(1, info.RowsInfo.Count);
      return $"row {info.RowsInfo[0].TotalBounds.Height}, header {info.ColumnRowHeight}";
    }

    [TestMethod]
    public void TheProgressOfAFix_IsAnIcon() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      Index done = new Index { Progress = FixStatus.Done }, waiting = new Index();
      view.Columns["Progress"].Visible = true;
      view.Columns["Progress"].VisibleIndex = 0;
      view.GridControl.DataSource = new List<Index> { done, waiting };
      view.FocusedRowHandle = GridControl.InvalidRowHandle;
      Application.DoEvents();

      GridViewInfo info = (GridViewInfo)view.GetViewInfo();
      using (Bitmap image = new Bitmap(view.GridControl.Width, view.GridControl.Height)) {
        view.GridControl.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
        int Colours(int row) {
          Rectangle cell = Rectangle.Inflate(info.GetGridCellInfo(row, view.Columns["Progress"]).Bounds, -2, -2);
          return Enumerable.Range(0, cell.Width * cell.Height).Select(_ => image.GetPixel(cell.X + _ % cell.Width, cell.Y + _ / cell.Width).ToArgb()).Distinct().Count();
        }
        Assert.IsTrue(Colours(0) > 1, "the icon is drawn");
        Assert.AreEqual(1, Colours(1), "nothing without one, no text either");
      }
    }));

    [TestMethod]
    public void AWarning_IsAFlagBeforeTheIndex() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      WarningType?[] warnings = { WarningType.UNUSED, WarningType.OVERLAP, WarningType.DUPLICATE, null };
      view.GridControl.DataSource = warnings.Select(_ => new Index { IndexName = "I", Warning = _ }).ToList();
      Application.DoEvents();

      GridViewInfo info = (GridViewInfo)view.GetViewInfo();
      string Flag(int row, string column) {
        object icon = (info.GetGridCellInfo(row, view.Columns[column]).Editor as DevExpress.XtraEditors.Repository.RepositoryItemTextEdit)?.ContextImageOptions.SvgImage;
        return icon == null ? "" : typeof(Icons).GetFields().Single(_ => _.GetValue(null) == icon).Name;
      }
      Assert.AreEqual("FlagGreen|FlagYellow|FlagRed|", string.Join("|", Enumerable.Range(0, 4).Select(_ => Flag(_, "IndexName"))));
      Assert.AreEqual("", Flag(0, "ObjectName"), "in its column alone");
      Assert.AreEqual(1, info.RowsInfo.Select(_ => _.TotalBounds.Height).Distinct().Count(), "a flag makes no row higher");
    }));

    // The list of the Fix column has the icons of the menu of a row, and room for every operation
    [TestMethod]
    public void TheListOfOperations_HasTheIconsOfTheMenu() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      view.GridControl.DataSource = new List<Index> { new Index { ObjectName = "T", IndexType = IndexType.NONCLUSTERED, IsAllowReorganize = true, IsTable = true } };
      view.FocusedColumn = view.Columns["FixType"];
      view.ShowEditor();
      LookUpEdit list = (LookUpEdit)view.ActiveEditor;
      list.ShowPopup();
      Application.DoEvents();
      object[] rows = ((System.Collections.IEnumerable)list.Properties.DataSource).Cast<object>().ToArray();
      T Value<T>(object row, string name) => (T)row.GetType().GetProperty(name).GetValue(row);
      Assert.IsTrue(rows.Length > 5 && rows.All(_ => Value<object>(_, "Icon") == Value<IndexOp>(_, "Fix").Icon()));
      Assert.AreEqual(rows.Length, list.Properties.DropDownRows);
      Assert.IsTrue(((DevExpress.Utils.Win.IPopupControl)list).PopupWindow.ClientSize.Height >= rows.Length * list.Properties.DropDownItemHeight, "the last one is not cut");
      list.ClosePopup();
    }));

    // The bars of every grid are of the palette of Execution Plan Viewer: plain, with an outline
    [TestMethod]
    public void TheBars_AreInTheViewersColours() => Probe.OnStaThread(() => Probe.WithWindow(form => {
      string[] palette = { "F8C6C5", "C2DBF8", "CFECC2", "C0ECE7", "DCCEF1", "FBF0B0", "E0EDFB", "DFF5F3", "FDF7D7", "E7F5E0" }; // The last four are half as strong, of the used space and of the usage
      GridView indexes = (GridView)form.Open(Probe.Server("TEST")).Grid.MainView, overview = (GridView)Probe.Field<OverviewPage>(form, "overview").Grid.MainView;
      using (DatabaseBox databases = Databases())
        foreach (GridView view in new[] { indexes, overview, Probe.Field<GridView>(databases, "view") })
          foreach (GridFormatRule rule in view.FormatRules) {
            AppearanceObject look = ((FormatConditionRuleDataBar)rule.Rule).Appearance;
            CollectionAssert.Contains(palette, $"{look.BackColor.ToArgb() & 0xFFFFFF:X6}", rule.Name);
            Assert.IsTrue(look.BackColor == look.BackColor2 && look.BorderColor.GetBrightness() < look.BackColor.GetBrightness(), rule.Name);
          }
    }));

    // A full bar leaves one pixel to the lines of the grid above, on the left and below
    [TestMethod]
    public void ABar_FillsItsCell() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      view.GridControl.DataSource = new List<Index> { new Index(), new Index { Fragmentation = 100 }, new Index { Fragmentation = 0 } };
      view.FocusedRowHandle = GridControl.InvalidRowHandle;
      Application.DoEvents();

      using (Bitmap image = new Bitmap(view.GridControl.Width, view.GridControl.Height)) {
        view.GridControl.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
        Rectangle Cell(int row) => ((GridViewInfo)view.GetViewInfo()).GetGridCellInfo(row, view.Columns["Fragmentation"]).Bounds;
        bool IsBar(int x, int y) => image.GetPixel(x, y).ToArgb() == Color.FromArgb(0xF8, 0xC6, 0xC5).ToArgb();

        Rectangle cell = Cell(1);
        int[] rows = Enumerable.Range(cell.Y, cell.Height).Where(y => IsBar(cell.X + 5, y)).ToArray(), columns = Enumerable.Range(cell.X, cell.Width).Where(x => IsBar(x, cell.Y + 3)).ToArray();
        Assert.AreEqual($"2 {cell.Height - 4}", $"{rows.First() - cell.Y} {rows.Length}", "inside of the outline; the bounds have the line below in them");
        Assert.AreEqual(2, columns.First() - cell.X);
        Assert.IsTrue(columns.Last() > cell.Right - 5);
        Assert.IsFalse(Enumerable.Range(Cell(2).X, 10).Any(x => IsBar(x, Cell(2).Y + 5)), "none for nothing");
      }
    }));

    // One version for the whole solution (Version.cs in its root)
    [TestMethod]
    public void TheVersion_IsOfTheSolution() {
      System.Reflection.Assembly app = typeof(MainBox).Assembly;
      Assert.AreEqual(app.GetName().Version, GetType().Assembly.GetName().Version);
      System.Diagnostics.FileVersionInfo file = System.Diagnostics.FileVersionInfo.GetVersionInfo(app.Location);
      Assert.AreEqual($"{AppInfo.Version}.0 {AppInfo.Version}.0", $"{file.FileVersion} {file.ProductVersion}");
    }

    // The menu of a row: every command has its icon, an operation of a fix the one of its kind
    [TestMethod]
    public void TheMenuOfARow_HasIcons() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      view.GridControl.DataSource = new List<Index> { new Index { ObjectName = "T" } };
      Application.DoEvents();
      Rectangle cell = ((GridViewInfo)view.GetViewInfo()).GetGridCellInfo(0, view.Columns["ObjectName"]).Bounds;
      DevExpress.XtraGrid.Menu.GridViewMenu menu = new DevExpress.XtraGrid.Menu.GridViewMenu(view);
      Probe.Call(tab, "GridPopupMenuShowing", view, new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs(GridMenuType.Row, menu, view.CalcHitInfo(new Point(cell.X + 3, cell.Y + 3)), true));

      string Icon(DevExpress.Utils.Menu.DXMenuItem item) => GridLayoutTests.Icon(item);
      string Items(System.Collections.IEnumerable items) => string.Join("|", items.Cast<DevExpress.Utils.Menu.DXMenuItem>().Select(_ => $"{_.Caption}: {Icon(_)}"));

      Assert.AreEqual("Change Fix Action: Swap|Copy Fix Script: Script|Copy Value: TextBlock|Filter Value: Filter|Exclude Value: ClearFilter|Show Filter Row: Filter", Items(menu.Items));
      string[] kinds = ((DevExpress.Utils.Menu.DXSubMenuItem)menu.Items[0]).Items.Cast<DevExpress.Utils.Menu.DXMenuItem>().Select(Icon).ToArray();
      Assert.AreEqual("Indexes 9|Stats 3|Eraser 1|Close 1|Cancel 1|StepForward 1", string.Join("|", kinds.GroupBy(_ => _).Select(_ => $"{_.Key} {_.Count()}")));
    }));

    // How an index is made is told over its name alone
    [TestMethod]
    public void TheScriptOfAnIndex_IsOverItsName() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      view.GridControl.DataSource = new List<Index> { new Index { DatabaseName = "db", SchemaName = "dbo", ObjectName = "T", IndexName = "IX_T", IndexType = IndexType.NONCLUSTERED, IndexColumns = "[ID]", FileGroupName = "PRIMARY", FixType = IndexOp.REBUILD } };
      Application.DoEvents();
      bool IsTold(string field) {
        Rectangle cell = ((GridViewInfo)view.GetViewInfo()).GetGridCellInfo(0, view.Columns[field]).Bounds;
        DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs e = new DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs(view.GridControl, null, null, new Point(cell.X + 5, cell.Y + 5));
        Probe.Call(tab, "GetActiveObjectInfo", null, e);
        return e.Info != null;
      }
      Assert.AreEqual("FixType|IndexName", string.Join("|", new[] { "FixType", "DatabaseName", "ObjectName", "IndexName", "IndexType", "PagesCount", "RowsCount" }.Where(IsTold)), "that of the fix is another one");
    }));

    // The row to filter by comes and goes by the menu; its cells can be typed in only meanwhile, for nothing else in them has the focus
    [TestMethod]
    public void TheFilterRow_IsShownByTheMenu() => Probe.OnStaThread(() => Probe.WithTab((tab, view) => {
      Index Ix(int i) => new Index { ObjectName = $"T{i}", IndexType = i % 2 == 0 ? IndexType.NONCLUSTERED : IndexType.CLUSTERED, FixType = i < 4 ? IndexOp.REBUILD : IndexOp.REORGANIZE, PagesCount = i * 128, RowsCount = i, Fragmentation = i, IndexStats = new DateTime(2026, 1, i, 5, 0, 0) };
      List<Index> indexes = Enumerable.Range(1, 12).Select(Ix).ToList();
      view.GridControl.DataSource = indexes;
      Application.DoEvents();

      string Focusable() => string.Join("|", view.Columns.Where(_ => _.OptionsColumn.AllowFocus).Select(_ => _.FieldName));
      string before = Focusable();
      void Press(string caption) {
        view.TopRowIndex = 0;
        view.MakeColumnVisible(view.Columns["ObjectName"]);
        Application.DoEvents();
        Rectangle cell = ((GridViewInfo)view.GetViewInfo()).GetGridCellInfo(0, view.Columns["ObjectName"]).Bounds;
        DevExpress.XtraGrid.Menu.GridViewMenu menu = new DevExpress.XtraGrid.Menu.GridViewMenu(view);
        Probe.Call(tab, "GridPopupMenuShowing", view, new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs(GridMenuType.Row, menu, view.CalcHitInfo(new Point(cell.X + 3, cell.Y + 3)), true));
        menu.Items.Cast<DevExpress.Utils.Menu.DXMenuItem>().Single(_ => _.Caption == caption).GenerateClickEvent();
        Application.DoEvents();
      }

      Assert.IsFalse(view.OptionsView.ShowAutoFilterRow, "not until it is asked for");
      Press("Show Filter Row");
      Assert.IsTrue(view.OptionsView.ShowAutoFilterRow && view.Columns["ObjectName"].OptionsColumn.AllowFocus && view.Columns["PagesCount"].OptionsColumn.AllowFocus);
      int Shown(string field, object value) {
        view.ActiveFilter.Clear();
        view.SetRowCellValue(GridControl.AutoFilterRowHandle, field, value);
        return view.DataRowCount;
      }
      Assert.AreEqual("4 6 3 3 5 2", string.Join(" ", Shown("ObjectName", "1"), Shown("IndexType", "non"), Shown("FixType", "build"), Shown("PagesCount", 1280L), Shown("RowsCount", 8L), Shown("Fragmentation", 11.0)));

      // By the value of a cell it is just that one, whatever the row does with what is typed
      view.ActiveFilter.Clear();
      foreach ((string field, int count) in new[] { ("ObjectName", 1), ("IndexType", 6), ("FixType", 3), ("PagesCount", 1), ("RowsCount", 1), ("IndexStats", 1), ("LastUsage", 12) }) {
        view.FocusedRowHandle = view.LocateByValue("ObjectName", "T1");
        Probe.Call(tab, "FilterValue", view.Columns[field]);
        Assert.AreEqual(count, view.DataRowCount, field);
        view.ActiveFilter.Clear();
      }

      Assert.AreEqual("4 5 6", string.Join(" ", Shown("ObjectName", "1"), Shown("RowsCount", 8L), Shown("IndexType", "non")), "then the row is as it was");
      Shown("ObjectName", "1");
      Press("Hide Filter Row");
      Assert.AreEqual($"False 4 {before}", $"{view.OptionsView.ShowAutoFilterRow} {view.DataRowCount} {Focusable()}", "what is filtered stays so");
    }));

    // What the search hides stays chosen
    [TestMethod]
    public void TheSearchOfDatabases_KeepsThoseChosen() => Probe.OnStaThread(() => {
      const System.Reflection.BindingFlags any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
      using (DatabaseBox form = Databases()) {
        typeof(DatabaseBox).GetField("_scanning", any).SetValue(form, true); // No server is asked
        form.Show();
        typeof(DatabaseBox).GetField("_databases", any).SetValue(form, new[] { "HR", "Sales", "Stock" }.Select(_ => new Database { DatabaseName = _ }).ToList());
        Probe.Call(form, "ScanDatabasesFinish");

        GridView view = Probe.Field<GridView>(form, "view");
        SimpleButton ok = Probe.Field<SimpleButton>(form, "buttonOK");
        Assert.IsFalse(ok.Enabled);
        view.SelectRow(view.LocateByValue("DatabaseName", "HR"));
        Assert.IsTrue(ok.Enabled);

        view.ApplyFindFilter("Sales");
        Application.DoEvents();
        view.SelectRow(view.LocateByValue("DatabaseName", "Sales"));
        Assert.AreEqual("HR|Sales", string.Join("|", form.GetDatabases()), "the one hidden too");

        view.ApplyFindFilter("HR"); // As many rows as before
        Application.DoEvents();
        Assert.IsTrue(view.IsRowSelected(0), "checked again");
        view.UnselectRow(0);
        view.ApplyFindFilter("");
        Application.DoEvents();
        Assert.AreEqual("Sales|1", $"{string.Join("|", form.GetDatabases())}|{view.SelectedRowsCount}");
      }
    });

    private static DatabaseBox Databases() =>
      new DatabaseBox(new RecentHost { Server = "", ServerInfo = new ServerInfo("", "RTM", "", "Developer Edition", "16.0.1000", false) });

    // Icon, name with the version at its top right corner, copyright: one under another, nothing over an edge or cut
    [TestMethod]
    public void TheSplash_ShowsNameVersionAndCopyright() => Probe.OnStaThread(() => {
      using (SplashScreenBox form = new SplashScreenBox()) {
        form.Show();
        LabelControl name = Probe.Field<LabelControl>(form, "_name"), version = Probe.Field<LabelControl>(form, "_version"), copyright = Probe.Field<LabelControl>(form, "_copyright");
        Assert.AreEqual($"SQL Index Manager|{AppInfo.Version}|© {AppInfo.Copyright}", $"{name.Text}|{version.Text}|{copyright.Text}");
        Assert.AreEqual(new Size(401, 224), form.ClientSize, "the size of Execution Plan Viewer's");

        int nameRight = name.Left + (name.Width + name.CalcBestSize().Width) / 2;
        Assert.AreEqual(nameRight, version.Left, "the version starts where the name ends");
        Assert.IsTrue(version.Top < name.Top && name.Bottom <= copyright.Top, "one under another");
        foreach (LabelControl label in new[] { name, version, copyright }) {
          Assert.IsTrue(form.ClientRectangle.Contains(label.Bounds), $"{label.Name} is inside");
          Assert.IsTrue(label.Height >= label.CalcBestSize().Height, $"{label.Name} is not cut");
        }
      }
    });

  }

}
