namespace AdventOfCode.Solutions2015;

public partial class Day08 : Solution<long?>
{
    [GeneratedRegex(@"\\x(\d|[a-f]){2}")]
    private static partial Regex AsciiRegex();

    [GeneratedRegex(@"""|\\")]
    private static partial Regex EncodingRegex();

    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input, true);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, false);
    }
    
    private static long GeneralSolution(InputObject input, bool isFirstSolution)
    {
        return isFirstSolution
            ? input.Strings.Select(DecodeCountDelta).Sum()
            : input.Strings.Select(EncodeCountDelta).Sum();
    }
    
    private static long DecodeCountDelta(string line)
    {
        return line.Length - AsciiRegex()
            .Replace(line[1..^1].Replace(@"\""", @"""").Replace(@"\\", @"\"), "Z").RemoveWhitespace().Length;
    }

    private static long EncodeCountDelta(string line)
    {
        return EncodingRegex().Count(line) + 2;
    }
}