using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SQLIndexManager {

  // Where the main window was when it was closed, in the settings
  internal static class WindowPlace {

    // Not smaller than the designer's minimum and on a current screen, else it stays the designer's: maximized
    public static void Restore(Form form) {
      int[] n = UserSettings.Ints(Settings.Store.Get("win.bounds"));
      if (n?.Length != 4) return;

      Rectangle rect = new Rectangle(n[0], n[1], n[2], n[3]);
      if (rect.Width < form.MinimumSize.Width || rect.Height < form.MinimumSize.Height || !Screen.AllScreens.Any(_ => _.WorkingArea.IntersectsWith(rect)))
        return;

      form.WindowState = FormWindowState.Normal;
      form.Bounds = rect;
      if (Settings.Store.Get("win.state") == nameof(FormWindowState.Maximized))
        form.WindowState = FormWindowState.Maximized;
    }

    // A minimized one opens as a normal one
    public static void Save(Form form) {
      Rectangle r = form.WindowState == FormWindowState.Normal ? form.Bounds : form.RestoreBounds;
      Settings.Store.Set("win.bounds", string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", r.X, r.Y, r.Width, r.Height));
      Settings.Store.Set("win.state", form.WindowState == FormWindowState.Maximized ? nameof(FormWindowState.Maximized) : nameof(FormWindowState.Normal));
    }

  }

}
