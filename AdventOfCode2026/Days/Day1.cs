using AdventOfCodeUtils.Utils;

namespace AdventOfCode2026.Days
{
    internal class Day1 : IDay<int>
    {
        private List<int> _ids = [];
        public async Task<int> SolvePart1Async()
        {
            await ReadInput();
            var idsCount = new Dictionary<int, int>();
            foreach (var id in _ids)
            {
                if(idsCount.ContainsKey(id))
                {
                    idsCount[id]++;
                }
                else
                {
                    idsCount.Add(id, 1);
                }
            }
            var sorted = idsCount.OrderByDescending(id => id.Value).ToList();
            return sorted[0].Key * sorted[1].Key * sorted[2].Key;
        }

        public async Task<int> SolvePart2Async()
        {
            await ReadInput();
            var idsCount = new Dictionary<int, int>();
            foreach (var id in _ids)
            {
                if (idsCount.ContainsKey(id))
                {
                    idsCount[id]++;
                }
                else
                {
                    idsCount.Add(id, 1);
                }
            }
            var sorted = idsCount.OrderByDescending(id => id.Value).ToList();
            sorted.Reverse();
            return sorted[0].Key * sorted[1].Key * sorted[2].Key;
        }

        private async Task ReadInput()
        {
            var input = await ReadFileUtils.ReadFileAsync(1);
            foreach (var id in input)
            {
                _ids.Add(int.Parse(id));
            }

        }
    }
}