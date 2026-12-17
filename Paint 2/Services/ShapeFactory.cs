using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Paint_2.Models;

namespace Paint_2.Services
{
    public static class ShapeFactory
    {
        public static DrawnShape CreateRectangle(int x, int y, int w, int h, Brush stroke, Brush fill)
        {
            Rectangle rect = new Rectangle();
            rect.Width = w;
            rect.Height = h;
            rect.Stroke = stroke;
            rect.StrokeThickness = 2;
            rect.Fill = fill;

            Canvas.SetLeft(rect, x - w / 2.0);
            Canvas.SetBottom(rect, y - h / 2.0);

            DrawnShape shape = new DrawnShape();
            shape.Type = ShapeType.Rectangle;
            shape.Visual = rect;
            shape.X = x;
            shape.Y = y;
            shape.W = w;
            shape.H = h;
            shape.FormulaBlock = new TextBlock();
            shape.RefreshFormula();
            return shape;
        }

        public static DrawnShape CreateCircle(int x, int y, int w, int h, Brush stroke, Brush fill)
        {
            Ellipse ellipse = new Ellipse();
            ellipse.Width = w;
            ellipse.Height = h;
            ellipse.Stroke = stroke;
            ellipse.StrokeThickness = 2;
            ellipse.Fill = fill;

            Canvas.SetLeft(ellipse, x - w / 2.0);
            Canvas.SetBottom(ellipse, y - h / 2.0);

            DrawnShape shape = new DrawnShape();
            shape.Type = ShapeType.Circle;
            shape.Visual = ellipse;
            shape.X = x;
            shape.Y = y;
            shape.W = w;
            shape.H = h;
            shape.FormulaBlock = new TextBlock();
            shape.RefreshFormula();
            return shape;
        }

        public static DrawnShape CreatePolygon(int n, int x, int y, int w, int h, Brush stroke, Brush fill, double canvasHeight)
        {
            Polygon poly = new Polygon();
            poly.Points = BuildPolygonPoints(n, x, y, w, h, canvasHeight);
            poly.Stroke = stroke;
            poly.StrokeThickness = 2;
            poly.Fill = fill;
            poly.StrokeLineJoin = PenLineJoin.Round;

            DrawnShape shape = new DrawnShape();
            shape.Type = ShapeType.Polygon;
            shape.N = n;
            shape.Visual = poly;
            shape.X = x;
            shape.Y = y;
            shape.W = w;
            shape.H = h;
            shape.FormulaBlock = new TextBlock();
            shape.RefreshFormula();
            return shape;
        }

        public static DrawnShape CreateLine(int x1, int y1, int x2, int y2, Brush stroke, double canvasHeight)
        {
            Line line = new Line();
            line.X1 = x1;
            line.Y1 = canvasHeight - y1;
            line.X2 = x2;
            line.Y2 = canvasHeight - y2;
            line.Stroke = stroke;
            line.StrokeThickness = 2;

            DrawnShape shape = new DrawnShape();
            shape.Type = ShapeType.Line;
            shape.Visual = line;
            shape.X = x1;
            shape.Y = y1;
            shape.W = x2;
            shape.H = y2;
            shape.FormulaBlock = new TextBlock();
            shape.RefreshFormula();
            return shape;
        }

        public static DrawnShape RestoreFromSnapshot(ShapeSnapshot snap, double canvasHeight)
        {
            DrawnShape shape = null;

            if (snap.Type == ShapeType.Rectangle)
            {
                shape = CreateRectangle((int)snap.X, (int)snap.Y, (int)snap.W, (int)snap.H, snap.Stroke, snap.Fill);
            }
            else if (snap.Type == ShapeType.Circle)
            {
                shape = CreateCircle((int)snap.X, (int)snap.Y, (int)snap.W, (int)snap.H, snap.Stroke, snap.Fill);
            }
            else if (snap.Type == ShapeType.Polygon)
            {
                shape = CreatePolygon(snap.N, (int)snap.X, (int)snap.Y, (int)snap.W, (int)snap.H, snap.Stroke, snap.Fill, canvasHeight);
            }
            else if (snap.Type == ShapeType.Line)
            {
                shape = CreateLine((int)snap.X, (int)snap.Y, (int)snap.W, (int)snap.H, snap.Stroke, canvasHeight);
            }

            if (shape != null)
            {
                shape.Visual.StrokeThickness = snap.StrokeThickness;
            }

            return shape;
        }

        public static PointCollection BuildPolygonPoints(int n, int x, int y, int w, int h, double canvasHeight)
        {
            PointCollection points = new PointCollection();

            double cx = x;
            double cy = canvasHeight - y;
            double rx = w / 2.0;
            double ry = h / 2.0;

            double startAngle = -Math.PI / 2;

            for (int i = 0; i < n; i++)
            {
                double angle = startAngle + 2.0 * Math.PI * i / n;
                double px = cx + rx * Math.Cos(angle);
                double py = cy + ry * Math.Sin(angle);
                points.Add(new Point(px, py));
            }

            return points;
        }
    }
}