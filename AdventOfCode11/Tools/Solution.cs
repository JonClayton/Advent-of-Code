using System.Diagnostics;
using AdventOfCode11.Tools.PuzzleInput;

namespace AdventOfCode11.Tools;

public abstract partial class Solution
{
    private readonly Stopwatch _stopwatch = new();

    protected Solution()
    {
        PuzzleObject = ReadInputFile();
    }

    private PuzzleObject PuzzleObject { get; }

    public void Run(bool skip)
    {
        if (skip)
        {
            Console.WriteLine("skipping ...");
            return;
        }

        Run();
    }

    public void Run()
    {
        TestSolutionString(FirstStringSolution, 1);
        TestSolutionString(SecondStringSolution, 2);
        Console.WriteLine($"Time: {_stopwatch.ElapsedMilliseconds} ms");
    }

    [GeneratedRegex(@"^AdventOfCode11.Solutions\S{4}.Day\d{2}$")]
    private static partial Regex FullNameRegex();

    private PuzzleObject ReadInputFile()
    {
        var fullName = GetType().FullName;
        if (!FullNameRegex().IsMatch(fullName ?? throw new InvalidOperationException()))
            throw new ArgumentException(
                $"Invalid solution class name: {fullName}, must be \"AdventOfCode11.Solutions####.Day##\"");
        var day = fullName[^2..];
        Console.Write("{0,-8}", $"Day {day}:");
        var puzzleObject = new PuzzleObject($"../../../../inputs/{fullName.Split('.')[^2][^4..]}/{day}.json")
            { SolutionDay = day };
        return puzzleObject;
    }

    private void TestSolutionString(Func<string, string> solution, int part)
    {
        var testObjects = PuzzleObject.TestObjects[part - 1];
        for (var i = 0; i < testObjects.Count; i++) testObjects[i].TestSolution(solution, part, i);
        solution(PuzzleObject.PuzzleInput);
        _stopwatch.Start();
        solution(PuzzleObject.PuzzleInput);
        _stopwatch.Stop();
        Console.Write("{0,-40}", $"Part {part}: {solution(PuzzleObject.PuzzleInput)}");
    }

    protected virtual string FirstStringSolution(string input)
    {
        return $"{FirstSolution(input)}";
    }

    protected virtual long FirstSolution(string input)
    {
        return 42;
    }

    protected virtual string SecondStringSolution(string input)
    {
        return $"{SecondSolution(input)}";
    }

    protected virtual long SecondSolution(string input)
    {
        return 42;
    }
}