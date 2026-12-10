using System;
using System.Collections.Generic;

namespace Helpers.Maps
{
    public class CoordinateListComparer : IEqualityComparer<IReadOnlyList<Coordinate>>
    {
        public static readonly CoordinateListComparer Instance = new();

        public bool Equals(IReadOnlyList<Coordinate>? a, IReadOnlyList<Coordinate>? b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }

            if (a is null || b is null || a.Count != b.Count)
            {
                return false;
            }

            for (int i = 0; i < a.Count; i++)
            {
                if (!Equals(a[i], b[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public int GetHashCode(IReadOnlyList<Coordinate> coordinates)
        {
            var hash = new HashCode();

            for (int i = 0; i < coordinates.Count; i++)
            {
                hash.Add(coordinates[i]);
            }

            return hash.ToHashCode();
        }
    }
}
