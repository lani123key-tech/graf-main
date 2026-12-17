using System.Windows.Media;

namespace Paint_2.Models
{
    public class ShapeSnapshot
    {
        public ShapeType Type { get; set; }
        public int N { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double W { get; set; }
        public double H { get; set; }
        public Brush Stroke { get; set; }
        public Brush Fill { get; set; }
        public double StrokeThickness { get; set; }
    }
}