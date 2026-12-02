using AdventOfCodeUtils.Utils;

namespace AdventOfCode2026.Days
{
    internal class Day2 : IDay<int>
    {
        private List<char> _waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
        private List<char> _waypointsOrder = ['r', 'v', 'b', 'g', 'y', 'o'];
        private List<char> _path = [];
        public async Task<int> SolvePart1Async()
        {
            await ReadInput();
            var distance = 0;
            var currentPosition = 'r';
            foreach (var p in _path)
            {
                distance += GetDistance(currentPosition, p);
                currentPosition = p;
            }
            return distance;
        }
        private int GetDistance(char from, char to)
        {
            var distance = _waypoints.IndexOf(to) - _waypoints.IndexOf(from);
            if(distance <= 0)
            {
                distance = 6 + distance;
            }
            return distance;
        }
        public async Task<int> SolvePart2Async()
        {
            await ReadInput();
            Dictionary<char, int> pathCount = new Dictionary<char, int>();
            
            var distance = 0;
            foreach (var p in _path)
            {
                if(pathCount.ContainsKey(p))
                {
                    pathCount[p]++;
                }
                else
                {
                    pathCount.Add(p, 1);
                }
            }

            var currentp = 'r';
            foreach (var w in _waypointsOrder)
            {
                if(pathCount.ContainsKey(w))
                {
                    distance += GetDistance(currentp, w) + (pathCount[w] - 1) * 6;
                    currentp = w;
                }
            }

            return distance;
        }

        private async Task ReadInput()
        {
            _path = [];
            var input = await ReadFileUtils.ReadFileAsync(2);
            foreach (var c in input[0])
            {
                _path.Add(c);
            }
        }
    }
}