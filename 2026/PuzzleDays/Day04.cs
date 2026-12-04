using System.Text;
using Helpers.Logging;
using Helpers.Structure;

namespace PuzzleDays
{
    public class Day04(ProgressLogger logger) : SingleExecutionPuzzle<Day04.Input>
    {
        public override PuzzleInfo Info => new(2026, 4, "Perilous Pier");
        
        protected override Task<string> ExecutePuzzlePartOne()
        {
            var total = 0;

            foreach (var barcode in InitialState.DamagedBarcodes)
            {
                for (var instructionLength = 1; instructionLength <= barcode.Length; instructionLength++)
                {
                    var (valid, actualInstruction) =
                        CanProduceBarcode(instructionLength, barcode, barcode[..instructionLength]);

                    if (!valid)
                    {
                        continue;
                    }

                    // logger.LogProgress($"Can use {actualInstruction} (len {instructionLength}) for {barcode}");

                    total += instructionLength;
                    break;
                }
            }

            return Task.FromResult(total.ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            var megaBarcodeSb = new StringBuilder();

            InitialState.DamagedBarcodes.ForEach(b => megaBarcodeSb.Append(b));

            var megaBarcode = megaBarcodeSb.ToString();

            for (var instructionLength = 1; instructionLength <= megaBarcode.Length; instructionLength++)
            {
                var (valid, actualInstruction) =
                    CanProduceBarcode(instructionLength, megaBarcode, megaBarcode[..instructionLength]);

                if (!valid)
                {
                    continue;
                }

                return Task.FromResult(instructionLength.ToString());
            }

            throw new Exception("Did not find a solution");
        }

        private (bool, string) CanProduceBarcode(int instructionLength, string barcode, string instruction)
        {
            var index = instructionLength;

            while (true)
            {
                if (index >= barcode.Length)
                {
                    // We processed the entire string and it worked
                    return (true, instruction);
                }

                var updatedInstruction = instruction.ToCharArray();
                // If we are at the end, don't check the full instruction
                var sizeToCheck = Math.Min(instructionLength, barcode.Length - index);
                var nextChunk = barcode[index .. (index + sizeToCheck)];

                for (var i = 0; i < sizeToCheck; i++)
                {
                    if (nextChunk[i] == instruction[i] || nextChunk[i] == '?')
                    {
                        // Matches, we are good
                        continue;
                    }

                    if (instruction[i] == '?')
                    {
                        // This can match but the instruction must be this character now
                        updatedInstruction[i] = nextChunk[i];
                        continue;
                    }

                    // Invalid, the instruction isn't open and doesn't match
                    return (false, string.Empty);
                }

                index += instructionLength;
                instruction = new string(updatedInstruction);
            }
        }

        protected override Task<Input> LoadInputState(string puzzleInput)
        {
            var barcodes = puzzleInput.Split("\r\n");

            return Task.FromResult(new Input(barcodes.ToList()));
        }

        public record Input(List<string> DamagedBarcodes);
    }
}
