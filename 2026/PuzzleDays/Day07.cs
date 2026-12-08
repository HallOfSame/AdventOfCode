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
                else if (instruction is OffsetInstruction relInstruction)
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
            var location = ResolveLocation(["X"], [], [.. InitialState.InstructionsById.Values.SelectMany(x => x)], []);

            if (location is null)
            {
                throw new Exception("Could not find a way to resolve X");
            }

            return Task.FromResult(location.ToString());
        }

        private static Coordinate? ResolveLocation(List<string> path, Dictionary<string, Coordinate?> knownMap, List<Instruction> allInstructions, Dictionary<string, HashSet<string>> equalGroups)
        {
            var targetId = path[^1];

            if (knownMap.TryGetValue(targetId, out var coordinate) && coordinate is not null)
            {
                return SyncKnownWithEqual(targetId, coordinate);
            }

            var syncedFromEqual = SyncKnownWithEqual(targetId, null);
            if (syncedFromEqual is not null)
            {
                return syncedFromEqual;
            }

            var referenceThis = allInstructions.Where(x => x.References(targetId)).ToList();
            var isForThis = referenceThis.Where(x => x.Id == targetId).ToList();

            var absolute = isForThis.OfType<AbsoluteInstruction>().FirstOrDefault();
            if (absolute is not null)
            {
                return SyncKnownWithEqual(targetId, absolute.ResolveLocation(knownMap));
            }

            foreach(var offset in isForThis.OfType<OffsetInstruction>())
            {
                if (!path.Contains(offset.RelativeTo))
                {
                    path.Add(offset.RelativeTo);
                    var offsetLocation = ResolveLocation(path, knownMap, allInstructions, equalGroups);
                    path.Remove(offset.RelativeTo);

                    if (offsetLocation is not null)
                    {
                        return SyncKnownWithEqual(targetId, offset.ResolveLocation(knownMap));
                    }
                }

                // We are looking for A is (x,y) from C
                // If we see B is (x,y) from C, we are at B and can try finding that
                var sameOffsetDistance = allInstructions
                    .OfType<OffsetInstruction>()
                    .Where(x => x.Id != targetId && x.Offset.Equals(offset.Offset) && x.RelativeTo == offset.RelativeTo)
                    .ToList();

                foreach(var sameDistance in sameOffsetDistance)
                {
                    if (path.Contains(sameDistance.Id))
                    {
                        continue;
                    }

                    path.Add(sameDistance.Id);
                    var matchingLocation = ResolveLocation(path, knownMap, allInstructions, equalGroups);
                    path.Remove(sameDistance.Id);

                    if (matchingLocation is not null)
                    {
                        MarkEqual(targetId, sameDistance.Id);
                        return SyncKnownWithEqual(targetId, matchingLocation);
                    }
                }
            }

            foreach (var between in isForThis.OfType<BetweenInstruction>())
            {
                Coordinate? relOneLoc = null;
                if (!path.Contains(between.RelativeOne))
                {
                    path.Add(between.RelativeOne);
                    relOneLoc = ResolveLocation(path, knownMap, allInstructions, equalGroups);
                    path.Remove(between.RelativeOne);
                }

                Coordinate? relTwoLoc = null;
                if (!path.Contains(between.RelativeTwo))
                {
                    path.Add(between.RelativeTwo);
                    relTwoLoc = ResolveLocation(path, knownMap, allInstructions, equalGroups);
                    path.Remove(between.RelativeTwo);
                }

                if (relOneLoc is not null && relTwoLoc is not null)
                {
                    return SyncKnownWithEqual(targetId, between.ResolveLocation(knownMap));
                }

                // Another between has the exact same endpoints, equal to our target
                var matchingBetweens = allInstructions
                    .OfType<BetweenInstruction>()
                    .Where(x => x.Id != targetId && x.SameEndpoints(between))
                    .ToList();

                foreach (var match in matchingBetweens)
                {
                    if (path.Contains(match.Id))
                    {
                        continue;
                    }

                    path.Add(match.Id);
                    var location = ResolveLocation(path, knownMap, allInstructions, equalGroups);
                    path.Remove(match.Id);

                    if (location is not null)
                    {
                        MarkEqual(targetId, match.Id);
                        return SyncKnownWithEqual(targetId, location);
                    }
                }

                // Rule 6 (midpoint side): M1 is between (A1, B1) and M2 is between (A2, B2).
                // If vector(A1 -> A2) == vector(B1 -> B2) == v, then M2 = M1 + v (so M1 = M2 - v).
                var parallelogramMidpoint = TryResolveMidpointFromParallelogram(between, path, knownMap, allInstructions, equalGroups);
                if (parallelogramMidpoint is not null)
                {
                    return SyncKnownWithEqual(targetId, parallelogramMidpoint);
                }
            }

            var remainingOptions = referenceThis.Where(x => !isForThis.Contains(x)).ToList();

            foreach (var offset in remainingOptions.OfType<OffsetInstruction>())
            {
                if (path.Contains(offset.Id))
                {
                    continue;
                }

                // Reverse offset: need B and the instruction is A is (X,Y) from B; we can try to find A and then reverse the offset
                path.Add(offset.Id);
                var idLocation = ResolveLocation(path, knownMap, allInstructions, equalGroups);
                path.Remove(offset.Id);

                if (idLocation is not null)
                {
                    var location = new Coordinate(idLocation.X - offset.Offset.X, idLocation.Y - offset.Offset.Y);
                    return SyncKnownWithEqual(targetId, location);
                }
            }

            foreach (var betweenReference in remainingOptions.OfType<BetweenInstruction>())
            {
                var targetIsRelOne = betweenReference.RelativeOne == targetId;
                var otherEndpoint = targetIsRelOne ? betweenReference.RelativeTwo : betweenReference.RelativeOne;

                // If we can find the other two sides we can figure out where our target is
                if (!path.Contains(betweenReference.Id))
                {
                    path.Add(betweenReference.Id);
                    var midLocation = ResolveLocation(path, knownMap, allInstructions, equalGroups);
                    path.Remove(betweenReference.Id);

                    if (midLocation is not null && !path.Contains(otherEndpoint))
                    {
                        path.Add(otherEndpoint);
                        var otherLocation = ResolveLocation(path, knownMap, allInstructions, equalGroups);
                        path.Remove(otherEndpoint);

                        if (otherLocation is not null)
                        {
                            var xOff = midLocation.X - otherLocation.X;
                            var yOff = midLocation.Y - otherLocation.Y;
                            var location = new Coordinate(midLocation.X + xOff, midLocation.Y + yOff);
                            return SyncKnownWithEqual(targetId, location);
                        }
                    }
                }

                // Matching between: A is between B and C && A is between D and E (B == D, C == E) (also try if these are reversed where B == E/C == D)
                var otherBetweenWithSameMidpoint = allInstructions
                    .OfType<BetweenInstruction>()
                    .Where(x => x.Id == betweenReference.Id && x != betweenReference)
                    .ToList();

                foreach (var otherInstruction in otherBetweenWithSameMidpoint)
                {
                    string? candidateEqualId = null;

                    if (otherInstruction.RelativeOne == otherEndpoint)
                    {
                        candidateEqualId = otherInstruction.RelativeTwo;
                    }
                    else if (otherInstruction.RelativeTwo == otherEndpoint)
                    {
                        candidateEqualId = otherInstruction.RelativeOne;
                    }

                    if (candidateEqualId is null || candidateEqualId == targetId || path.Contains(candidateEqualId))
                    {
                        continue;
                    }

                    path.Add(candidateEqualId);
                    var matchingLocation = ResolveLocation(path, knownMap, allInstructions, equalGroups);
                    path.Remove(candidateEqualId);

                    if (matchingLocation is not null)
                    {
                        MarkEqual(targetId, candidateEqualId);
                        return SyncKnownWithEqual(targetId, matchingLocation);
                    }
                }
            }

            return null;

            Coordinate? TryResolveMidpointFromParallelogram(
                BetweenInstruction m1Rule,
                List<string> currentPath,
                Dictionary<string, Coordinate?> map,
                List<Instruction> instructions,
                Dictionary<string, HashSet<string>> equals)
            {
                // Had to get this one from Reddit
                // Basically if we have:
                // A is between B and C
                // D is between E and F
                // And we know the offset from B to E and C to F are the same
                // Then we can calculate A using that same offset applied to D
                var a1 = m1Rule.RelativeOne;
                var b1 = m1Rule.RelativeTwo;

                var otherMidpoints = instructions.OfType<BetweenInstruction>().Where(x => x.Id != m1Rule.Id);

                foreach (var m2Rule in otherMidpoints)
                {
                    if (currentPath.Contains(m2Rule.Id))
                    {
                        continue;
                    }

                    // Try pairing the endpoints both ways: (a1->a2, b1->b2) and (a1->b2, b1->a2)
                    var pairings = new[]
                    {
                        (a2: m2Rule.RelativeOne, b2: m2Rule.RelativeTwo),
                        (a2: m2Rule.RelativeTwo, b2: m2Rule.RelativeOne)
                    };

                    foreach (var pair in pairings)
                    {
                        // See if we have an offset instruction for each pair
                        if (!TryGetDirectedOffset(a1, pair.a2, instructions, out var vecA) ||
                            !TryGetDirectedOffset(b1, pair.b2, instructions, out var vecB))
                        {
                            continue;
                        }

                        // If they don't match, this gives us nothing
                        if (!(vecA?.Equals(vecB) ?? false))
                        {
                            continue;
                        }

                        // They match so we can resolve if we can find the midpoint the other instruction was for
                        currentPath.Add(m2Rule.Id);
                        var m2Coord = ResolveLocation(currentPath, map, instructions, equals);
                        currentPath.Remove(m2Rule.Id);

                        if (m2Coord is not null)
                        {
                            return new Coordinate(m2Coord.X - vecA.X, m2Coord.Y - vecA.Y);
                        }
                    }
                }

                return null;
            }

            bool TryGetDirectedOffset(string fromId, string toId, List<Instruction> instructions, out Coordinate? delta)
            {
                // Direct: toId = fromId + off
                var direct = instructions.OfType<OffsetInstruction>()
                    .FirstOrDefault(o => o.Id == toId && o.RelativeTo == fromId);
                if (direct is not null)
                {
                    delta = direct.Offset;
                    return true;
                }

                // Reverse: fromId = toId + off => toId = fromId - off
                var reverse = instructions.OfType<OffsetInstruction>()
                    .FirstOrDefault(o => o.Id == fromId && o.RelativeTo == toId);
                if (reverse is not null)
                {
                    delta = new Coordinate(-reverse.Offset.X, -reverse.Offset.Y);
                    return true;
                }

                delta = null;
                return false;
            }

            void MarkEqual(string first, string second)
            {
                if (first == second)
                {
                    return;
                }

                equalGroups.TryGetValue(first, out var g1);
                equalGroups.TryGetValue(second, out var g2);

                var merged = new HashSet<string> { first, second };
                if (g1 is not null)
                {
                    merged.UnionWith(g1);
                }

                if (g2 is not null)
                {
                    merged.UnionWith(g2);
                }

                foreach (var id in merged)
                {
                    equalGroups[id] = merged;
                }
            }

            Coordinate? SyncKnownWithEqual(string id, Coordinate? coord)
            {
                if (coord is not null)
                {
                    knownMap[id] = coord;
                    if (equalGroups.TryGetValue(id, out var group))
                    {
                        foreach (var peer in group)
                        {
                            knownMap[peer] = coord;
                        }
                    }
                    return coord;
                }

                if (equalGroups.TryGetValue(id, out var peers))
                {
                    foreach (var peer in peers)
                    {
                        if (knownMap.TryGetValue(peer, out var peerCoord) && peerCoord is not null)
                        {
                            knownMap[id] = peerCoord;
                            return peerCoord;
                        }
                    }
                }

                return null;
            }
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
                        newInstruction = new OffsetInstruction(id,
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

            public abstract bool References(string idToCheck);
        }

        public class AbsoluteInstruction(string id, Coordinate location) : Instruction(id)
        {
            public override Coordinate ResolveLocation(Dictionary<string, Coordinate> map)
            {
                map[id] = location;

                return location;
            }

            public override bool References(string idToCheck)
            {
                return Id == idToCheck;
            }
        }

        public class OffsetInstruction(string id, string relativeTo, Coordinate offset) : Instruction(id)
        {
            public string RelativeTo => relativeTo;

            public Coordinate Offset { get; } = offset;

            public override Coordinate ResolveLocation(Dictionary<string, Coordinate> map)
            {
                if (!map.TryGetValue(relativeTo, out var relativeToLocation))
                {
                    throw new InvalidOperationException($"Have not located {relativeTo}");
                }

                var location = new Coordinate(relativeToLocation.X + Offset.X, relativeToLocation.Y + Offset.Y);

                map[id] = location;

                return location;
            }

            public override bool References(string idToCheck)
            {
                return Id == idToCheck || RelativeTo == idToCheck;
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

            public bool SameEndpoints(BetweenInstruction other)
            {
                return (other.RelativeOne == RelativeOne && other.RelativeTwo == RelativeTwo) || (other.RelativeTwo == RelativeOne && other.RelativeOne == RelativeTwo);
            }

            public override bool References(string idToCheck)
            {
                return Id == idToCheck || RelativeOne == idToCheck || RelativeTwo == idToCheck;
            }
        }
    }
}
