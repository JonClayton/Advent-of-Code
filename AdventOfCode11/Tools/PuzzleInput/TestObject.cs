namespace AdventOfCode11.Tools;

public class TestObject
{
    public string Input { get; init; }
    private string Expected { get; init; }
    private long ExpectedLong { get; init; }
    public void TestSolution(Func<string, long> solution, int part, int i)
    {
        var result = solution(Input);
        if (result == ExpectedLong) return;
        throw new AdventTestException(part, i, Input, $"{ExpectedLong}",  $"{result}");
    }
    
    public void TestSolution(Func<string, string> solution, int part, int i)
    {
        var result = solution(Input);
        if (result.Equals(Expected)) return;
        throw new AdventTestException(part, i, Input, Expected,  $"{result}");
    }
    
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
}