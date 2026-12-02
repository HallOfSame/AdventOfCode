using Helpers.Structure;
using System.Text;

namespace PuzzleDays
{
    public class Day02 : SingleExecutionPuzzle<Day02.Input>
    {
        public override PuzzleInfo Info => new(2026, 2, "Fulminating Farmland");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            

            return Task.FromResult(CalculateProgramDistance(InitialState.Program).ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            // Make a dictionary of the waypoint counts
            var programDictionary = InitialState.Program.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());

            List<char> waypointOptions = ['r', 'o', 'y', 'g', 'b', 'v'];
            // Make a dictionary of each waypoint and an ordered list of the distance to any other waypoint
            var distanceMap = waypointOptions.ToDictionary(x => x, x => waypointOptions.Select(w => new
            {
                Destination = w,
                Distance = CalculateDistance(x, w)
            }).OrderByDescending(x => x.Distance));


            // I'm pretty sure the answer boils down to "put all the colors in order, making sure the transition move is as far as you could make it"
            var newProgram = new StringBuilder();

            // We start on red so we always want to start with reds
            var nextTarget = 'r';

            while(true)
            {
                // Append as many same moves as we have
                newProgram.Append(nextTarget, programDictionary.GetValueOrDefault(nextTarget, 0));
                programDictionary.Remove(nextTarget);
                
                if (programDictionary.Count <= 0)
                {
                    break;
                }

                // Find the next best option
                // Distance map is ordered so First gives us the one furthest away
                nextTarget = distanceMap[nextTarget].First(otherWaypoint => programDictionary.ContainsKey(otherWaypoint.Destination)).Destination;
            }

            return Task.FromResult(CalculateProgramDistance([..newProgram.ToString().ToCharArray()]).ToString());
        }

        protected override Task<Input> LoadInputState(string puzzleInput)
        {
            return Task.FromResult(new Input([.. puzzleInput.ToCharArray()]));
        }

        public record Input(List<char> Program);

        private static int CalculateProgramDistance(List<char> program)
        {
            var currentPosition = 'r';
            var totalDistance = 0;

            foreach (var nextMove in program)
            {
                totalDistance += CalculateDistance(currentPosition, nextMove);
                currentPosition = nextMove;
            }

            return totalDistance;
        }

        private static int CalculateDistance(char current, char destination)
        {
            // roygbvroygbv
            // 0123456789TE
            // Max distance is 6 (same char)
            // Convert to int
            // If curr < dest -> dest - curr
            // If curr == dest -> 6
            // If curr > dest, dest += 6 then dest - curr
            var currValue = ToNumericValue(current);
            var destValue = ToNumericValue(destination);

            // Same to same is always 6
            if (currValue == destValue)
            {
                return 6;
            }

            // If we are going to an early value, shift
            if (destValue < currValue)
            {
                destValue += 6;
            }

            return destValue - currValue;
        }

        private static int ToNumericValue(char waypoint)
        {
            return waypoint switch
            {
                'r' => 0,
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                'v' => 5,
                _ => throw new ArgumentOutOfRangeException(nameof(waypoint))
            };
        }
    }
}
