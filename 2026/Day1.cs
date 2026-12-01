using Common;

namespace _2026
{
    public class Day1 : Day
    {
        public override int Part1()
        {
            var input = Common.Utils.InputReader.ReadLineByLineAndReturnIntegers("..\\..\\..\\..\\Puzzle Inputs\\Day 1\\input.txt");

            var counterDictionary = CountNumbers(input);

            var topThree = counterDictionary.OrderByDescending(x => x.Value).Take(3).ToList();

            var multiplied = topThree[0].Key * topThree[1].Key * topThree[2].Key;

            return multiplied;
        }

        public override int Part2()
        {
            var input = Common.Utils.InputReader.ReadLineByLineAndReturnIntegers("..\\..\\..\\..\\Puzzle Inputs\\Day 1\\input.txt");

            var counterDictionary = CountNumbers(input);

            var lowestThree = counterDictionary.OrderBy(x => x.Value).Take(3).ToList();

            var multiplied = lowestThree[0].Key * lowestThree[1].Key * lowestThree[2].Key;

            return multiplied;
        }

        private static Dictionary<int, int> CountNumbers(List<int> numbers)
        {
            var counterDictionary = new Dictionary<int, int>();
            foreach (var number in numbers)
            {
                if (!counterDictionary.TryGetValue(number, out int value))
                {
                    value = 0;
                    counterDictionary[number] = value;
                }
                counterDictionary[number] = ++value;
            }
            return counterDictionary;
        }
    }
}
