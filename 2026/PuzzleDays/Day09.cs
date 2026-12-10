using Helpers.Drawing;
using Helpers.FileReaders;
using Helpers.Interfaces;
using Helpers.Maps;
using Helpers.Structure;

namespace PuzzleDays
{
    public class Day09 : SingleExecutionPuzzle<Day09.Input>, IVisualize2d
    {
        private static readonly HashSet<char> ValidLeftSide = ['F', 'L', '-', '.'];
        private static readonly HashSet<char> ValidRightSide = ['7', 'J', '-', '.'];
        private static readonly HashSet<char> ValidAbove = ['F', '7', '|', '.'];
        private static readonly HashSet<char> ValidBelow = ['L', 'J', '|', '.'];
        
        public override PuzzleInfo Info => new(2026, 9, "Peaceful Parlor");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var xMax = InitialState.Map.Max(x => x.Key.X);
            var yMax = InitialState.Map.Max(x => x.Key.Y);

            RepairTraces(false);

            var totalTime = CalculatePrintTime((int)yMax, InitialState.Map);

            return Task.FromResult(totalTime.ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            var yMax = (int)InitialState.Map.Max(x => x.Key.Y);

            RepairTraces(true);

            var totalTime = CalculatePrintTime(yMax, InitialState.Map);

            return Task.FromResult(totalTime.ToString());
        }


        private void RepairTraces(bool solvePartTwo)
        {
            var yMax = InitialState.Map.Max(x => x.Key.Y);
            var xMax = InitialState.Map.Max(x => x.Key.X);
            List<Direction> directionList = [Direction.North, Direction.East, Direction.South, Direction.West];

            var madeChanges = true;

            // Loop until we don't add any new trace repairs
            while(madeChanges)
            {
                madeChanges = false;

                // Scan the grid seeing if we can make changes
                for (var y = yMax; y >= 0; y--)
                {
                    for (var x = 0; x <= xMax; x++)
                    {
                        var location = new Coordinate(x, y);
                        var atThisLocation = InitialState.Map[location];

                        if (atThisLocation != '.')
                        {
                            // Nothing to change here
                            continue;
                        }

                        // Put every neighbor in 3 categories:
                        // Live - a trace that you can connect to from this cell
                        // Free - where a '.' still is
                        // Dead - wall, off grid, or it has a trace but we can't connect to it from here
                        var neighborCategories = directionList.Select(x => DetermineCategory(location, x)).ToList();
                        var (liveCount, deadCount, freeCount) = GetCounts(neighborCategories);

                        char result;

                        if (liveCount == 2)
                        {
                            // 2 live, we must connect them
                            result = neighborCategories switch
                            {
                                [CellCategory.Live, CellCategory.Live, _, _] => 'L',
                                [_, CellCategory.Live, CellCategory.Live, _] => 'F',
                                [_, _, CellCategory.Live, CellCategory.Live] => '7',
                                [CellCategory.Live, _, _, CellCategory.Live] => 'J',
                                [CellCategory.Live, _, CellCategory.Live, _] => '|',
                                [_, CellCategory.Live, _, CellCategory.Live] => '-',
                                _ => throw new Exception("Missing a two live case")
                            };

                        }
                        else if (deadCount == 2)
                        {
                            // 2 dead, we must connect the other two
                            result = neighborCategories switch
                            {
                                [CellCategory.Dead, CellCategory.Dead, _, _] => '7',
                                [_, CellCategory.Dead, CellCategory.Dead, _] => 'J',
                                [_, _, CellCategory.Dead, CellCategory.Dead] => 'L',
                                [CellCategory.Dead, _, _, CellCategory.Dead] => 'F',
                                [CellCategory.Dead, _, CellCategory.Dead, _] => '-',
                                [_, CellCategory.Dead, _, CellCategory.Dead] => '|',
                                _ => throw new Exception("Missing a two dead case")
                            };
                        }
                        else if (solvePartTwo && liveCount == 1 && deadCount == 1 && freeCount == 2)
                        {
                            // For part 2 add another rule
                            // Follow the live path until we reach a free cell
                            // If it is one of the two free cells we have here, treat that as a dead cell because it would make an incomplete loop
                            // That then gives us the 2 dead cell condition where we can connect the other two sides
                            var liveCellDirection = directionList[neighborCategories.IndexOf(CellCategory.Live)];

                            var freeCellFollowingLive = FollowPathToFreeCell(location.GetDirection(liveCellDirection), liveCellDirection);

                            var matchingAdjacentFreeCell = neighborCategories.Zip(directionList).Where(x => x.First == CellCategory.Free).Select(x => new
                            {
                                Direction = x.Second,
                                Coordinate = location.GetDirection(x.Second)
                            }).Where(x => x.Coordinate == freeCellFollowingLive).FirstOrDefault();

                            if (matchingAdjacentFreeCell is not null)
                            {
                                neighborCategories[directionList.IndexOf(matchingAdjacentFreeCell.Direction)] = CellCategory.Dead;

                                // Copied from above, we now should have 2 dead cells
                                result = neighborCategories switch
                                {
                                    [CellCategory.Dead, CellCategory.Dead, _, _] => '7',
                                    [_, CellCategory.Dead, CellCategory.Dead, _] => 'J',
                                    [_, _, CellCategory.Dead, CellCategory.Dead] => 'L',
                                    [CellCategory.Dead, _, _, CellCategory.Dead] => 'F',
                                    [CellCategory.Dead, _, CellCategory.Dead, _] => '-',
                                    [_, CellCategory.Dead, _, CellCategory.Dead] => '|',
                                    _ => throw new Exception("Missing a two dead case")
                                };
                            }
                            else
                            {
                                // Following the live cell doesn't cause a loop (yet) so we don't have enough information to repair this trace
                                continue;
                            }
                        }
                        else
                        {
                            // Not enough info to repair this yet
                            continue;
                        }

                        madeChanges = true;
                        InitialState.Map[location] = result;
                    }
                }
            }
        }

