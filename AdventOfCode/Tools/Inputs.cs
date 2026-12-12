using System.Text.Json;
using System.Text.Json.Serialization;

namespace AdventOfCode.Tools;

public class Inputs<TType>
{
    public static Inputs<TType> GetInstance(string path)
    {
        try
        {
            var inputs = JsonSerializer.Deserialize<Inputs<TType>>(File.ReadAllText(path));
            if (inputs.Test1Result is null && inputs.Test1Results is null)
                throw new ArgumentException("test_1_result and test_1_results cannot both be null");
            if (inputs.Test2Result is null && inputs.Test2Results is null)
                throw new ArgumentException("test_2_result and test_2_results cannot both be null");
            if (string.IsNullOrEmpty(inputs.TestInput)
                && ((inputs.Test1Inputs.Count == 0 && string.IsNullOrEmpty(inputs.Test1Input))
                    || (inputs.Test2Inputs.Count == 0 && string.IsNullOrEmpty(inputs.Test2Input))))
                throw new ArgumentException("test input must be present");
            return inputs;
        }
        catch (DirectoryNotFoundException)
        {
            Utilities.ConsoleInColor($"Directory not found in inputs directory", ConsoleColor.Red);
        }
        catch (FileNotFoundException)
        {
            Utilities.ConsoleInColor($"File '{path.Split("/").Last()}' not found in inputs directory",
                ConsoleColor.Red);
        }
        throw new ArgumentException("Input file not found");
    }
    
    public InputObject InputObject => new(PuzzleInput.Split("\n"));
    
    public List<(InputObject, TType)> TestParameters(bool isSecondTest = false)
    {
        var inputs = GetTestInputs(isSecondTest);
        var expectedResults = GetTestResults(isSecondTest);
        if (inputs.Count != expectedResults.Count || expectedResults.Count == 0)
            throw new ArgumentException("Defective json object for puzzle");
        return expectedResults.Select((expected, i) => (new InputObject(inputs[i].Split("\n")), expected)).ToList();
    }

    private List<string> GetTestInputs(bool isSecondTest = false)
    {
        if (!TestInput.IsWhiteSpace()) return [TestInput];
        if (TestInputs.Count > 0) return TestInputs;
        if (isSecondTest) return Test2Input.IsWhiteSpace() ? [Test2Input] : Test2Inputs;
        return Test1Input.IsWhiteSpace() ? [Test1Input] : Test1Inputs;
    }

    private List<TType> GetTestResults(bool isSecondTest = false)
    {
        if (isSecondTest) return Test2Result is not null ? [Test2Result] : Test2Results;
        return Test1Result is not null ? [Test1Result] : Test1Results;
    }

    [JsonPropertyName("puzzle_input"), JsonInclude]
    private string PuzzleInput { get; init; } = string.Empty;

    [JsonPropertyName("test_input"), JsonInclude]
    private string TestInput { get; init; } = string.Empty;
    
    [JsonPropertyName("test_inputs"), JsonInclude]
    private List<string> TestInputs { get; init; } = [];

    [JsonPropertyName("test_1_input"), JsonInclude]
    private string Test1Input { get; init; } = string.Empty;

    [JsonPropertyName("test_1_inputs"), JsonInclude]
    private List<string> Test1Inputs { get; init; } = [];

    [JsonPropertyName("test_2_input"), JsonInclude]
    private string Test2Input { get; init; } = string.Empty;

    [JsonPropertyName("test_2_inputs"), JsonInclude]
    private List<string> Test2Inputs { get; init; } = [];

    [JsonPropertyName("test_1_result"), JsonInclude]
    private TType? Test1Result { get; init; }

    [JsonPropertyName("test_1_results"), JsonInclude]
    private List<TType> Test1Results { get; init; } = [];

    [JsonPropertyName("test_2_result"), JsonInclude]
    private TType? Test2Result { get; init; }

    [JsonPropertyName("test_2_results"), JsonInclude]
    private List<TType> Test2Results { get; init; } = [];
}