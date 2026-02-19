namespace AdventOfCode.Solutions2015;

public class Day02 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input, nums =>
        {
            var sides = new List<int> { nums[0] * nums[1], nums[0] * nums[2], nums[1] * nums[2] };
            return 2 * sides.Sum() + sides.Min();
        });
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, nums => nums.Product() + 2 * (nums.Sum() - nums.Max()));
    }

    private static long? GeneralSolution(InputObject input, Func<List<int>, long> selector)
    {
        return input.IntegerLists.Select(selector).Sum();
    }
}