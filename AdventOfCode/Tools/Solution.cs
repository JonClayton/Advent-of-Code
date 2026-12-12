using System.Diagnostics;

namespace AdventOfCode.Tools;

public abstract partial class  Solution<TType>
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
        // // skip if requested
        // if (skip)
        // {
        //     Utilities.ConsoleInColor("Skipping this puzzle", ConsoleColor.Yellow);
        //     return;
        // }
        //
        // // run tests for part 1 and stop if they fail
        // var testInputList =  (string.IsNullOrEmpty(_inputs.TestInput)
        //     ? _inputs.Test1Inputs.Select(input => input.Split("\n").ToList()).ToList()
        //     : [_inputs.TestInput.Split("\n").ToList()]).Select(input => new InputObject(input)).ToList();
        // var expectedList = _inputs.Test1Result is not null ? [_inputs.Test1Result] : _inputs.Test1Results;
        // var (success, result, iteration) = RunTest(true, testInputList, expectedList);
        // if (!success)
        // {
        //     ReportFailedTest(true, result, expectedList[iteration], iteration);
        //     return;
        // }
        //
        // // run tests for part two and hold result
        // AreInputsNew = false;
        // if (string.IsNullOrEmpty(_inputs.TestInput))
        // {
        //     testInputList = _inputs.Test2Inputs.Select(input => input.Split("\n").ToList()).Select(input => new InputObject(input)).ToList();
        //     AreInputsNew = true;
        // }
        //
        // expectedList = _inputs.Test2Result is not null ? [_inputs.Test2Result] : _inputs.Test2Results;
        // (success, result, iteration) = RunTest(false, testInputList, expectedList);
        //
        // // get result for part 1
        // AreInputsNew = true;
        // var (result1, time1) = RunSolution(true, _inputs.InputObject);
        //
        // // if part 2 tests failed, explain, provide part 1 result and return 
        // if (!success)
        // {
        //     Utilities.ConsoleInColor($"Solution Day{_solutionDay} part 1: {result1} ({time1}ms)", ConsoleColor.Yellow);
        //     ReportFailedTest(false, result, expectedList[iteration], iteration);
        //     return;
        // }
        //
        // // get result for part 2 and provide both results
        // var (result2, time2) = RunSolution(false, _inputs.InputObject);
        // AreInputsNew = false;
        // Utilities.ConsoleInColor(
        //     $"Day{_solutionDay} solved in {time1+time2}ms: part 1 = {result1} ({time1}ms), part 2 = {result2} ({time2}ms)",
        //     ConsoleColor.DarkGreen);
    }

    private (TType result, long time) RunSolution(bool isPart1, InputObject input)
    {
        Func<InputObject, TType> solution = isPart1 ? FirstSolution : SecondSolution;
        ResetSolution();
        _stopWatch.Restart();
        var result = solution(input);
        _stopWatch.Stop();
        return (result, _stopWatch.ElapsedMilliseconds);
    }

    private (bool success, TType result, int iteration) RunTest(bool isPart1, List<InputObject> inputList, List<TType> expectedList)
    {
        Func<InputObject, TType> solution = isPart1 ? FirstSolution : SecondSolution;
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

    protected abstract TType FirstSolution(InputObject input);
    protected abstract TType SecondSolution(InputObject input);
    
    protected virtual void ResetSolution()
    {
    }

    [GeneratedRegex(@"^AdventOfCode.Solutions\d{4}.Day\d{2}$")]
    private static partial Regex FullNameRegex();
    
    private (string, Inputs<TType>) ReadInputFile()
    {
        var fullName = GetType().FullName;
        if (!FullNameRegex().IsMatch(fullName ?? throw new InvalidOperationException()))
            throw new ArgumentException("Invalid solution class name, must be \"AdventOfCode.Solutions####.Day##\"");
        var day= fullName[^2..];
        var year = fullName.Split('.')[^2][^4..];
        var path = $"../../../../inputs/{year}/{day}.json";
        return (day, Inputs<TType>.GetInstance(path)); 
    }
    
    private void ReportFailedTest(bool isPart1, TType result, TType expectedResult, int iteration)
    {
        Utilities.ConsoleInColor(
            $"Test for Day{_solutionDay} part {(isPart1 ? 1 : 2)}: failed with actual={result} and expected={expectedResult}{(iteration > 0 ? $" on example #{iteration + 1}" : string.Empty)}",
            ConsoleColor.Red);
    }
}