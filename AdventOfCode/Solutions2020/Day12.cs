namespace AdventOfCode.Solutions2020;

public class Day12 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input.Strings, true);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input.Strings, false);
    }

    private static long GeneralSolution(List<string> lines, bool isSecondSolution = false)
    {
        return isSecondSolution ? 42 : lines.Count;
    }
}
