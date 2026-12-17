using System;

namespace Paint_2.Commands
{
    public static class CommandParser
    {
        public static Command Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            string[] parts = text.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return null;
            }

            string name = parts[0].ToLower();

            try
            {
                if (name == "rectangle" && parts.Length == 5)
                {
                    AddRectangleCommand c = new AddRectangleCommand();
                    c.X = int.Parse(parts[1]);
                    c.Y = int.Parse(parts[2]);
                    c.W = int.Parse(parts[3]);
                    c.H = int.Parse(parts[4]);
                    return c;
                }

                if (name == "circle" && parts.Length == 5)
                {
                    AddCircleCommand c = new AddCircleCommand();
                    c.X = int.Parse(parts[1]);
                    c.Y = int.Parse(parts[2]);
                    c.W = int.Parse(parts[3]);
                    c.H = int.Parse(parts[4]);
                    return c;
                }

                if (name == "polygon" && parts.Length == 6)
                {
                    AddPolygonCommand c = new AddPolygonCommand();
                    c.N = int.Parse(parts[1]);
                    c.X = int.Parse(parts[2]);
                    c.Y = int.Parse(parts[3]);
                    c.W = int.Parse(parts[4]);
                    c.H = int.Parse(parts[5]);
                    return c;
                }

                if (name == "line" && parts.Length == 5)
                {
                    AddLineCommand c = new AddLineCommand();
                    c.X1 = int.Parse(parts[1]);
                    c.Y1 = int.Parse(parts[2]);
                    c.X2 = int.Parse(parts[3]);
                    c.Y2 = int.Parse(parts[4]);
                    return c;
                }

                if (name == "delete" && parts.Length == 2)
                {
                    DeleteCommand c = new DeleteCommand();
                    c.Id = int.Parse(parts[1]);
                    return c;
                }
            }
            catch (FormatException)
            {
                return null;
            }

            return null;
        }
    }
}