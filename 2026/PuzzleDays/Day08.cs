using Helpers.Structure;
using System.Text;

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
            var password = new StringBuilder();
            const decimal additive = 100000000000000m;

            for (var i = InitialState.Start + additive; i < InitialState.Start + additive + InitialState.Length; i++)
            {
                var indexInSeed = FindIndexInExpandedString(InitialState.Seed, i - 1);
                password.Append(InitialState.Seed[(int)indexInSeed]);
            }

            return Task.FromResult(password.ToString());
        }

        private static decimal FindIndexInExpandedString(string seed, decimal desiredIndex)
        {
            // The character at index K can be determined by looking at where it came from
            while (true)
            {
                // Once our desired index is within the seed, we can just grab it
                if (desiredIndex < seed.Length)
                {
                    return desiredIndex;
                }

                // First we find the step N where index K would've been added
                // Using some math to skip starting at 1 every time
                var lenStep = (decimal)Math.Max(1, Math.Floor(Math.Sqrt(2 * (double)(desiredIndex - seed.Length))));
                var length = seed.Length + (lenStep - 1) * lenStep / 2;

                while (length <= desiredIndex)
                {
                    length += lenStep;
                    lenStep++;
                }

                var step = lenStep - 1; // We add one extra before the loop ends
                var prevLength = length - step;
                // Now figure out the offset within the added characters that K is
                var offset = desiredIndex - prevLength;

                // sliceEnd is where in step N-1 was the end of the characters we reversed, for example, step 4 adds from index 3,4,5,6 so it ends at (2*4)-2
                var sliceEnd = (2 * step) - 2;
                // Now figure out where K was in step N-1
                var characterIndexInPreviousString = sliceEnd - offset;

                // Then just loop and look for that index
                desiredIndex = characterIndexInPreviousString;
            }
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
