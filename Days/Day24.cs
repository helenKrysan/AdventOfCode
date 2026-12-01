
using AdventOfCode2024.Utils;

namespace AdventOfCode2024.Days
{
    internal class Day24 : IDay<long>
    {
        private Dictionary<string, int> _values;
        private Dictionary<string, (string, string, string)> _valuesToCalc;
        public async Task<long> SolvePart1Async()
        {
            await ReadInput();
            while(_valuesToCalc.Count > 0)
            {
               ConvertValues(_valuesToCalc.First().Key);
            }
            var zvalues = _values.Where(x => x.Key.StartsWith("z")).OrderByDescending(x => x.Key).Select(x => x.Value).ToList();
            var currentBase = 1L;
            var result = 0L;   
            for(int i = zvalues.Count - 1; i >= 0; i--)
            {
                result += zvalues[i] * currentBase;
                currentBase *= 2;
            }
            return result;
        }

        private void ConvertValues(string key)
        {
            string op = _valuesToCalc[key].Item1;
            string firstValue = _valuesToCalc[key].Item2;
            string secondValue = _valuesToCalc[key].Item3;
            if (_valuesToCalc.Count == 0)
            {
                return;
            }
            if(_values.ContainsKey(firstValue) && _values.ContainsKey(secondValue))
            {
                switch(op)
                {
                    case "AND":
                        _values.Add(key, _values[firstValue] & _values[secondValue]);
                        break;
                    case "OR":
                        _values.Add(key, _values[firstValue] | _values[secondValue]);
                        break;
                    case "XOR":
                        _values.Add(key, _values[firstValue] ^ _values[secondValue]);
                        break;
                }
                _valuesToCalc.Remove(key);
            }
            if(!_values.ContainsKey(firstValue))
            {
                ConvertValues(firstValue);
            }
            if (!_values.ContainsKey(secondValue))
            {
                ConvertValues(secondValue);
            }
        }

        public async Task<long> SolvePart2Async()
        {
            await ReadInput();
            var xvalues = _values.Where(x => x.Key.StartsWith("x")).OrderByDescending(x => x.Key).Select(x => x.Value).ToList();
            var currentBase = 1L;
            var result = 0L;
            for (int i = xvalues.Count - 1; i >= 0; i--)
            {
                result += xvalues[i] * currentBase;
                currentBase *= 2;
            }
            Console.WriteLine($"X: {result}");
            var yvalues = _values.Where(x => x.Key.StartsWith("y")).OrderByDescending(x => x.Key).Select(x => x.Value).ToList();
            currentBase = 1L;
            result = 0L;
            for (int i = yvalues.Count - 1; i >= 0; i--)
            {
                result += yvalues[i] * currentBase;
                currentBase *= 2;
            }
            Console.WriteLine($"Y: {result}");
            return 0;
        }

        public async Task ReadInput()
        {
            var input = await ReadFileUtils.ReadFileAsync(24);
            _values = new Dictionary<string, int>();
            _valuesToCalc = new Dictionary<string, (string, string, string)>();
            var firstSection = true;
            foreach (var line in input)
            {
                if(line.Trim() == "")
                {
                    firstSection = false;
                    continue;
                }
                if(firstSection)
                {
                    var splitted = line.Split(":");
                    _values.Add(splitted[0].Trim(), byte.Parse(splitted[1].Trim()));
                }
                else
                {
                    var splitted = line.Split("->");
                    var values = splitted[0].Split(" ");
                    _valuesToCalc.Add(splitted[1].Trim(), (values[1].Trim(), values[0].Trim(), values[2].Trim()));
                }
            }
        }
    }
}
