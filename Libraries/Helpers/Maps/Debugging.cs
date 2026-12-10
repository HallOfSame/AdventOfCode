using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Helpers.Maps
{
    public static class GridDebugger
    {
        public static void WriteGridToDebug(
            IReadOnlyDictionary<Coordinate, char> grid,
            char emptyChar = '.')
        {
            if (grid is null || grid.Count == 0)
            {
                Debug.WriteLine("<empty grid>");
                return;
            }

            int minX = (int)grid.Keys.Min(c => c.X);
            int maxX = (int)grid.Keys.Max(c => c.X);
            int minY = (int)grid.Keys.Min(c => c.Y);
            int maxY = (int)grid.Keys.Max(c => c.Y);

            var sb = new StringBuilder();

            sb.AppendLine(string.Join(string.Empty, Enumerable.Repeat('-', maxX)));

            // Top row has the highest Y; bottom row has the lowest Y (e.g., 0)
            for (int y = maxY; y >= minY; y--)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    sb.Append(grid.TryGetValue(new Coordinate(x, y), out char ch) ? ch : emptyChar);
                }
                sb.AppendLine();
            }

            sb.AppendLine(string.Join(string.Empty, Enumerable.Repeat('-', maxX)));

            Debug.WriteLine(sb.ToString());
        }
    }
}
