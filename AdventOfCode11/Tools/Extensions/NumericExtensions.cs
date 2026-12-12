namespace AdventOfCode11.Tools.Extensions;

public static class NumericExtensions
{
    public static int Product(this IEnumerable<int> nums)
    {
        return nums.Aggregate(1, (i, i1) => i * i1);
    }
    
    extension(int)
    {
        /// <summary>Converts the string representation of a number in invariant culture to its 32-bit signed integer equivalent.</summary>
        /// <param name="s">A string containing a number to convert.</param>
        /// <returns>A 32-bit signed integer equivalent to the number specified in s.</returns>
        public static int Read(string s)
        {
            return int.Parse(s, CultureInfo.InvariantCulture);
        }
    }
}