namespace AdventOfCode2026.Days
{
    internal class Day5 : IDay<long>
    {
        internal enum Command
        {
            Append,
            Mult,
            Div,
            Replace,
            Oct,
            BKSP
        }
        private List<(Command, (long, long))> _commands = [];
        public async Task<long> SolvePart1Async()
        {
            await ReadInput();
            _allNumbers = [];
            Press3Buttons(0, 1);
            return _allNumbers.Sum();
        }
        private void Press3Buttons(long currentNumber, int currentPressCount)
        {
            if (currentPressCount > 3)
            {
                return;
            }
            foreach (var command in _commands)
            {
                var newNumber = ApplyCommand(command, currentNumber);
                _allNumbers.Add(newNumber);
                Press3Buttons(newNumber, currentPressCount + 1);
            }
            return;
        }

        private long ApplyCommand((Command, (long, long)) command, long currentNumber)
        {
            switch (command.Item1)
            {
                case Command.Append:
                    {
                        currentNumber = currentNumber * 10 + command.Item2.Item1;
                        break;
                    }
                case Command.Mult:
                    {
                        currentNumber *= command.Item2.Item1;
                        break;
                    }
                case Command.Div:
                    {
                        currentNumber = currentNumber / command.Item2.Item1;
                        break;
                    }
                case Command.BKSP:
                    {
                        currentNumber = currentNumber / 10;
                        break;
                    }
                case Command.Replace:
                    {
                        var stringified = currentNumber.ToString();
                        stringified = stringified.Replace(command.Item2.Item1.ToString()[0], command.Item2.Item2.ToString()[0]);
                        currentNumber = long.Parse(stringified);
                        break;
                    }
                case Command.Oct:
                    {
                        var oct = Convert.ToString(currentNumber, 8);
                        currentNumber = long.Parse(oct);
                        break;
                    }
            }
            return currentNumber;
        }

        public async Task<long> SolvePart2Async()
        {
            _allNumbers = [];
            await ReadInput();
            PressNextButton(0);
            return _allNumbers.Sum();
        }

        private HashSet<long> _allNumbers = new HashSet<long>();
        private void PressNextButton(long currentNumber)
        {
            foreach (var command in _commands)
            {
                var newNumber = ApplyCommand(command, currentNumber);
                if (newNumber < 10000 && _allNumbers.Add(newNumber))
                {
                    PressNextButton(newNumber);
                }
            }
            return;
        }

        private async Task ReadInput()
        {
            _commands.Clear();
            var input = await ReadFileUtils.ReadFileAsync(5);
            var line = input[0];
            line = line.Replace("[", "");
            line = line.Replace("]", "");
            var commands = line.Split(' ');

            foreach (var command in commands)
            {
                if (command.StartsWith('*'))
                {
                    _commands.Add((Command.Mult, (int.Parse(command.Substring(1)), 0)));
                    continue;
                }
                if (command.StartsWith('/'))
                {
                    _commands.Add((Command.Div, (int.Parse(command.Substring(1)), 0)));
                    continue;
                }
                if (command.Contains("->"))
                {
                    _commands.Add((Command.Replace, (int.Parse(command.Substring(0, 1)), int.Parse(command.Substring(3)))));
                    continue;
                }
                if (command.Contains("oct"))
                {
                    _commands.Add((Command.Oct, (0, 0)));
                    continue;
                }
                if (command.Contains("bksp"))
                {
                    _commands.Add((Command.BKSP, (0, 0)));
                    continue;
                }
                _commands.Add((Command.Append, (int.Parse(command), 0)));
            }
        }
    }
}