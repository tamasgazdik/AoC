using _2026;
using Common.Utils;

namespace AoC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var day = DayFactory.GetDay<Day2>();

            var part1Result = day.Part1();
            Console.WriteLine("Solution for part 1 is: {0}", part1Result);

            var part2Result = day.Part2();
            Console.WriteLine("Solution for part 2 is: {0}", part2Result);
        }
    }
}