        private Coordinate FollowPathToFreeCell(Coordinate currentLocation, Direction direction)
        {
            var atCurrentLocation = InitialState.Map[currentLocation];

            do
            {
                (currentLocation, direction) = MoveForward(currentLocation, atCurrentLocation, direction);
                atCurrentLocation = InitialState.Map[currentLocation];
            }
            while (atCurrentLocation != '.');

            return currentLocation;
        }

        private static (int live, int dead, int free) GetCounts(List<CellCategory> cellCategories)
        {
            var live = 0;
            var dead = 0;
            var free = 0;

            foreach(var c in cellCategories)
            {
                if (c is CellCategory.Live)
                {
                    live++;
                }

                if (c is CellCategory.Dead)
                {
                    dead++;
                }

                if (c is CellCategory.Free)
                {
                    free++;
                }
            }

            return (live, dead, free);
        }

        private CellCategory DetermineCategory(Coordinate location, Direction direction)
        {
            var targetLocation = location.GetDirection(direction);
            var atTargetLocation = InitialState.Map.GetValueOrDefault(targetLocation, '#');

            if (atTargetLocation == '.')
            {
                return CellCategory.Free;
            }

            if (atTargetLocation == '#')
            {
                return CellCategory.Dead;
            }

            // Verbose to specify both cases for everything but it means the default can better catch bugs where we missed a case
            return (atTargetLocation, direction) switch
            {
                ('-', Direction.East or Direction.West) => CellCategory.Live,
                ('-', Direction.South or Direction.North) => CellCategory.Dead,
                ('|', Direction.East or Direction.West) => CellCategory.Dead,
                ('|', Direction.South or Direction.North) => CellCategory.Live,
                ('F', Direction.North or Direction.West) => CellCategory.Live,
                ('F', Direction.South or Direction.East) => CellCategory.Dead,
                ('7', Direction.North or Direction.East) => CellCategory.Live,
                ('7', Direction.South or Direction.West) => CellCategory.Dead,
                ('L', Direction.South or Direction.West) => CellCategory.Live,
                ('L', Direction.North or Direction.East) => CellCategory.Dead,
                ('J', Direction.South or Direction.East) => CellCategory.Live,
                ('J', Direction.North or Direction.West) => CellCategory.Dead,
                _ => throw new Exception($"Missing case in {nameof(DetermineCategory)}")
            };
        }

        private enum CellCategory
        {
            // A trace that you can connect to
            Live,
            // Still a '.'
            Free,
            // A wall or off the grid
            Dead
        }

        private static (Coordinate, Direction) MoveForward(Coordinate currentLocation, char currentLocationChar, Direction directionOfTravel)
        {
            var newDirection = (currentLocationChar, directionOfTravel) switch
            {
                ('F', Direction.North) => Direction.East,
                ('F', Direction.West) => Direction.South,
                ('7', Direction.North) => Direction.West,
                ('7', Direction.East) => Direction.South,
                ('L', Direction.South) => Direction.East,
                ('L', Direction.West) => Direction.North,
                ('J', Direction.South) => Direction.West,
                ('J', Direction.East) => Direction.North,
                ('|', Direction.North or Direction.South) => directionOfTravel,
                ('-', Direction.East or Direction.West) => directionOfTravel,
                _ => throw new Exception("Invalid direction / location combination")
            };

            var newPosition = currentLocation.GetDirection(newDirection);

            return (newPosition, newDirection);
        }

        private static decimal CalculatePrintTime(int yMax, Dictionary<Coordinate, char> map)
        {
            var totalTime = 0m;

            foreach (var (location, value) in map)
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

            return totalTime;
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
