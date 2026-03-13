namespace AdventOfCode.Solutions2015;

public class Day04 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input,5);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, 6);
    }

    private static long GeneralSolution(InputObject input, int zerosCount)
    {
        var result = 0;
        while (!Utilities.StartsWithZeros(Utilities.UseBrokenHashAlgorithm(input.FirstString, result), zerosCount)) result++;
        return result;
    }
}

// Day04 solved in 222ms: part 1 = 254575 (54ms), part 2 = 1038736 (168ms)
