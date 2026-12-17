using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Paint_2.Services;

namespace Paint_2.Models
{
    public class DrawnShape
    {
        public ShapeType Type { get; set; }
        public Shape Visual { get; set; }
        public TextBlock FormulaBlock { get; set; }

        public int N { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double W { get; set; }
        public double H { get; set; }

        public void MoveBy(double dx, double dy, double canvasWidth, double canvasHeight)
        {
            double oldX = X;
            double oldY = Y;
            double oldW = W;
            double oldH = H;

            ApplyMove(dx, dy);

            if (!IsInsideCanvas(canvasWidth, canvasHeight))
            {

                ApplyMove(-dx, -dy);
                X = oldX;
                Y = oldY;
                W = oldW;
                H = oldH;
            }

            RefreshFormula();
        }

        private void ApplyMove(double dx, double dy)
        {
            if (Visual is Line line)
            {
                line.X1 += dx;
                line.Y1 += dy;
                line.X2 += dx;
                line.Y2 += dy;

                X += dx;
                Y -= dy;
                W += dx;
                H -= dy;
            }
            else if (Visual is Polygon poly)
            {
                ShiftPolygonPoints(poly, dx, dy);
                X += dx;
                Y -= dy;
            }
            else
            {
                Canvas.SetLeft(Visual, Canvas.GetLeft(Visual) + dx);
                Canvas.SetBottom(Visual, Canvas.GetBottom(Visual) - dy);
                X += dx;
                Y -= dy;
            }
        }

        public bool IsInsideCanvas(double canvasWidth, double canvasHeight)
        {
            if (Visual is Line line)
            {
                double minX = Math.Min(line.X1, line.X2);
                double maxX = Math.Max(line.X1, line.X2);
                double minY = Math.Min(line.Y1, line.Y2);
                double maxY = Math.Max(line.Y1, line.Y2);

                return minX >= 0 && maxX <= canvasWidth && minY >= 0 && maxY <= canvasHeight;
            }

            if (Visual is Polygon poly)
            {
                foreach (Point p in poly.Points)
                {
                    if (p.X < 0 || p.X > canvasWidth || p.Y < 0 || p.Y > canvasHeight)
                    {
                        return false;
                    }
                }
                return true;
            }

            double left = Canvas.GetLeft(Visual);
            double bottom = Canvas.GetBottom(Visual);
            double width = Visual.Width;
            double height = Visual.Height;

            double top = canvasHeight - bottom - height;

            if (left < 0) return false;
            if (left + width > canvasWidth) return false;
            if (top < 0) return false;
            if (top + height > canvasHeight) return false;

            return true;
        }

        private static void ShiftPolygonPoints(Polygon poly, double dx, double dy)
        {
            PointCollection newPoints = new PointCollection();
            foreach (Point p in poly.Points)
            {
                newPoints.Add(new Point(p.X + dx, p.Y + dy));
            }
            poly.Points = newPoints;
        }

        public void RefreshFormula()
        {
            if (FormulaBlock != null)
            {
                FormulaBlock.Text = FormulaGenerator.Generate(this);
            }
        }

        public ShapeSnapshot ToSnapshot()
        {
            ShapeSnapshot s = new ShapeSnapshot();
            s.Type = Type;
            s.N = N;
            s.X = X;
            s.Y = Y;
            s.W = W;
            s.H = H;
            s.Stroke = Visual.Stroke;
            s.Fill = Visual.Fill;
            s.StrokeThickness = Visual.StrokeThickness;
            return s;
        }
    }
}