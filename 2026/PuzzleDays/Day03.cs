using Helpers.Extensions;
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

            var trees = InitialState.ForestMap.Where(x => x.Value == '#').ToList();

            foreach (var treePair in trees.Combinations(2))
            {
                totalCount += CountSquaresIncludingRotated(treePair[0].Key, treePair[1].Key);
            }

            return Task.FromResult(totalCount.ToString());
        }

        protected override async Task<Input> LoadInputState(string puzzleInput)
        {
            var map = await GridFileReader.ReadFromString(puzzleInput);

            return new Input(map.ToDictionary(x => x.Coordinate, x => x.Value));
        }

        private int CountSquaresIncludingRotated(Coordinate firstCorner, Coordinate secondCorner)
        {
            // To make sure we don't duplicate we always pick the top line of a square to start so:
                // firstCorner should be to the left of secondCorner
                // They should not be directly on top of eachother
                // The second.Y - first.Y should be negative (first is higher)

            if (firstCorner.X > secondCorner.X)
            {
                (firstCorner, secondCorner) = (secondCorner, firstCorner);
            }

            var dx = secondCorner.X - firstCorner.X;
            var dy = secondCorner.Y - firstCorner.Y;

            // Make sure the slop matches which side we want to start with
            if (dx == 0 || dy > 0)
            {
                return 0;
            }

            // Rotate that vector, and we can calculate what the other corners would be
            var moveX = dy;
            var moveY = -dx;

            var testCorner =  new Coordinate(secondCorner.X + moveX, secondCorner.Y + moveY);

            if (InitialState.ForestMap.GetValueOrDefault(testCorner, '.') != '#')
            {
                return 0;
            }

            testCorner = new Coordinate(firstCorner.X + moveX, firstCorner.Y + moveY);

            return InitialState.ForestMap.GetValueOrDefault(testCorner, '.') != '#' ? 0 : 1;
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
