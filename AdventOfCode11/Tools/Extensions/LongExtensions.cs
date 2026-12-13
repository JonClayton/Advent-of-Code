namespace AdventOfCode11.Tools.Extensions;

public static class LongExtensions
{
    public static long Product(this IEnumerable<int> nums)
    {
        return nums.Aggregate((acc, next) => acc * next);
    }

    extension(long)
    {
        /// <summary>Converts the string representation of a number in invariant culture to its 32-bit signed integer equivalent.</summary>
        /// <param name="s">A string containing a number to convert.</param>
        /// <returns>A long></returns>
        public static long Read(string s)
        {
            return long.Parse(s, CultureInfo.InvariantCulture);
        }
    }
}