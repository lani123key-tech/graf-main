using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Media;
using System.Windows.Shapes;
using Paint_2.Models;

namespace Paint_2.Services
{

    public static class SvgExporter
    {
        public static void Save(List<DrawnShape> shapes, double canvasWidth, double canvasHeight, string path)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"" + Num(canvasWidth)
                        + "\" height=\"" + Num(canvasHeight)
                        + "\" viewBox=\"0 0 " + Num(canvasWidth) + " " + Num(canvasHeight) + "\">");

            foreach (DrawnShape shape in shapes)
            {
                string strokeColor = GetColor(shape.Visual.Stroke);
                string fillColor = GetColor(shape.Visual.Fill);
                double thick = shape.Visual.StrokeThickness;

                if (shape.Type == ShapeType.Rectangle)
                {
                    double x = shape.X - shape.W / 2.0;
                    double y = canvasHeight - (shape.Y + shape.H / 2.0);
                    sb.AppendLine("  <rect x=\"" + Num(x) + "\" y=\"" + Num(y)
                                + "\" width=\"" + Num(shape.W) + "\" height=\"" + Num(shape.H)
                                + "\" fill=\"" + fillColor + "\" stroke=\"" + strokeColor
                                + "\" stroke-width=\"" + Num(thick) + "\" />");
                }
                else if (shape.Type == ShapeType.Circle)
                {
                    double cx = shape.X;
                    double cy = canvasHeight - shape.Y;
                    double rx = shape.W / 2.0;
                    double ry = shape.H / 2.0;
                    sb.AppendLine("  <ellipse cx=\"" + Num(cx) + "\" cy=\"" + Num(cy)
                                + "\" rx=\"" + Num(rx) + "\" ry=\"" + Num(ry)
                                + "\" fill=\"" + fillColor + "\" stroke=\"" + strokeColor
                                + "\" stroke-width=\"" + Num(thick) + "\" />");
                }
                else if (shape.Type == ShapeType.Line)
                {
                    double x1 = shape.X;
                    double y1 = canvasHeight - shape.Y;
                    double x2 = shape.W;
                    double y2 = canvasHeight - shape.H;
                    sb.AppendLine("  <line x1=\"" + Num(x1) + "\" y1=\"" + Num(y1)
                                + "\" x2=\"" + Num(x2) + "\" y2=\"" + Num(y2)
                                + "\" stroke=\"" + strokeColor
                                + "\" stroke-width=\"" + Num(thick) + "\" />");
                }
                else if (shape.Type == ShapeType.Polygon)
                {
                    Polygon poly = shape.Visual as Polygon;
                    if (poly != null)
                    {
                        sb.Append("  <polygon points=\"");
                        foreach (System.Windows.Point p in poly.Points)
                        {
                            sb.Append(Num(p.X) + "," + Num(p.Y) + " ");
                        }
                        sb.AppendLine("\" fill=\"" + fillColor + "\" stroke=\"" + strokeColor
                                    + "\" stroke-width=\"" + Num(thick) + "\" />");
                    }
                }
            }

            sb.AppendLine("</svg>");
            File.WriteAllText(path, sb.ToString());
        }

        private static string Num(double val)
        {
            return val.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static string GetColor(Brush brush)
        {
            if (brush == null || brush == Brushes.Transparent)
            {
                return "none";
            }

            SolidColorBrush solid = brush as SolidColorBrush;
            if (solid != null)
            {
                Color c = solid.Color;
                return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
            }

            return "black";
        }
    }
}