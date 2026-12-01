namespace Common.Utils
{
    public static class DayFactory
    {
        public static Day GetDay<T>() where T : Day, new()
        {
            return new T() as Day;
        }
    }
}
