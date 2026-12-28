using System;
using DevExpress.Utils.Menu;
using DevExpress.Utils.Svg;

namespace SQLIndexManager {

  internal static class MenuItems {

    public static DXMenuItem Add(this DXMenuItemCollection items, string caption, SvgImage icon, Action click, bool beginGroup = false) {
      DXMenuItem item = new DXMenuItem(caption, (s, e) => click()) { BeginGroup = beginGroup, ImageOptions = { SvgImage = icon } };
      items.Add(item);
      return item;
    }

  }

}
