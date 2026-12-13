namespace AdventOfCode11.Solutions2015;

public class Day25 : Solution
{
    protected override long FirstSolution(string input)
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

    protected override long SecondSolution(string input)
    {
        return 42;
    }
}