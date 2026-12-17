using System.Collections.Generic;
using Paint_2.Models;

namespace Paint_2.Services
{
    public class UndoManager
    {
        private const int MaxSteps = 5;
        private List<List<ShapeSnapshot>> history = new List<List<ShapeSnapshot>>();

        public void Save(List<DrawnShape> shapes)
        {
            List<ShapeSnapshot> snapshot = new List<ShapeSnapshot>();
            foreach (DrawnShape s in shapes)
            {
                snapshot.Add(s.ToSnapshot());
            }

            history.Add(snapshot);
            if (history.Count > MaxSteps)
            {
                history.RemoveAt(0);
            }
        }
        public List<ShapeSnapshot> TryUndo()
        {
            if (history.Count == 0)
            {
                return null;
            }

            List<ShapeSnapshot> state = history[history.Count - 1];
            history.RemoveAt(history.Count - 1);
            return state;
        }
    }
}