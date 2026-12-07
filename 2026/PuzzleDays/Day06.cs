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
            var lightMap = BuildLightMap(out var mapDimension);

            var middle = mapDimension / 2;

            return Task.FromResult(lightMap[new Coordinate(middle, middle)]
                                       .ToString());
        }

        private Dictionary<Coordinate, int> BuildLightMap(out int mapDimension)
        {
            var lightMap = new Dictionary<Coordinate, int>();

            var corners = InitialState.LightConnections.Where(x => x.Value.Count == 2)
                .ToList();

            mapDimension = (int)Math.Sqrt(InitialState.LightConnections.Count);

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

            return lightMap;
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            var map = BuildLightMap(out var dimension);
            var middleDim = dimension / 2;
            var middleCoord = new Coordinate(middleDim, middleDim);

            // Example uses different values from input
            var lightOneCoord = dimension == 3 ? new Coordinate(11, 20) : new Coordinate(47, 30);
            var lightTwoCoord = dimension == 3 ? new Coordinate(10, 22) : new Coordinate(29, 59);
            var lightThreeCoord = dimension == 3 ? new Coordinate(12, 20) : new Coordinate(56, 35);

            var targetLight = dimension == 3 ? 7 : 2026;

            var currentOne = map.Single(x => x.Value == 1).Key;
            var currentTwo = map.Single(x => x.Value == 2)
                .Key;
            var currentThree = map.Single(x => x.Value == 3)
                .Key;

            var rotations = 0;

            (currentOne, var inRightOrientation) = CalculateRotations(currentOne, currentTwo, currentThree, middleCoord, ref rotations);

            var xFlip = false;

            if (!inRightOrientation)
            {
                // Try flipping along the X line
                currentOne = FlipOnX(currentOne, middleCoord);
                currentTwo = FlipOnX(currentTwo, middleCoord);
                currentThree = FlipOnX(currentThree, middleCoord);

                (currentOne, inRightOrientation) = CalculateRotations(currentOne, currentTwo, currentThree, middleCoord, ref rotations);

                if (inRightOrientation)
                {
                    xFlip = true;
                }
                else
                {
                    // Flip back
                    currentOne = FlipOnX(currentOne, middleCoord);
                    currentTwo = FlipOnX(currentTwo, middleCoord);
                    currentThree = FlipOnX(currentThree, middleCoord);
                }
            }

            var yFlip = false;

            if (!inRightOrientation)
            {
                // Try flipping along the Y line
                currentOne = FlipOnY(currentOne, middleCoord);
                currentTwo = FlipOnY(currentTwo, middleCoord);
                currentThree = FlipOnY(currentThree, middleCoord);

                (currentOne, inRightOrientation) = CalculateRotations(currentOne, currentTwo, currentThree, middleCoord, ref rotations);

                if (inRightOrientation)
                {
                    yFlip = true;
                }
                else
                {
                    // Flip back
                    currentOne = FlipOnY(currentOne, middleCoord);
                    currentTwo = FlipOnY(currentTwo, middleCoord);
                    currentThree = FlipOnY(currentThree, middleCoord);
                }
            }

            if (!inRightOrientation)
            {
                // Flip on both
                currentOne = FlipOnX(currentOne, middleCoord);
                currentTwo = FlipOnX(currentTwo, middleCoord);
                currentThree = FlipOnX(currentThree, middleCoord);
                currentOne = FlipOnY(currentOne, middleCoord);
                currentTwo = FlipOnY(currentTwo, middleCoord);
                currentThree = FlipOnY(currentThree, middleCoord);

                (currentOne, inRightOrientation) = CalculateRotations(currentOne, currentTwo, currentThree, middleCoord, ref rotations);

                if (!inRightOrientation)
                {
                    throw new Exception("Couldn't find a good solution");
                }

                xFlip = true;
                yFlip = true;
            }

            // Now figure out the offset
            var dx = lightOneCoord.X - currentOne.X;
            var dy = lightOneCoord.Y - currentOne.Y;

            var targetLocation = map.Single(x => x.Value == targetLight).Key;

            // Flip if needed
            if (xFlip)
            {
                targetLocation = FlipOnX(targetLocation, middleCoord);
            }

            if (yFlip)
            {
                targetLocation = FlipOnY(targetLocation, middleCoord);
            }

            // Rotate the target then shift it
            for (var i = 0; i < rotations; i++)
            {
                targetLocation = RotateClockwise(targetLocation, middleCoord);
            }

            targetLocation.X += dx;
            targetLocation.Y += dy;

            return Task.FromResult(targetLocation.ToString());
        }

        private static (Coordinate, bool) CalculateRotations(Coordinate currentOne,
                                                             Coordinate currentTwo,
                                                             Coordinate currentThree,
                                                             Coordinate middleCoord,
                                                             ref int rotations)
        {
            while (!IsCorrectOrientation(currentOne, currentTwo, currentThree))
            {
                currentOne = RotateClockwise(currentOne, middleCoord);
                currentTwo = RotateClockwise(currentTwo, middleCoord);
                currentThree = RotateClockwise(currentThree, middleCoord);
                rotations++;

                if (rotations == 4)
                {
                    // We need to flip
                    rotations = 0;
                    return (currentOne, false);
                }
            }

            return (currentOne, true);
        }

        private static Coordinate RotateClockwise(Coordinate c, Coordinate center)
        {
            // TODO make this a helper?
            // Shift to origin
            var newX = c.X - center.X;
            var newY = c.Y - center.Y;

            // Rotate
            var originRotated = new Coordinate(newY, newX * -1);

            // Shift back
            return new Coordinate(originRotated.X + center.X, originRotated.Y + center.Y);
        }

        private static Coordinate FlipOnX(Coordinate c, Coordinate center)
        {
            // TODO make this a helper?
            // Shift to origin
            var newX = c.X - center.X;
            var newY = c.Y - center.Y;

            // Flip
            var originFlipped = new Coordinate(newX, newY * -1);

            // Shift back
            return new Coordinate(originFlipped.X + center.X, originFlipped.Y + center.Y);
        }

        private static Coordinate FlipOnY(Coordinate c, Coordinate center)
        {
            // TODO make this a helper?
            // Shift to origin
            var newX = c.X - center.X;
            var newY = c.Y - center.Y;

            // Flip
            var originFlipped = new Coordinate(newX * -1, newY);

            // Shift back
            return new Coordinate(originFlipped.X + center.X, originFlipped.Y + center.Y);
        }

        private static bool IsCorrectOrientation(Coordinate c1, Coordinate c2, Coordinate c3)
        {
            if (c1.X <= c2.X || c1.X >= c3.X || c2.X >= c3.X)
            {
                return false;
            }

            if (c1.Y >= c2.Y || c1.Y > c2.Y || c2.Y <= c3.Y)
            {
                return false;
            }

            return true;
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
