namespace AdventOfCode.Solutions2018;

public class Day18 : Solution<long?>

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
