using Helpers.FileReaders;
using Helpers.Maps;
using Helpers.Structure;

namespace PuzzleDays
{
    public class Day03 : SingleExecutionPuzzle<Day03.Input>
    {
        public override PuzzleInfo Info => new(2026, 3, "Foggy Forest");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var totalCount = 0;
            var xMax = (int)InitialState.ForestMap.Max(x => x.Key.X);
            var yMax = (int)InitialState.ForestMap.Max(x => x.Key.Y);

            foreach(var tree in InitialState.ForestMap.Where(x => x.Value == '#'))
            {
                totalCount += CountSquares(tree.Key, xMax, yMax);
            }

            return Task.FromResult(totalCount.ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            var totalCount = 0;
            var xMax = (int)InitialState.ForestMap.Max(x => x.Key.X);
            var yMax = (int)InitialState.ForestMap.Max(x => x.Key.Y);

            foreach (var coordinate in InitialState.ForestMap.Keys)
            {
                totalCount += CountSquaresIncludingRotated(coordinate, xMax, yMax);
            }

            return Task.FromResult(totalCount.ToString());
        }

        protected override async Task<Input> LoadInputState(string puzzleInput)
        {
            var map = await GridFileReader.ReadFromString(puzzleInput);

            return new Input(map.ToDictionary(x => x.Coordinate, x => x.Value));
        }

        private int CountSquaresIncludingRotated(Coordinate start, int maxX, int maxY)
        {
            // For each coordinate use it as the starting point to check for a normal or rotated square
            var squareCount = 0;

            for (var size = 1; ; size++)
            {
                // Starting with a normal square
                List<Coordinate> corners = [start, start.GetDirection(Direction.East, size), start.GetDirection(Direction.South, size), start.GetDirection(Direction.SouthEast, size)];

                if (corners.Any(c => c.X > maxX || c.Y > maxY))
                {
                    // Further checks are outside the map
                    break;
                }

                if (corners.All(c => InitialState.ForestMap.GetValueOrDefault(c, '.') == '#'))
                {
                    squareCount += 1;
                }

                // Calculate all the rotated options, if size is 4 we need to check 1-3 moves
                for (var i = 1; i < size; i++)
                {
                    List<Coordinate> toCheck = [corners[0].GetDirection(Direction.East, i), corners[1].GetDirection(Direction.South, i), corners[2].GetDirection(Direction.North, i), corners[3].GetDirection(Direction.West, i)];

                    if (toCheck.Any(c => c.X > maxX || c.X < 0 || c.Y > maxY || c.Y < 0))
                    {
                        // Further checks are outside the map
                        break;
                    }

                    if (toCheck.All(c => InitialState.ForestMap.GetValueOrDefault(c, '.') == '#'))
                    {
                        squareCount += 1;
                    }
                }
            }

            return squareCount;
        }

        private int CountSquares(Coordinate start, int maxX, int maxY)
        {
            // From start, find possible squares from size = 1 until we break the bounds of the map
            // Only check as if start is the top left corner of the square, valid because we check every coordinate
            var squareCount = 0;

            for(var size = 1; ; size++)
            {
                List<Coordinate> otherCorners = [start.GetDirection(Direction.East, size), start.GetDirection(Direction.South, size), start.GetDirection(Direction.SouthEast, size)];

                if (otherCorners.Any(c => c.X > maxX || c.Y > maxY))
                {
                    // Further checks are outside the map
                    break;
                }

                if (otherCorners.All(c => InitialState.ForestMap.GetValueOrDefault(c, '.') == '#'))
                {
                    squareCount += 1;
                }
            }

            return squareCount;
        }

        public record Input(Dictionary<Coordinate, char> ForestMap);
    }
}
