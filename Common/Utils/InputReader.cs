namespace Common.Utils
{
    public static class InputReader
    {
        public static List<int> ReadLineByLineAndReturnIntegers(string filePath)
        {
            var list = new List<int>();

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                list.Add(int.Parse(line));
            }

            return list;
        }
    }
}
