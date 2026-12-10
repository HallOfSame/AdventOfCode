using Helpers.Extensions;
using Helpers.FileReaders;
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
            throw new NotImplementedException();
        }

        private static int CalculateMinimumInstructionsForRegion(Dictionary<Coordinate, char> region)
        {
            var robots = region.Where(x => x.Value == '@').Select(x => x.Key).ToList();

            var shelters = region.Where(x => x.Value == 'S').Select(x => x.Key).ToList();

            var robotTotals = new List<int>();

            foreach(var robot in robots)
            {
                var resultsForRobot = CalculateMinimumInstructionsToLeadRobotToAllAccessibleShelters(region, robot, shelters);

                if (resultsForRobot.Count > 1)
                {
                    // This never gets hit for my input, seems like each robot is in it's own little section of the region with only one shelter. I'm sure part 2 is about to change that
                    throw new Exception("multiple paths found");
                }

                robotTotals.Add(resultsForRobot[0].instructionsRequired);
            }

            return robotTotals.Sum();
        }

        private static List<(Coordinate shelter, int instructionsRequired)> CalculateMinimumInstructionsToLeadRobotToAllAccessibleShelters(Dictionary<Coordinate, char> region, Coordinate robot, List<Coordinate> shelterLocations)
        {
            var results = new List<(Coordinate shelter, int instructionsRequired)>();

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
                        results.Add((neighbor, moveCount + 1));
                    }

                    toCheck.Enqueue((neighbor, moveCount + 1));
                }
            }

            return results;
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
