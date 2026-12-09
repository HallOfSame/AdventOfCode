using Helpers.Structure;

namespace PuzzleDays
{
    public class Day08 : SingleExecutionPuzzle<Day08.Input>
    {
        public override PuzzleInfo Info => new(2026, 8, "Word Pass");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var currentString = InitialState.Seed.ToCharArray()
                .ToList();

            var step = 0;

            while (currentString.Count < InitialState.Start + InitialState.Length)
            {
                currentString = ExtendString(step++, currentString);
            }

            return Task.FromResult(new string(currentString[(InitialState.Start - 1).. (InitialState.Start - 1 +
                                                                InitialState.Length)]
                                                  .ToArray()));
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            throw new NotImplementedException();
        }

        private static List<char> ExtendString(int step, List<char> currentString)
        {
            var characters = currentString.Skip(step)
                .Take(step + 1)
                .Reverse();

            currentString.AddRange(characters);

            return currentString;
        }

        protected override Task<Input> LoadInputState(string puzzleInput)
        {
            var lines = puzzleInput.Trim()
                .Split("\r\n");

            var seed = lines[0]
                .TrimStart("Seed: ")
                .ToString();

            var start = int.Parse(lines[1]
                                      .TrimStart("Password start: "));

            var length = int.Parse(lines[2]
                                      .TrimStart("Password length: "));

            return Task.FromResult(new Input(seed, start, length));
        }

        public record Input(string Seed, int Start, int Length);
    }
}
