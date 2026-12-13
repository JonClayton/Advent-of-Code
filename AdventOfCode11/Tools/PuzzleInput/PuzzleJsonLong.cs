using System.Text.Json.Serialization;

namespace AdventOfCode11.Tools.PuzzleInput;

public class PuzzleJsonLong : PuzzleJson
{
    [JsonPropertyName("test_1_results")]
    [JsonInclude]
    public List<long> Test1Results { get; init; } = [];

    [JsonPropertyName("test_2_results")]
    [JsonInclude]
    public List<long> Test2Results { get; init; } = [];
}