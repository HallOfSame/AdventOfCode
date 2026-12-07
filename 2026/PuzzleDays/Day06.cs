using Helpers.Extensions;
using Helpers.Maps;
using Helpers.Structure;

namespace PuzzleDays
{
    public class Day06 : SingleExecutionPuzzle<Day06.Input>
    {
        public override PuzzleInfo Info => new(2026, 6, "Obscured Airfield");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var lightMap = new Dictionary<Coordinate, int>();

            var corners = InitialState.LightConnections.Where(x => x.Value.Count == 2)
                .ToList();

            var mapDimension = (int)Math.Sqrt(InitialState.LightConnections.Count);

            // Pick one for the origin
            lightMap[new Coordinate(0, 0)] = corners[0].Key;

            // Fill the outline
            var remainingOutlineLights = InitialState.LightConnections.Where(x => x.Value.Count <= 3)
                .ToList();

            remainingOutlineLights.RemoveAll(x => x.Key == corners[0].Key);

            var direction = Direction.East;
            var previous = corners[0].Key;
            var nextLocation = new Coordinate(0, 0);

            while (remainingOutlineLights.Count > 0)
            {
                nextLocation = nextLocation.GetDirection(direction);

                var match = remainingOutlineLights.First(x => x.Value.Contains(previous));
                remainingOutlineLights.RemoveAll(x => x.Key == match.Key);

                if (match.Value.Count == 2)
                {
                    direction = direction.TurnLeft90();
                }

                lightMap[nextLocation] = match.Key;
                previous = match.Key;
            }

            // Now handle the rest
            var remainingLights = InitialState.LightConnections.Where(x => !lightMap.ContainsValue(x.Key))
                .ToList();

            var start = new Coordinate(1, 1);
            var nextSpot = start;
            direction = Direction.East;

            // Spiral inwards
            while (remainingLights.Count > 0)
            {
                // Find what we know connects here
                var knownConnections = nextSpot.GetNeighbors()
                    .Where(lightMap.ContainsKey)
                    .Select(c => lightMap[c])
                    .ToHashSet();

                // Plug in the match
                var match = remainingLights.First(x => knownConnections.All(c => x.Value.Contains(c)));
                remainingLights.RemoveAll(x => x.Key == match.Key);

                lightMap[nextSpot] = match.Key;

                // Turn if needed
                var nextInDirection = nextSpot.GetDirection(direction);

                if (lightMap.ContainsKey(nextInDirection))
                {
                    direction = direction.TurnLeft90();
                    nextSpot = nextSpot.GetDirection(direction);
                }
                else
                {
                    nextSpot = nextInDirection;
                }

                if (nextSpot == start)
                {
                    // If we got back to where we started, go in one more
                    nextSpot = nextSpot.GetDirection(Direction.NorthEast);
                }
            }

            var middle = mapDimension / 2;

            return Task.FromResult(lightMap[new Coordinate(middle, middle)]
                                       .ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            throw new NotImplementedException();
        }

        protected override Task<Input> LoadInputState(string puzzleInput)
        {
            var lines = puzzleInput.Trim().Split("\r\n");
            var connections = new Dictionary<int, HashSet<int>>();

            foreach (var line in lines)
            {
                var split = line.Split('-');
                var currentLight = int.Parse(split[0]);
                var connectedToCurrent = split[1]
                    .Split(',')
                    .Select(int.Parse)
                    .ToList();

                if (!connections.TryGetValue(currentLight, out var existingConnections))
                {
                    existingConnections = [];
                    connections[currentLight] = existingConnections;
                }

                foreach (var connected in connectedToCurrent)
                {
                    existingConnections.Add(connected);

                    if (!connections.TryGetValue(connected, out var connectedToConnected))
                    {
                        connectedToConnected = [];
                        connections[connected] = connectedToConnected;
                    }

                    connectedToConnected.Add(currentLight);
                }
            }

            return Task.FromResult(new Input(connections));
        }

        public record Input(Dictionary<int, HashSet<int>> LightConnections);

    }
}
