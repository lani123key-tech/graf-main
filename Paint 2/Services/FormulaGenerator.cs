using System;
using Paint_2.Models;

namespace Paint_2.Services
{
    public static class FormulaGenerator
    {
        public static string Generate(DrawnShape s)
        {
            if (s.Type == ShapeType.Rectangle) return RectangleFormula(s);
            if (s.Type == ShapeType.Circle) return CircleFormula(s);
            if (s.Type == ShapeType.Line) return LineFormula(s);
            if (s.Type == ShapeType.Polygon) return PolygonFormula(s);
            return string.Empty;
        }

        private static string RectangleFormula(DrawnShape s)
        {
            return "max(|(x-" + s.X + ")/" + s.W + "|,|(y-" + s.Y + ")/" + s.H + "|)=1/2\n";
        }

        private static string CircleFormula(DrawnShape s)
        {
            return "((x-" + s.X + ")/" + s.W + ")^2+((y-" + s.Y + ")/" + s.H + ")^2=(1/2)^2\n";
        }

        private static string LineFormula(DrawnShape s)
        {
            int x1 = (int)s.X;
            int y1 = (int)s.Y;
            int x2 = (int)s.W;
            int y2 = (int)s.H;

            if (x1 == x2)
            {
                return "x=" + x1 + "{" + Math.Min(y1, y2) + "<y<" + Math.Max(y1, y2) + "}";
            }
            if (y1 == y2)
            {
                return "y=" + y1 + "{" + Math.Min(x1, x2) + "<x<" + Math.Max(x1, x2) + "}";
            }

            return "(x-" + x1 + ")/(" + x2 + "-" + x1 + ")=(y-" + y1 + ")/(" + y2 + "-" + y1 + ")"
                 + "{" + Math.Min(x1, x2) + "<x<" + Math.Max(x1, x2) + "}";
        }

        private static string PolygonFormula(DrawnShape s)
        {
            return "(" + s.X + "+(" + s.W + "/2)*((1-f(t))*cos((2*pi*i(t))/" + s.N + ")+f(t)*cos((2*pi*j(t))/" + s.N + ")),\n"
                 + s.Y + "+(" + s.H + "/2)*((1-f(t))*sin((2*pi*i(t))/" + s.N + ")+f(t)*sin((2*pi*j(t))/" + s.N + ")))\n"
                 + "{0<=t<=" + s.N + "}\n";
        }
    }
}