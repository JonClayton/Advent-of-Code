using System.Text.Json;

namespace AdventOfCode11.Tools.PuzzleInput;

public class PuzzleObject
{
    public string PuzzleInput { get; init; } = string.Empty;
    
    public Type ExpectedType { get; set; } = typeof(long);
    public string SolutionDay { get; set; } = string.Empty;
    public List<List<TestObject>> TestObjects { get; init; } = [];
    
    public PuzzleObject (string path)
    {
        try
        {
            var puzzleJson = JsonSerializer.Deserialize<PuzzleJsonLong>(File.ReadAllText(path));
            TestObjects.Add([
                .. puzzleJson.Test1Inputs.Select((input, index) =>
                    new TestObject(input, puzzleJson.Test1Results[index]))
            ]);
            TestObjects.Add([
                .. puzzleJson.Test2Inputs.Select((input, index) =>
                    new TestObject(input, puzzleJson.Test2Results[index]))
            ]);
            PuzzleInput = puzzleJson.PuzzleInput;
            return;
        }
        catch (JsonException)
        {
            var puzzleJson = JsonSerializer.Deserialize<PuzzleJsonString>(File.ReadAllText(path));
            TestObjects.Add([
                .. puzzleJson.Test1Inputs.Select((input, index) =>
                    new TestObject(input, puzzleJson.Test1Results[index]))
            ]);
            TestObjects.Add([
                .. puzzleJson.Test2Inputs.Select((input, index) =>
                    new TestObject(input, puzzleJson.Test2Results[index]))
            ]);
            PuzzleInput = puzzleJson.PuzzleInput;
            ExpectedType = typeof(string);
            return;
        }
        
        catch (FileNotFoundException)
        {
            Utilities.ConsoleInColor($"File '{path.Split("/").Last()}' not found in inputs directory",
                ConsoleColor.Red);
            throw new ArgumentException($"Input file not found at {path}");
        }
        
        
    }
}