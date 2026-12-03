namespace AdventOfCode2026.Days
{
    internal class Day3 : IDay<int>
    {
        public List<List<char>> _map = [];
        public async Task<int> SolvePart1Async()
        {
            await ReadInput();
            var count = 0;
            for (int i = 0; i < _map.Count - 1; i++)
            {
                for (int j = 0; j < _map[i].Count - 1; j++)
                {
                    if (_map[i][j] == '#')
                    {
                        for (int k = j + 1; k < _map[i].Count; k++)
                        {
                            if (_map[i][k] == '#')
                            {
                                if (i + (k - j) < _map.Count)
                                {
                                    if (_map[i + (k - j)][j] == '#' && _map[i + (k - j)][k] == '#')
                                    {
                                        count++;
                                    }
                                }

                            }
                        }
                    }
                }
            }
            return count;
        }
        public async Task<int> SolvePart2Async()
        {
            var count = 0;
            for (int i = 0; i < _map.Count - 1; i++)
            {
                for (int j = 0; j < _map[i].Count - 1; j++)
                {
                    if (_map[i][j] == '#')
                    {
                        for (int k = j + 1; k < _map[i].Count; k++)
                        {
                            for (int m = i; m < _map.Count; m++)
                            {
                                if (_map[m][k] == '#')
                                {
                                    if (i + (k - j) < _map.Count && j - (m - i) >= 0 && m + (k - j) < _map.Count && k - (m-i) >= 0)
                                    {
                                        if (_map[i + (k - j)][j - (m-i)] == '#' && _map[m + (k - j)][k - (m-i)] == '#')
                                        {
                                            count++;
                                        }
                                    }

                                }
                            }
                        }
                    }
                }
            }
            return count;
        }

        private async Task ReadInput()
        {
            _map.Clear();
            var input = await ReadFileUtils.ReadFileAsync(3);
            foreach (var line in input)
            {
                var lineMap = new List<char>();
                foreach (var c in line)
                {
                    lineMap.Add(c);
                }
                _map.Add(lineMap);
            }
        }
    }
}