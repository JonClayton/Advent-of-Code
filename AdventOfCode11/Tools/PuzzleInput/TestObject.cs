namespace AdventOfCode11.Tools.PuzzleInput;

public class TestObject
{
    public TestObject(string input, long expected)
    {
        Input = input;
        ExpectedLong = expected;
        Expected = string.Empty;
    }

    public TestObject(string input, string expected)
    {
        Input = input;
        Expected = expected;
    }

    public string Input { get; init; }
    private string Expected { get; }
    private long ExpectedLong { get; }

    public void TestSolution(Func<string, long> solution, int part, int i)
    {
        var result = solution(Input);
        if (result == ExpectedLong) return;
        throw new AdventTestException(part, i, Input, $"{ExpectedLong}", $"{result}");
    }

    public void TestSolution(Func<string, string> solution, int part, int i)
    {
        var result = solution(Input);
        if (result.Equals(string.IsNullOrWhiteSpace(Expected) ? $"{ExpectedLong}" : Expected,
                StringComparison.Ordinal)) return;
        throw new AdventTestException(part, i, Input, Expected, $"{result}");
    }
}