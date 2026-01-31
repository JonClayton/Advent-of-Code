using System.Diagnostics;
using System.Text.Json;

namespace AdventOfCode.Tools;

public abstract partial class Solution<TType>
{
    protected bool AreInputsNew = true;
    private readonly Inputs<TType> _inputs;
    private readonly string _solutionDay;
    private readonly Stopwatch _stopWatch = new();

protected Solution()
    {
        (_solutionDay, _inputs) = ReadInputFile();
    }

    public void Run(bool skip = false)
    {
        if (skip)
        {
            ConsoleInColor("Skipping this puzzle", ConsoleColor.Yellow);
            return;
        }
        
        var testInputList =  string.IsNullOrEmpty(_inputs.TestInput)
            ? _inputs.Test1Inputs.Select(input => input.Split("\n").ToList()).ToList()
            : [_inputs.TestInput.Split("\n").ToList()];
        var expectedList = _inputs.Test1Result is not null ? [_inputs.Test1Result] : _inputs.Test1Results;
        var (success, result, iteration) = RunTest(true, testInputList, expectedList);
        if (!success)
        {
            ReportFailedTest(true, result, expectedList[iteration], iteration);
            return;
        }

        AreInputsNew = false;
        if (string.IsNullOrEmpty(_inputs.TestInput))
        {
            testInputList = _inputs.Test2Inputs.Select(input => input.Split("\n").ToList()).ToList();
            AreInputsNew = true;
        }

        expectedList = _inputs.Test2Result is not null ? [_inputs.Test2Result] : _inputs.Test2Results;
        (success, result, iteration) = RunTest(false, testInputList, expectedList);
        if (!success)
        {
            ReportFailedTest(false, result, expectedList[iteration], iteration);
        }
        
        var input = _inputs.PuzzleInput.Split("\n").ToList();
        AreInputsNew = true;
        var (result1, time1) = RunSolution(true, input);

        if (!success)
        {
            ConsoleInColor($"Solution Day{_solutionDay} part 1: {result1} ({time1}ms)", ConsoleColor.Yellow);
            return;
        }
        
        var (result2, time2) = RunSolution(false, input);
        AreInputsNew = false;
        ConsoleInColor(
            $"Day{_solutionDay} solved in {time1+time2}ms: part 1 = {result1} ({time1}ms), part 2 = {result2} ({time2}ms)",
            ConsoleColor.DarkGreen);
    }

    private (TType result, long time) RunSolution(bool isPart1, List<string> input)
    {
        Func<List<string>, TType> solution = isPart1 ? FirstSolution : SecondSolution;
        ResetSolution();
        _stopWatch.Restart();
        var result = solution(input);
        _stopWatch.Stop();
        return (result, _stopWatch.ElapsedMilliseconds);
    }

    private (bool success, TType result, int iteration) RunTest(bool isPart1, List<List<string>> inputList, List<TType> expectedList)
    {
        Func<List<string>, TType> solution = isPart1 ? FirstSolution : SecondSolution;
        for (var i = 0; i < inputList.Count; i++)
        {
            ResetSolution();
            var result = solution(inputList[i]);
            var expected = expectedList[i];
            if (result != null && result.Equals(expected)) continue;
            return (false, result, i);
        }
        return (true, expectedList.Last(), 0);
    }

    protected abstract TType FirstSolution(List<string> lines);
    protected abstract TType SecondSolution(List<string> lines);
    
    protected virtual void ResetSolution()
    {
    }

    private static void ConsoleInColor(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    [GeneratedRegex(@"^AdventOfCode.Solutions\d{4}.Day\d{2}$")]
    private static partial Regex FullNameRegex();
    
    private (string, Inputs<TType>) ReadInputFile()
    {
        var inputs = new Inputs<TType>();
        var fullName = GetType().FullName;
        if (!FullNameRegex().IsMatch(fullName ?? throw new InvalidOperationException()))
            throw new ArgumentException("Invalid solution class name, must be \"AdventOfCode.Solutions####.Day##\"");
        var day= fullName[^2..];
        var year = fullName.Split('.')[^2][^4..];

        try
        {
            var path = $"../../../../inputs/{year}/{day}.json";
            inputs = JsonSerializer.Deserialize<Inputs<TType>>(File.ReadAllText(path)) ?? inputs;
            inputs.Day = int.Read(day);
            if (inputs.Test1Result is null && inputs.Test1Results is null)
                throw new ArgumentException("test_1_result and test_1_results cannot both be null");
            if (inputs.Test2Result is null && inputs.Test2Results is null)
                throw new ArgumentException("test_2_result and test_2_results cannot both be null");
            if (string.IsNullOrEmpty(inputs.TestInput)
                && ((inputs.Test1Inputs.Count == 0 && string.IsNullOrEmpty(inputs.Test1Input))
                    || (inputs.Test2Inputs.Count == 0 && string.IsNullOrEmpty(inputs.Test2Input))))
                throw new ArgumentException("test input must be present");
        }
        catch (DirectoryNotFoundException)
        {
            ConsoleInColor($"Directory {year} not found in inputs directory", ConsoleColor.Red);
        }
        catch (FileNotFoundException)
        {
            ConsoleInColor($"File '{day}.json' not found in inputs directory",
                ConsoleColor.Red);
        }
        return (day, inputs);
    }
    
    private void ReportFailedTest(bool isPart1, TType result, TType expectedResult, int iteration)
    {
        ConsoleInColor(
            $"Test for Day{_solutionDay} part {(isPart1 ? 1 : 2)}: failed with actual={result} and expected={expectedResult}{(iteration > 0 ? $" on example #{iteration + 1}" : string.Empty)}",
            ConsoleColor.Red);
    }

    protected static List<List<string>> Separate(List<string> input)
    {
        return [input[..input.FindIndex(string.IsNullOrEmpty)], input[(input.FindIndex(string.IsNullOrEmpty) + 1)..]];
    }

    // protected static List<int> ConvertToIntegerList(IEnumerable<string> strings) =>  strings.Select(int.Parse).ToList();
    //
    // protected static IEnumerable<List<int>> ConvertToIntegerLists(IEnumerable<string> strings, string separator = ",")
    // {
    //     var chunkedIntegers = new List<List<int>> { new() };
    //     foreach (var str in strings)
    //     {
    //         if (string.IsNullOrEmpty(str)) chunkedIntegers.Add([]);
    //         else
    //         {
    //             if (int.TryParse(str, out var value)) chunkedIntegers[^1].Add(value);
    //             else chunkedIntegers.Add(str.Split(separator).Select(int.Parse).ToList());
    //         }
    //     }
    //     if (chunkedIntegers.First().Count == 0) chunkedIntegers.RemoveAt(0);
    //     return chunkedIntegers;
    // }
}