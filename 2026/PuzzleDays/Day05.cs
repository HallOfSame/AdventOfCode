using Helpers.Structure;
using System.Text.RegularExpressions;
using Helpers.Extensions;

namespace PuzzleDays
{
    public partial class Day05 : SingleExecutionPuzzle<Day05.Input>
    {
        public override PuzzleInfo Info => new(2026, 5, "Rhythmic Factory");

        protected override Task<string> ExecutePuzzlePartOne()
        {
            var allValues = CalculateFinalValues(3, new MachineState(0));

            return Task.FromResult(allValues.Sum()
                                       .ToString());
        }

        protected override Task<string> ExecutePuzzlePartTwo()
        {
            var visited = new HashSet<string>();
            var allValues = new HashSet<int>();
            var valuesToTry = CalculatePressForEachButton(new MachineState(0), visited);
            allValues.UnionWith(valuesToTry);

            while (true)
            {
                var newValues = new HashSet<int>();

                foreach (var startingDisplay in valuesToTry)
                {
                    var afterPress = CalculatePressForEachButton(new MachineState(startingDisplay), visited);
                    afterPress.ExceptWith(valuesToTry);
                    newValues.UnionWith(afterPress);
                }

                if (newValues.Count == 0)
                {
                    break;
                }

                allValues.UnionWith(newValues);
                valuesToTry = newValues;
            }

            return Task.FromResult(allValues.Sum()
                                       .ToString());
        }

        private HashSet<int> CalculateFinalValues(int remainingPresses, MachineState currentDisplay)
        {
            if (remainingPresses == 0)
            {
                return [currentDisplay.DisplayValue];
            }

            var allValues = new HashSet<int>();

            foreach (var button in InitialState.Buttons)
            {
                var newDisplay = Machine.PressButton(button, currentDisplay);
                var possibleValues = CalculateFinalValues(remainingPresses - 1, newDisplay);

                allValues.UnionWith(possibleValues);
            }

            return allValues;
        }

        private HashSet<int> CalculatePressForEachButton(MachineState startingDisplay, HashSet<string> visited)
        {
            var resultingValues = new HashSet<int>();

            foreach (var button in InitialState.Buttons)
            {
                // Make sure we haven't already tried pressing this button with this starting value
                var stateCode = $"{startingDisplay.DisplayValue}|B{InitialState.Buttons.IndexOf(button)}";

                if (!visited.Add(stateCode))
                {
                    continue;
                }

                var newDisplay = Machine.PressButton(button, startingDisplay);

                if (newDisplay.DisplayValue > 9999)
                {
                    // Over 4 digits, the button does nothing
                    continue;
                }

                resultingValues.Add(newDisplay.DisplayValue);
            }

            return resultingValues;
        }

        protected override Task<Input> LoadInputState(string puzzleInput)
        {
            var matches = ButtonRegex()
                .Matches(puzzleInput);

            var buttons = new List<Button>();

            foreach (var match in matches.Select(x => x.Groups["buttonText"].Value))
            {
                switch (match)
                {
                    case "oct":
                        buttons.Add(new OctalButton());
                        continue;
                    case "bksp":
                        buttons.Add(new BackspaceButton());
                        continue;
                }

                if (match.StartsWith('*') || match.StartsWith('/'))
                {
                    var buttonValue = int.Parse(match[1..]);

                    buttons.Add(match.StartsWith('*')
                                    ? new MultiplyButton(buttonValue)
                                    : new DivideButton(buttonValue));
                }
                else if (match.Contains("->"))
                {
                    var split = match.Split("->");

                    buttons.Add(new ReplaceButton(int.Parse(split[0]), int.Parse(split[1])));
                }
                else
                {
                    buttons.Add(new AppendButton(int.Parse(match)));
                }
            }

            return Task.FromResult(new Input(buttons));
        }

        private record MachineState(int DisplayValue);

        private static class Machine
        {
            public static MachineState PressButton(Button button, MachineState initialState)
            {
                return new MachineState(DisplayValue: button.UpdateDisplay(initialState.DisplayValue));
            }
        }

        public abstract class Button
        {
            public abstract int UpdateDisplay(int currentDisplay);
        }

        public abstract class ButtonWithSingleValue(int value) : Button
        {
            public int Value { get; } = value;
        }

        public class AppendButton(int value) : ButtonWithSingleValue(value)
        {
            public override int UpdateDisplay(int currentDisplay)
            {
                return currentDisplay.AddDigit(Value);
            }
        }

        public class MultiplyButton(int value) : ButtonWithSingleValue(value)
        {
            public override int UpdateDisplay(int currentDisplay)
            {
                return currentDisplay * Value;
            }
        }

        public class DivideButton(int value) : ButtonWithSingleValue(value)
        {
            public override int UpdateDisplay(int currentDisplay)
            {
                return currentDisplay / Value;
            }
        }

        public class ReplaceButton(int fromValue, int toValue) : Button
        {
            public override int UpdateDisplay(int currentDisplay)
            {
                // The extension method doesn't handle 0 the way we want it to
                if (currentDisplay == 0 && fromValue == 0)
                {
                    return toValue;
                }

                return currentDisplay.ReplaceDigit(fromValue, toValue);
            }
        }

        public class OctalButton : Button
        {
            public override int UpdateDisplay(int currentDisplay)
            {
                return int.Parse(Convert.ToString(currentDisplay, 8));
            }
        }

        public class BackspaceButton : Button
        {
            public override int UpdateDisplay(int currentDisplay)
            {
                return currentDisplay / 10;
            }
        }

        public record Input(List<Button> Buttons);

        [GeneratedRegex(@"\[(?<buttonText>.*?)\]")]
        private static partial Regex ButtonRegex();
    }
}
