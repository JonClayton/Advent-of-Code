using System.Text.Json.Serialization;

namespace AdventOfCode11.Tools.PuzzleInput;

public class PuzzleJson
{
    [JsonPropertyName("puzzle_input")]
    [JsonInclude]
    public string PuzzleInput { get; init; } = string.Empty;

    [JsonPropertyName("test_1_inputs")]
    [JsonInclude]
    public List<string> Test1Inputs { get; init; } = [];

    [JsonPropertyName("test_2_inputs")]
    [JsonInclude]
    public List<string> Test2Inputs { get; init; } = [];
}