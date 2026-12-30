using DevExpress.Utils.Drawing;
using DevExpress.XtraGrid;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SQLIndexManager {

  internal static class TileMap {

    private const int Gap = 6; // Between the groups
    private const int Pad = 3;
    private const int IconSize = 16;

    private static readonly Color Field = Color.FromArgb(0xF0, 0xF0, 0xF0); // As around an open row
    private static readonly Color Frame = Color.FromArgb(0x99, 0xC2, 0xEE); // Of the chosen ones
    private static readonly Color Text = Color.FromArgb(0x20, 0x20, 0x20);
    private static readonly Color Rest = Color.FromArgb(0xE6, 0xE9, 0xED); // Of the others: not a colour of a group
    private static readonly Color ShareText = Color.FromArgb(0x33, 0x33, 0x33);

    // Where each tile is. A group without tiles leaves its room to the others
    public static List<(BiggestTile Tile, Rectangle Bounds)> Arrange(IEnumerable<BiggestTile> tiles, Rectangle place) {
      List<(BiggestTile, Rectangle)> arranged = new List<(BiggestTile, Rectangle)>();
      List<List<BiggestTile>> groups = tiles.GroupBy(_ => _.Group).OrderBy(_ => _.Key).Select(_ => _.ToList()).ToList();
      double width = (place.Width - Gap * (groups.Count - 1.0)) / groups.Count;
      if (width < 1 || place.Height < 1) return arranged;

      for (int i = 0; i < groups.Count; i++)
        Arrange(groups[i], new RectangleF((float)(place.X + i * (width + Gap)), place.Y, (float)width, place.Height), arranged);
      return arranged;
    }

    // Row by row along the shorter side of what is left, each as long as its tiles come nearer to squares. The biggest is first, the others
    // are at the end, whatever their size
    private static void Arrange(List<BiggestTile> tiles, RectangleF left, List<(BiggestTile, Rectangle)> arranged) {
      double scale = (double)left.Width * left.Height / tiles.Sum(_ => (double)_.Value);
      for (int from = 0, count; from < tiles.Count; from += count) {
        double side = Math.Min(left.Width, left.Height), area = 0, worst = double.MaxValue, smallest = double.MaxValue, biggest = 0;
        for (count = 0; from + count < tiles.Count; count++) {
          double next = tiles[from + count].Value * scale, longer = area + next;
          (smallest, biggest) = (Math.Min(smallest, next), Math.Max(biggest, next));
          double ratio = Math.Max(side * side * biggest / (longer * longer), longer * longer / (side * side * smallest));
          if (ratio > worst) break;
          (worst, area) = (ratio, longer);
        }
        count = Math.Max(count, 1);

        bool isColumn = left.Width >= left.Height;
        float depth = from + count == tiles.Count ? (isColumn ? left.Width : left.Height) : side > 0 ? (float)(area / side) : 0; // The last row takes all that is left
        float at = isColumn ? left.Y : left.X;
        foreach (BiggestTile tile in tiles.GetRange(from, count)) {
          float length = area > 0 ? (float)(tile.Value * scale / area * side) : 0;
          RectangleF bounds = isColumn ? new RectangleF(left.X, at, depth, length) : new RectangleF(at, left.Y, length, depth);
          // By the edges: those of neighbours are the same
          arranged.Add((tile, Rectangle.FromLTRB((int)Math.Round(bounds.Left), (int)Math.Round(bounds.Top), (int)Math.Round(bounds.Right), (int)Math.Round(bounds.Bottom))));
          at += length;
        }
        left = isColumn ? new RectangleF(left.X + depth, left.Y, Math.Max(0, left.Width - depth), left.Height) : new RectangleF(left.X, left.Y + depth, left.Width, Math.Max(0, left.Height - depth));
      }
    }

    // The outlines are shared: a pixel is left for the last ones
    private static Rectangle Inside(Rectangle place) => new Rectangle(place.X, place.Y, place.Width - 1, place.Height - 1);

    public static BiggestTile At(IEnumerable<BiggestTile> tiles, Rectangle place, Point point) =>
      Arrange(tiles, Inside(place)).Find(_ => _.Bounds.Contains(point)).Tile;

    // chosen: null or the row framed in every group, with its indexes or its table
    public static void Draw(GridControl grid, GraphicsCache cache, IEnumerable<BiggestTile> tiles, DatabaseStorage chosen, Rectangle place, Font font) {
      cache.FillRectangle(Field, place);
      using (Font bold = new Font(font, FontStyle.Bold), large = new Font(font.FontFamily, font.Size * 1.5f, font.Style, font.Unit))
        foreach ((BiggestTile tile, Rectangle bounds) in Arrange(tiles, Inside(place))) {
          Color color = tile.Row == null ? Rest : BarColors.Tint(BarColors.Of(tile.Group), tile.Part);
          cache.FillRectangle(cache.GetSolidBrush(color), bounds);
          cache.DrawRectangle(cache.GetPen(Color.FromArgb(color.R * 3 / 4, color.G * 3 / 4, color.B * 3 / 4)), new Rectangle(bounds.X, bounds.Y, bounds.Width + 1, bounds.Height + 1)); // One line with the neighbours
          DrawText(grid, cache, tile, Rectangle.FromLTRB(bounds.X + 1 + Pad, bounds.Y + 1 + Pad, bounds.Right - Pad, bounds.Bottom - Pad), bold, font, large);
          if (tile.IsChosenWith(chosen))
            for (int i = 1; i <= 3; i++)
              cache.DrawRectangle(cache.GetPen(Frame), new Rectangle(bounds.X + i, bounds.Y + i, bounds.Width + 1 - 2 * i, bounds.Height + 1 - 2 * i));
        }
    }

    private const TextFormatFlags Whole = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.PreserveGraphicsClipping;
    private const TextFormatFlags Line = Whole | TextFormatFlags.EndEllipsis;

    private static void DrawText(GridControl grid, GraphicsCache cache, BiggestTile tile, Rectangle place, Font bold, Font font, Font large) {
      int header = bold.Height + font.Height;

      // The share is in the middle, if it fits there whole and clear of what is above
      Size size = TextRenderer.MeasureText(cache.Graphics, tile.Percent, large, Size.Empty, Whole);
      int top = place.Y + (place.Height - size.Height) / 2;
      if (size.Width <= place.Width && top >= place.Y + header + Pad)
        TextRenderer.DrawText(cache.Graphics, tile.Percent, large, new Rectangle(place.X + (place.Width - size.Width) / 2, top, size.Width, size.Height), ShareText, Whole);

      if (place.Height < bold.Height || place.Width < 2 * bold.Height) return; // Of a few letters only the dots would be seen

      if (tile.Row != null && place.Height >= IconSize && place.Width >= 5 * IconSize) {
        GridMethod.DrawIcon(grid, cache, tile.Row is DatabaseIndex ? Icons.Indexes : Icons.Table, new Rectangle(place.X, place.Y, IconSize, IconSize));
        place = Rectangle.FromLTRB(place.X + IconSize + Pad + 1, place.Y, place.Right, place.Bottom);
      }
      TextRenderer.DrawText(cache.Graphics, tile.Name, bold, new Rectangle(place.X, place.Y, place.Width, bold.Height), Text, Line);
      if (place.Height >= header)
        TextRenderer.DrawText(cache.Graphics, tile.Figure, font, new Rectangle(place.X, place.Y + bold.Height, place.Width, font.Height), Text, Line);
    }

  }

}
