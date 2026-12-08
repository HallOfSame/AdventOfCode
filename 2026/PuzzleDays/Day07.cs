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
            var map = LocateId("SHOVEL");

            return Task.FromResult(map["SHOVEL"]
                                       .ToString());
        }

        private Dictionary<string, Coordinate> LocateId(string idToFind)
        {
            var toFind = new Stack<string>();
            toFind.Push(idToFind);

            var map = new Dictionary<string, Coordinate>();

            while (toFind.Count != 0)
            {
                // Using first works for part 1, not even sure there is more than 1 ever
                var instruction = InitialState.InstructionsById[toFind.Peek()]
                    .First();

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

            return map;
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            // This doesn't work because it isn't as straightforward
            // As an example, you end up needing to find CS which is not directly referenced
            // But you find another A is between B and C that matches the instruction CS appears in
            // Trying to rework LocateId didn't work very well, think it needs to be a DFS
            // What happens is (another example):
                // Trying to find RHR from STR
                // The other instructions that match reference STR are:
                // STR is between MPVJSR and HMCPDJ
                // CHSBPT is -130,+349 from STR
                // We need to ignore the RHR instruction (because that is a loop)
                // We also need to try solving going from the first instruction
                // But if that doesn't work it needs to backtrack and try from the second instruction
            // There are other edge cases that are probably being missed
            // Some I can think of:
                // Reverse offset: need B and the instruction is A is (X,Y) from B; we can try to find A
                // Matching between: As above, A is between B and C && A is between D and E (B == D, C == E) (can these be reversed where B == E?)
                // Matching between 2: A is between B and C, D is between B and C (A == D)
                // Same offset: A is (X,Y) from D and either B is (X,Y) from D or A is (X,Y) from C, A B and C are all the same
            var map = LocateId("X");

            return Task.FromResult(map["X"]
                                       .ToString());
        }

        protected override Task<Input> LoadInputState(string puzzleInput)
        {
            var instructions = new Dictionary<string, List<Instruction>>();

            foreach (var line in puzzleInput.Trim()
                         .Split("\r\n"))
            {
                var absMatch = AbsoluteInstructionRegex()
                    .Match(line);

                string? id = null;
                Instruction? newInstruction = null;

                if (absMatch.Success)
                {
                    id = absMatch.Groups["id"].Value;
                    newInstruction = new AbsoluteInstruction(id,
                                                             new Coordinate(int.Parse(absMatch.Groups["xCoord"]
                                                                                .Value),
                                                                            int.Parse(absMatch.Groups["yCoord"]
                                                                                .Value)));
                }
                else
                {
                    var relativeMatch = RelativeInstructionRegex()
                        .Match(line);

                    if (relativeMatch.Success)
                    {
                        id = relativeMatch.Groups["id"].Value;
                        newInstruction = new RelativeInstruction(id,
                                                                   relativeMatch.Groups["relativeTo"].Value,
                                                                   new Coordinate(int.Parse(relativeMatch
                                                                        .Groups["xCoord"]
                                                                        .Value),
                                                                    int.Parse(relativeMatch.Groups["yCoord"]
                                                                                  .Value)));
                    }
                    else
                    {
                        var betweenMatch = InBetweenInstructionRegex()
                            .Match(line);

                        if (betweenMatch.Success)
                        {
                            id = betweenMatch.Groups["id"].Value;
                            newInstruction = new BetweenInstruction(id,
                                                                    betweenMatch.Groups["relativeOne"].Value,
                                                                    betweenMatch.Groups["relativeTwo"].Value);
                        }
                    }
                }

                if (id is null)
                {
                    throw new InvalidOperationException($"Failed to match {line}");
                }

                if (!instructions.TryGetValue(id, out var existingList))
                {
                    existingList = [];
                    instructions[id] = existingList;
                }

                existingList.Add(newInstruction!);
            }

            return Task.FromResult(new Input(instructions));
        }

        [GeneratedRegex(@"(?<id>.*) is at (?<xCoord>\d*),(?<yCoord>\d*)")]
        private partial Regex AbsoluteInstructionRegex();

        [GeneratedRegex(@"(?<id>.*) is (?<xCoord>[+|-]\d*),(?<yCoord>[+|-]\d*) from (?<relativeTo>.*)")]
        private partial Regex RelativeInstructionRegex();

        [GeneratedRegex(@"(?<id>.*) is between (?<relativeOne>.*) and (?<relativeTwo>.*)")]
        private partial Regex InBetweenInstructionRegex();

        public record Input(Dictionary<string, List<Instruction>> InstructionsById);

        public abstract class Instruction(string id)
        {
            public string Id => id;

            public abstract Coordinate ResolveLocation(Dictionary<string, Coordinate> map);
        }

        public class AbsoluteInstruction(string id, Coordinate location) : Instruction(id)
        {
            public override Coordinate ResolveLocation(Dictionary<string, Coordinate> map)
            {
                map[id] = location;

                return location;
            }
        }

        public class RelativeInstruction(string id, string relativeTo, Coordinate offset) : Instruction(id)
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

        public class BetweenInstruction(string id, string relativeOne, string relativeTwo) : Instruction(id)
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

            public bool References(string idToCheck)
            {
                return RelativeOne == idToCheck || RelativeTwo == idToCheck;
            }
        }
    }
}
