namespace AdventOfCode.Solutions2015;

public class Day25 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return 42;
    }

    private static long GeneralSolution(InputObject input, bool isSecondSolution = false)
    {
        var row = input.Integers[0];
        var column = input.Integers[1];
        var end = column + row;
        var place = end * (end - 1) / 2 - row + 1;
        long result = 20151125;
        while (place > 1)
        {
            result = result * 252533 % 33554393;
            place--;
        }
        return result;
    }
}