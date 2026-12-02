using Helpers.Structure;

namespace PuzzleDays
{
    public class Day02 : SingleExecutionPuzzle<Day02.Input>
    {
        public override PuzzleInfo Info => new(2026, 2, "Fulminating Farmland");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var currentPosition = 'r';
            var totalDistance = 0;

            foreach(var nextMove in InitialState.Program)
            {
                totalDistance += CalculateDistance(currentPosition, nextMove);
                currentPosition = nextMove;
            }

            return Task.FromResult(totalDistance.ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            throw new NotImplementedException();
        }

        protected override Task<Input> LoadInputState(string puzzleInput)
        {
            return Task.FromResult(new Input([.. puzzleInput.ToCharArray()]));
        }

        public record Input(List<char> Program);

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
