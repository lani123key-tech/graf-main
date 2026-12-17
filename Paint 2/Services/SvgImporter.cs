using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Linq;
using Paint_2.Models;

namespace Paint_2.Services
{
    public static class SvgImporter
    {
        public static List<DrawnShape> Load(string path, double canvasWidth, double canvasHeight)
        {
            List<DrawnShape> result = new List<DrawnShape>();

            XDocument doc = XDocument.Load(path);
            XElement root = doc.Root;
            if (root == null)
            {
                return result;
            }

            foreach (XElement el in root.Elements())
            {
                string name = el.Name.LocalName;

                if (name == "rect")
                {
                    double x = GetDouble(el, "x");
                    double y = GetDouble(el, "y");
                    double w = GetDouble(el, "width");
                    double h = GetDouble(el, "height");

                    Brush stroke = GetBrush(el, "stroke");
                    Brush fill = GetBrush(el, "fill");
                    double thick = GetDouble(el, "stroke-width", 2);

                    double cx = x + w / 2.0;
                    double cy = canvasHeight - (y + h / 2.0);

                    DrawnShape ds = ShapeFactory.CreateRectangle((int)cx, (int)cy, (int)w, (int)h, stroke, fill);
                    ds.Visual.StrokeThickness = thick;
                    result.Add(ds);
                }
                else if (name == "ellipse")
                {
                    double cx = GetDouble(el, "cx");
                    double cy = GetDouble(el, "cy");
                    double rx = GetDouble(el, "rx");
                    double ry = GetDouble(el, "ry");

                    Brush stroke = GetBrush(el, "stroke");
                    Brush fill = GetBrush(el, "fill");
                    double thick = GetDouble(el, "stroke-width", 2);

                    double centerX = cx;
                    double centerY = canvasHeight - cy;

                    DrawnShape ds = ShapeFactory.CreateCircle((int)centerX, (int)centerY, (int)(rx * 2), (int)(ry * 2), stroke, fill);
                    ds.Visual.StrokeThickness = thick;
                    result.Add(ds);
                }
                else if (name == "line")
                {
                    double x1 = GetDouble(el, "x1");
                    double y1 = GetDouble(el, "y1");
                    double x2 = GetDouble(el, "x2");
                    double y2 = GetDouble(el, "y2");

                    Brush stroke = GetBrush(el, "stroke");
                    double thick = GetDouble(el, "stroke-width", 2);

                    double yy1 = canvasHeight - y1;
                    double yy2 = canvasHeight - y2;

                    DrawnShape ds = ShapeFactory.CreateLine((int)x1, (int)yy1, (int)x2, (int)yy2, stroke, canvasHeight);
                    ds.Visual.StrokeThickness = thick;
                    result.Add(ds);
                }
                else if (name == "polygon")
                {
                    string pointsStr = el.Attribute("points") != null ? el.Attribute("points").Value : "";
                    string[] pairs = pointsStr.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    int n = pairs.Length;
                    if (n < 3)
                    {
                        continue;
                    }

                    double minX = double.MaxValue;
                    double maxX = double.MinValue;
                    double minY = double.MaxValue;
                    double maxY = double.MinValue;

                    List<Point> pts = new List<Point>();

                    foreach (string pair in pairs)
                    {
                        string[] xy = pair.Split(',');
                        if (xy.Length != 2)
                        {
                            continue;
                        }

                        double px = double.Parse(xy[0], CultureInfo.InvariantCulture);
                        double py = double.Parse(xy[1], CultureInfo.InvariantCulture);
                        pts.Add(new Point(px, py));

                        if (px < minX) minX = px;
                        if (px > maxX) maxX = px;
                        if (py < minY) minY = py;
                        if (py > maxY) maxY = py;
                    }

                    double w = maxX - minX;
                    double h = maxY - minY;

                    double cx = (minX + maxX) / 2.0;
                    double cySvg = (minY + maxY) / 2.0;
                    double cy = canvasHeight - cySvg;

                    Brush stroke = GetBrush(el, "stroke");
                    Brush fill = GetBrush(el, "fill");
                    double thick = GetDouble(el, "stroke-width", 2);

                    DrawnShape ds = ShapeFactory.CreatePolygon(n, (int)cx, (int)cy, (int)w, (int)h, stroke, fill, canvasHeight);
                    ds.Visual.StrokeThickness = thick;
                    result.Add(ds);
                }
            }

            return result;
        }

        private static double GetDouble(XElement el, string attr, double defaultValue = 0)
        {
            XAttribute a = el.Attribute(attr);
            if (a == null)
            {
                return defaultValue;
            }

            double val;
            if (double.TryParse(a.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out val))
            {
                return val;
            }
            return defaultValue;
        }

        private static Brush GetBrush(XElement el, string attr)
        {
            XAttribute a = el.Attribute(attr);
            if (a == null)
            {
                return Brushes.Transparent;
            }

            string s = a.Value.Trim();
            if (s == "none" || s == "")
            {
                return Brushes.Transparent;
            }

            if (s.StartsWith("#") && s.Length == 7)
            {
                try
                {
                    byte r = Convert.ToByte(s.Substring(1, 2), 16);
                    byte g = Convert.ToByte(s.Substring(3, 2), 16);
                    byte b = Convert.ToByte(s.Substring(5, 2), 16);
                    return new SolidColorBrush(Color.FromRgb(r, g, b));
                }
                catch
                {
                    return Brushes.Black;
                }
            }

            return Brushes.Black;
        }
    }
}