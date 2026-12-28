using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;

namespace SQLIndexManager {

  // Text cells of a grid with an icon before the text: an editor per icon, which the grid disposes of with its own
  internal sealed class IconEdits {

    private readonly GridControl _grid;
    private readonly Dictionary<(SvgImage, int), RepositoryItemTextEdit> _edits = new Dictionary<(SvgImage, int), RepositoryItemTextEdit>();

    public IconEdits(GridControl grid) {
      _grid = grid;
    }

    // Left free before the icon
    public RepositoryItemTextEdit Of(SvgImage icon, int indent = 0) {
      if (!_edits.TryGetValue((icon, indent), out RepositoryItemTextEdit edit)) {
        _edits[(icon, indent)] = edit = new RepositoryItemTextEdit { AutoHeight = false, Padding = new Padding(indent, 0, 0, 0) };
        edit.ContextImageOptions.SvgImage = icon;
        edit.ContextImageOptions.SvgImageSize = new Size(16, 16);
        _grid.RepositoryItems.Add(edit);
      }
      return edit;
    }

  }

}
