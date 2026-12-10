using Helpers.Extensions;
using Helpers.FileReaders;
using Helpers.Heaps;
using Helpers.Maps;
using Helpers.Structure;
using System.Text;

namespace PuzzleDays
{
    public class Day10 : SingleExecutionPuzzle<Day10.Input>
    {
        public override PuzzleInfo Info => new(2026, 10, "Icy Expanse");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var regionTotals = new List<int>();

            foreach (var region in InitialState.Regions)
            {
                regionTotals.Add(CalculateMinimumInstructionsForRegion(region));
            }

            var result = regionTotals.Aggregate(1m, (current, prev) => current * prev);

            return Task.FromResult(result.ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            var regionTotals = new List<int>();

            foreach (var region in InitialState.Regions)
            {
                regionTotals.Add(CalculateMinimumBroadcastInstructionsForRegion(region));
            }

            var result = regionTotals.Aggregate(1m, (current, prev) => current * prev);

            return Task.FromResult(result.ToString());
        }

        private static int CalculateMinimumBroadcastInstructionsForRegion(Dictionary<Coordinate, char> region)
        {
            var robots = region.Where(x => x.Value == '@').Select(x => x.Key).ToList();

            var shelters = region.Where(x => x.Value == 'S').Select(x => x.Key).ToList();

            var robotTotals = new List<int>();

            var result = CalculateMinimumInstructionsToLeadAllRobotsToShelters(region, robots, shelters);

            return result;
        }

        private static int CalculateMinimumInstructionsToLeadAllRobotsToShelters(Dictionary<Coordinate, char> region, List<Coordinate> robots, List<Coordinate> shelterLocations)
        {
            // We can calculate the minimum number of moves to get from any point in the region to the closest shelter ahead of time
            var shelterDistanceMap = CalculateMinimumDistanceFromShelter(region, shelterLocations);

            // First run a greedy search
            // We pass true to return as soon as we find a result
            // This gives us an upper bound for best in the second search which will be slower but more thorough
            var greedyResult = SearchForBroadcastSolution(region, robots, shelterLocations, int.MaxValue, state =>
            {
                // Our priority is simply the distance all the robots are from a shelter
                return state.robotStates.Sum(x => shelterDistanceMap[x]);
            }, true);

            // Then run the true search
            // We pass false to keep the search working until we have no more states to check that could beat the current best
            return SearchForBroadcastSolution(region, robots, shelterLocations, greedyResult, state =>
            {
                // Calculate the distance to the shelter for each robot if it moves straight there
                var minForEachRobot = state.robotStates.Select(x => shelterDistanceMap[x]);
                // From our overall state, the highest of these is the best case we could end up with for remaining moves
                var bestCaseRemaining = minForEachRobot.Max();

                return state.moveCount + bestCaseRemaining + 1;
            }, false);
        }

        /// <summary>
        /// Params are a bit ugly but it was the easiest way to reuse a lot of this logic.
        /// </summary>
        private static int SearchForBroadcastSolution(Dictionary<Coordinate, char> region, List<Coordinate> robots, List<Coordinate> shelterLocations, int bestCaseInit, Func<(List<Coordinate> robotStates, int moveCount), int> calculatePriority, bool returnOnFirstResult)
        {
            var shelterDistanceMap = CalculateMinimumDistanceFromShelter(region, shelterLocations);

            List<Direction> directionList = [Direction.North, Direction.South, Direction.East, Direction.West];
            var toCheck = MinHeap.CreateMinHeap<(List<Coordinate> robotLocations, int moves)>();
            toCheck.Enqueue((robots, 0), 0);
            HashSet<List<Coordinate>> visited = new(CoordinateListComparer.Instance);

            var best = bestCaseInit;

            while (toCheck.Count != 0)
            {
                var (robotStates, moveCount) = toCheck.Dequeue();

                if (moveCount > best)
                {
                    // We have already found a better solution than this
                    continue;
                }

                if (!visited.Add(robotStates))
                {
                    // Already been here
                    continue;
                }

                foreach (var moveDirection in directionList)
                {
                    var anyRobotMoved = false;
                    var newStates = new List<Coordinate>(robots.Count);

                    foreach (var robot in robotStates)
                    {
                        var newPosition = robot.GetDirection(moveDirection);

                        if (region[newPosition] != '#')
                        {
                            anyRobotMoved = true;
                            newStates.Add(newPosition);
                        }
                        else
                        {
                            // Didn't move / couldn't move this direction
                            newStates.Add(robot);
                        }
                    }

                    if (!anyRobotMoved)
                    {
                        // Nothing can go this way
                        continue;
                    }

                    if (visited.Contains(newStates))
                    {
                        // We already got to this point so skip it
                        continue;
                    }

                    if (newStates.All(x => shelterLocations.Contains(x)))
                    {
                        if (returnOnFirstResult)
                        {
                            // For the original greedy search, we leave as soon as we find a valid solution
                            return moveCount + 1;
                        }

                        // Track the best solution found so far
                        best = Math.Min(best, moveCount + 1);
                        continue;
                    }

                    var priority = calculatePriority((newStates, moveCount));

                    if (best < priority)
                    {
                        // At best this won't be any better than a solution we already found
                        continue;
                    }

                    toCheck.Enqueue((newStates, moveCount + 1), priority);
                }
            }

            return best;
        }

