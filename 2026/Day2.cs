using Common;

namespace _2026
{
    public class Day2 : Day
    {
        private static char[] colors = ['r', 'o', 'y', 'g', 'b', 'v'];

        public override int Part1()
        {
            var input = Common.Utils.InputReader.ReadCharsFromFile("..\\..\\..\\..\\Puzzle Inputs\\Day 2\\input.txt");

            var totalDestination = 0;

            char currentColor = 'r';
            char destinationColor;

            for (var i = 0; i < input.Count; i++)
            {
                destinationColor = input[i];
                totalDestination += GetDistanceFromColor(currentColor, destinationColor);
                currentColor = input[i];
            }

            return totalDestination;
        }

        public override int Part2()
        {
            var input = Common.Utils.InputReader.ReadCharsFromFile("..\\..\\..\\..\\Puzzle Inputs\\Day 2\\input.txt");
            
            var colorDictionary = new Dictionary<char, int>();
            foreach (var color in input)
            {
                if (!colorDictionary.TryGetValue(color, out _))
                {
                    colorDictionary.Add(color, 1);
                }
                else
                {
                    colorDictionary[color] = colorDictionary[color] + 1;
                }
            }

            var totalDestination = 0;
            char currentColor = 'r';
            char destinationColor;

            // add 'r' characters first as they are 6 units away from initial 'r'
            if (input.Contains('r'))
            {
                totalDestination += colorDictionary['r'] * 6; 
            }

            for (var i = colors.Length - 1; i > 0; i--)
            {
                destinationColor = colors[i];
                if (input.Contains(destinationColor))
                {
                    totalDestination += GetDistanceFromColor(currentColor, destinationColor);
                    totalDestination += (colorDictionary[destinationColor] - 1) * 6;
                    currentColor = destinationColor;
                }
            }

            return totalDestination;
        }

        private static int GetDistanceFromColor(char currentColor, char destinationColor)
        {
            var indexOfCurrentColor = GetIndexOfElement(currentColor);
            var indexOfDestinationColor = GetIndexOfElement(destinationColor);

            if (indexOfCurrentColor == indexOfDestinationColor)
            {
                return 6;
            }

            if (indexOfDestinationColor > indexOfCurrentColor)
            {
                return indexOfDestinationColor - indexOfCurrentColor;
            }

            return 6 - Math.Abs(indexOfDestinationColor - indexOfCurrentColor);
        }

        private static int GetIndexOfElement(char color)
        {
            for (int i = 0; i < colors.Length; i++)
            {
                if (colors[i] == color)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
