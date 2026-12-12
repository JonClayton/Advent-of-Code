using AdventOfCode11.Tools;
using AdventOfCode11.Tools.Extensions;

namespace AdventOfCode11.Solutions2015;

public class Day02 : Solution
{
    protected override long FirstSolution(string input)
    {
        return GeneralSolution(input, nums =>
        {
            var sides = new List<int> { nums[0] * nums[1], nums[0] * nums[2], nums[1] * nums[2] };
            return 2 * sides.Sum() + sides.Min();
        });
    }

    protected override long SecondSolution(string input)
    {
        return GeneralSolution(input, nums => nums.Product() + 2 * (nums.Sum() - nums.Max()));
    }

    private static long GeneralSolution(string input, Func<List<int>, long> selector)
    {
        return input.ToIntegerLists.Select(selector).Sum();
    }
}