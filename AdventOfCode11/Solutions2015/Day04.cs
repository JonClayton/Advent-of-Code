namespace AdventOfCode11.Solutions2015;

public class Day04 : Solution
{
    protected override long FirstSolution(string input)
    {
        return GeneralSolution(input, 5);
    }

    protected override long SecondSolution(string input)
    {
        return GeneralSolution(input, 6);
    }

    private static long GeneralSolution(string input, int zerosCount)
    {
        long result = 0;
        while (!Utilities.StartsWithZeros(Utilities.UseBrokenHashAlgorithm(input, result), zerosCount)) result++;
        return result;
    }
}

// Day04 solved in 222ms: part 1 = 254575 (54ms), part 2 = 1038736 (168ms)