        private static int CalculateMinimumInstructionsForRegion(Dictionary<Coordinate, char> region)
        {
            var robots = region.Where(x => x.Value == '@').Select(x => x.Key).ToList();

            var shelters = region.Where(x => x.Value == 'S').Select(x => x.Key).ToList();

            var robotTotals = new List<int>();

            foreach(var robot in robots)
            {
                var resultsForRobot = CalculateMinimumInstructionsToLeadRobotToShelter(region, robot, shelters);

                robotTotals.Add(resultsForRobot);
            }

            return robotTotals.Sum();
        }

        private static Dictionary<Coordinate, int> CalculateMinimumDistanceFromShelter(Dictionary<Coordinate, char> region, List<Coordinate> shelterLocations)
        {
            var result = region.Where(x => x.Value != '#' && x.Value != 'S').ToDictionary(x => x.Key, _ => int.MaxValue);

            var toCheck = new Queue<(Coordinate location, int moves)>();
            shelterLocations.ForEach(x => toCheck.Enqueue((x, 0)));

            while (toCheck.Count != 0)
            {
                var (next, moveCount) = toCheck.Dequeue();

                if (result.TryGetValue(next, out var existingMoveCount) && existingMoveCount <= moveCount)
                {
                    // We made it here just as fast or faster already
                    continue;
                }

                result[next] = moveCount;

                var validNeighbors = next.GetNeighbors().Where(x => region[x] != '#');

                foreach (var neighbor in validNeighbors)
                {
                    toCheck.Enqueue((neighbor, moveCount + 1));
                }
            }

            return result;
        }

        private static int CalculateMinimumInstructionsToLeadRobotToShelter(Dictionary<Coordinate, char> region, Coordinate robot, List<Coordinate> shelterLocations)
        {
            var toCheck = new Queue<(Coordinate location, int moves)>();
            toCheck.Enqueue((robot, 0));
            HashSet<Coordinate> visited = [];

            while(toCheck.Count != 0)
            {
                var (next, moveCount) = toCheck.Dequeue();

                if (!visited.Add(next))
                {
                    // Already been here
                    continue;
                }

                var validNeighbors = next.GetNeighbors().Where(x => !visited.Contains(x) && region[x] != '#');

                foreach(var neighbor in validNeighbors)
                {
                    if (shelterLocations.Contains(neighbor))
                    {
                        // There is never more than one shelter per robot
                        return moveCount + 1; 
                    }

                    toCheck.Enqueue((neighbor, moveCount + 1));
                }
            }

            throw new Exception("Never found a solution");
        }

        protected override async Task<Input> LoadInputState(string puzzleInput)
        {
            var regions = new List<Dictionary<Coordinate, char>>();

            var lines = puzzleInput.Trim().Split("\r\n");

            var sb = new StringBuilder();

            foreach(var line in lines)
            {
                if (line == string.Empty)
                {
                    regions.Add((await GridFileReader.ReadFromString(sb.ToString())).ToDictionary(x => x.Coordinate, x => x.Value));
                    sb.Clear();
                    continue;
                }

                sb.AppendLine(line);
            }

            regions.Add((await GridFileReader.ReadFromString(sb.ToString())).ToDictionary(x => x.Coordinate, x => x.Value));

            return new Input(regions);
        }

        public record Input(List<Dictionary<Coordinate, char>> Regions);
    }
}
