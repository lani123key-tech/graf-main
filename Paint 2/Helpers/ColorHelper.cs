using System.Windows.Media;
using Color = System.Windows.Media.Color;
using DrawingColor = System.Drawing.Color;

namespace Paint_2.Helpers
{
    public static class ColorHelper
    {
        public static SolidColorBrush BrushFromDrawingColor(DrawingColor c)
        {
            Color wpfColor = Color.FromArgb(c.A, c.R, c.G, c.B);
            return new SolidColorBrush(wpfColor);
        }

        public static DrawingColor DrawingColorFromBrush(Brush brush)
        {
            SolidColorBrush solid = brush as SolidColorBrush;
            if (solid == null)
            {
                return DrawingColor.Black;
            }

            Color c = solid.Color;
            return DrawingColor.FromArgb(c.A, c.R, c.G, c.B);
        }
    }
}