using Helpers.Structure;

namespace PuzzleDays
{
    public class Day01 : SingleExecutionPuzzle<Day01.Input>
    {
        public override PuzzleInfo Info => new(2026, 01, "Dusty Shed");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var mostCommonThree = InitialState.ContainerIds.GroupBy(x => x).OrderByDescending(g => g.Count()).Select(g => g.Key).Take(3);

            return Task.FromResult(mostCommonThree.Aggregate(1, (curr, next) => curr * next).ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            throw new NotImplementedException();
        }

        protected override Task<Input> LoadInputState(string puzzleInput)
        {
            return Task.FromResult(new Input([.. puzzleInput.Split("\r\n").Select(int.Parse)]));
        }

        public record Input(List<int> ContainerIds);
    }
}
