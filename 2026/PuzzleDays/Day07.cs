using System.Text.RegularExpressions;
using Helpers.Maps;
using Helpers.Structure;

namespace PuzzleDays
{
    public partial class Day07 : SingleExecutionPuzzle<Day07.Input>
    {
        public override PuzzleInfo Info => new(2026, 7, "Lava Flows");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var toFind = new Stack<string>();
            toFind.Push("SHOVEL");

            var map = new Dictionary<string, Coordinate>();

            while (toFind.Count != 0)
            {
                var instruction = InitialState.InstructionsById[toFind.Peek()];

                if (instruction is AbsoluteInstruction absInstruction)
                {
                    absInstruction.ResolveLocation(map);
                    toFind.Pop();
                }
                else if (instruction is RelativeInstruction relInstruction)
                {
                    if (!map.ContainsKey(relInstruction.RelativeTo))
                    {
                        toFind.Push(relInstruction.RelativeTo);
                        continue;
                    }

                    relInstruction.ResolveLocation(map);
                    toFind.Pop();
                }
                else if (instruction is BetweenInstruction betweenInstruction)
                {
                    var needToResolve = false;

                    if (!map.ContainsKey(betweenInstruction.RelativeOne))
                    {
                        needToResolve = true;
                        toFind.Push(betweenInstruction.RelativeOne);
                    }

                    if (!map.ContainsKey(betweenInstruction.RelativeTwo))
                    {
                        needToResolve = true;
                        toFind.Push(betweenInstruction.RelativeTwo);
                    }

                    if (needToResolve)
                    {
                        continue;
                    }

                    betweenInstruction.ResolveLocation(map);
                    toFind.Pop();
                }
            }

            return Task.FromResult(map["SHOVEL"]
                                       .ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            throw new NotImplementedException();
        }

        protected override Task<Input> LoadInputState(string puzzleInput)
        {
            var instructions = new Dictionary<string, Instruction>();

            foreach (var line in puzzleInput.Trim()
                         .Split("\r\n"))
            {
                var absMatch = AbsoluteInstructionRegex()
                    .Match(line);

                if (absMatch.Success)
                {
                    var id = absMatch.Groups["id"].Value;
                    instructions[id] = new AbsoluteInstruction(id,
                                                               new Coordinate(int.Parse(absMatch.Groups["xCoord"]
                                                                                       .Value),
                                                                              int.Parse(absMatch.Groups["yCoord"]
                                                                                       .Value)));
                    continue;
                }

                var relativeMatch = RelativeInstructionRegex()
                    .Match(line);

                if (relativeMatch.Success)
                {
                    var id = relativeMatch.Groups["id"].Value;
                    instructions[id] = new RelativeInstruction(id,
                                                               relativeMatch.Groups["relativeTo"].Value,
                                                               new Coordinate(int.Parse(relativeMatch.Groups["xCoord"]
                                                                                  .Value),
                                                                              int.Parse(relativeMatch.Groups["yCoord"]
                                                                                  .Value)));
                    continue;
                }

                var betweenMatch = InBetweenInstructionRegex()
                    .Match(line);

                if (betweenMatch.Success)
                {
                    var id = betweenMatch.Groups["id"].Value;
                    instructions[id] = new BetweenInstruction(id,
                                                              betweenMatch.Groups["relativeOne"].Value,
                                                              betweenMatch.Groups["relativeTwo"].Value);
                    continue;
                }

                throw new InvalidOperationException($"Failed to match {line}");
            }

            return Task.FromResult(new Input(instructions));
        }

        [GeneratedRegex(@"(?<id>.*) is at (?<xCoord>\d*),(?<yCoord>\d*)")]
        private partial Regex AbsoluteInstructionRegex();

        [GeneratedRegex(@"(?<id>.*) is (?<xCoord>[+|-]\d*),(?<yCoord>[+|-]\d*) from (?<relativeTo>.*)")]
        private partial Regex RelativeInstructionRegex();

        [GeneratedRegex(@"(?<id>.*) is between (?<relativeOne>.*) and (?<relativeTwo>.*)")]
        private partial Regex InBetweenInstructionRegex();

        public record Input(Dictionary<string, Instruction> InstructionsById);

        public abstract class Instruction
        {
            public abstract Coordinate ResolveLocation(Dictionary<string, Coordinate> map);
        }

        public class AbsoluteInstruction(string id, Coordinate location) : Instruction
        {
            public override Coordinate ResolveLocation(Dictionary<string, Coordinate> map)
            {
                map[id] = location;

                return location;
            }
        }

        public class RelativeInstruction(string id, string relativeTo, Coordinate offset) : Instruction
        {
            public string RelativeTo => relativeTo;

            public override Coordinate ResolveLocation(Dictionary<string, Coordinate> map)
            {
                if (!map.TryGetValue(relativeTo, out var relativeToLocation))
                {
                    throw new InvalidOperationException($"Have not located {relativeTo}");
                }

                var location = new Coordinate(relativeToLocation.X + offset.X, relativeToLocation.Y + offset.Y);

                map[id] = location;

                return location;
            }
        }

        public class BetweenInstruction(string id, string relativeOne, string relativeTwo) : Instruction
        {
            public string RelativeOne => relativeOne;
            public string RelativeTwo => relativeTwo;

            public override Coordinate ResolveLocation(Dictionary<string, Coordinate> map)
            {
                if (!map.TryGetValue(relativeOne, out var relativeOneLocation))
                {
                    throw new InvalidOperationException($"Have not located {relativeOne}");
                }

                if (!map.TryGetValue(relativeTwo, out var relativeTwoLocation))
                {
                    throw new InvalidOperationException($"Have not located {relativeTwo}");
                }

                var location = new Coordinate((int)((relativeOneLocation.X + relativeTwoLocation.X) / 2), (int)((relativeOneLocation.Y + relativeTwoLocation.Y) / 2));

                map[id] = location;

                return location;
            }
        }
    }
}
