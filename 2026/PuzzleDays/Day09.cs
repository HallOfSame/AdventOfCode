using Helpers.Drawing;
using Helpers.FileReaders;
using Helpers.Interfaces;
using Helpers.Maps;
using Helpers.Structure;

namespace PuzzleDays
{
    public class Day09 : SingleExecutionPuzzle<Day09.Input>, IVisualize2d
    {
        private static readonly HashSet<char> ValidLeftSide = ['F', 'L', '-'];
        private static readonly HashSet<char> ValidRightSide = ['7', 'J', '-', '.'];
        private static readonly HashSet<char> ValidAbove = ['F', '7', '|', '.'];
        private static readonly HashSet<char> ValidBelow = ['L', 'J', '|', '.'];
        
        public override PuzzleInfo Info => new(2026, 9, "Peaceful Parlor");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var xMax = InitialState.Map.Max(x => x.Key.X);
            var yMax = InitialState.Map.Max(x => x.Key.Y);

            while (true)
            {
                var madeChange = false;

                for (var y = yMax; y >= 0; y--)
                {
                    for (var x = 0; x <= xMax; x++)
                    {
                        var currentLocation = new Coordinate(x, y);
                        var atThisCoordinate = InitialState.Map[currentLocation];

                        if (atThisCoordinate != '.')
                        {
                            // Nothing to do for anything that isn't a damaged section
                            continue;
                        }

                        var leftChar =
                            InitialState.Map.GetValueOrDefault(currentLocation.GetDirection(Direction.West), '#');
                        var aboveChar =
                            InitialState.Map.GetValueOrDefault(currentLocation.GetDirection(Direction.North), '#');
                        var belowChar =
                            InitialState.Map.GetValueOrDefault(currentLocation.GetDirection(Direction.South), '#');
                        var rightChar =
                            InitialState.Map.GetValueOrDefault(currentLocation.GetDirection(Direction.East), '#');

                        var canGoLeft = ValidLeftSide.Contains(leftChar);
                        var canGoRight = ValidRightSide.Contains(rightChar);
                        var canGoUp = ValidAbove.Contains(aboveChar);
                        var canGoDown = ValidBelow.Contains(belowChar);

                        var possibleOptions = GetValidOptions(canGoLeft, canGoRight, canGoUp, canGoDown)
                            .ToList();

                        var deducedDamagePiece = possibleOptions.Take(1)
                            .FirstOrDefault();

                        if (possibleOptions.Skip(1)
                                .Any() || deducedDamagePiece == 0)
                        {
                            // More than one option
                            continue;
                        }

                        InitialState.Map[currentLocation] = deducedDamagePiece;
                        madeChange = true;
                    }
                }

                if (!madeChange)
                {
                    break;
                }
            }

            var totalTime = 0;

            foreach (var (location, value) in InitialState.Map)
            {
                if (value is '.' or '#')
                {
                    continue;
                }

                var positionFactor = (int)(1 + (yMax - location.Y) + (location.X * 1000));

                var characterCost = value switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => throw new InvalidOperationException($"Unexpected character {value} when calculating cost")
                };

                totalTime += characterCost * positionFactor;
            }

            return Task.FromResult(totalTime.ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            throw new NotImplementedException();
        }

        private IEnumerable<char> GetValidOptions(bool canGoLeft, bool canGoRight, bool canGoUp, bool canGoDown)
        {
            if (canGoLeft && canGoRight)
            {
                yield return '-';
            }

            if (canGoLeft && canGoUp)
            {
                yield return 'J';
            }

            if (canGoLeft && canGoDown)
            {
                yield return '7';
            }

            if (canGoRight && canGoUp)
            {
                yield return 'L';
            }

            if (canGoRight && canGoDown)
            {
                yield return 'F';
            }

            if (canGoUp && canGoDown)
            {
                yield return '|';
            }
        }

        protected override async Task<Input> LoadInputState(string puzzleInput)
        {
            var grid = await GridFileReader.ReadFromString(puzzleInput);

            return new Input(grid.ToDictionary(x => x.Coordinate, x => x.Value));
        }

        public record Input(Dictionary<Coordinate, char> Map);

        public DrawableCoordinate[] GetCoordinates()
        {
            return InitialState.Map.ToDrawableCoordinates();
        }
    }
}
