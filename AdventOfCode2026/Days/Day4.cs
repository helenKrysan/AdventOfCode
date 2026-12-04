namespace AdventOfCode2026.Days
{
    internal class Day4 : IDay<int>
    {
        private List<Dictionary<char, List<int>>> _listOfPositions = new List<Dictionary<char, List<int>>>();
        public async Task<int> SolvePart1Async()
        {
            await ReadInput();
            return CountSumOfInstructions();
        }

        private int CountSumOfInstructions()
        {
            var sum = 0;
            foreach (var positions in _listOfPositions)
            {
                var instructionCount = positions.Count - 1;
                var notFound = true;
                while (notFound)
                {
                    notFound = false;
                    instructionCount++;
                    var allRemainders = new HashSet<int>();
                    var colorPosition = new Dictionary<int, char>();
                outer: foreach (var colorPositions in positions)
                    {
                        foreach (var position in colorPositions.Value)
                        {
                            if (allRemainders.Add(position % instructionCount))
                            {
                                colorPosition.Add(position % instructionCount, colorPositions.Key);
                            }
                            else
                            {
                                if (colorPosition[position % instructionCount] != colorPositions.Key)
                                {
                                    notFound = true;
                                    break outer;
                                }
                            }
                        }

                    }
                }
                sum += instructionCount == 0 ? 1 : instructionCount;
            }
            return sum;
        }

        public async Task<int> SolvePart2Async()
        {
            await ReadInput2();
            return CountSumOfInstructions();
        }

        private async Task ReadInput()
        {
            _listOfPositions.Clear();
            var input = await ReadFileUtils.ReadFileAsync(4);
            foreach (var line in input)
            {
                FillPositionsForLine(line);
            }
        }
        private async Task ReadInput2()
        {
            _listOfPositions.Clear();
            var input = await ReadFileUtils.ReadFileAsync(4);
            FillPositionsForLine(string.Concat(input));
        }

        private void FillPositionsForLine(string line)
        {
            var positions = new Dictionary<char, List<int>>();
            for (var i = 0; i < line.Length; i++)
            {
                {
                    var c = line[i];
                    if (c == '?')
                    {
                        continue;
                    }
                    if (positions.ContainsKey(c))
                    {
                        positions[c].Add(i);
                    }
                    else
                    {
                        positions[c] = new List<int>() { i };
                    }
                }
            }
            _listOfPositions.Add(positions);
        }
    }
}