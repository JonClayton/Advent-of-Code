using System.Text.Json.Serialization;

namespace AdventOfCode11.Tools.PuzzleInput;

public class PuzzleJsonString : PuzzleJson
{
    [JsonPropertyName("test_1_results")]
    [JsonInclude]
    public List<string> Test1Results { get; init; } = [];

    [JsonPropertyName("test_2_results")]
    [JsonInclude]
    public List<string> Test2Results { get; init; } = [];
}