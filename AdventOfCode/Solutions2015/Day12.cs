using System.Text.Json;
using System.Text.Json.Nodes;

namespace AdventOfCode.Solutions2015;

public class Day12 : Solution<long?>
{
    private bool _excludeRed;

    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input);
    }

    protected override long? SecondSolution(InputObject input)
    {
        _excludeRed = true;
        return GeneralSolution(input);
    }

    private long GeneralSolution(InputObject input)
    {
        return Value(JsonNode.Parse(input.FirstString)!);
    }

    private long Value(dynamic input)
    {
        return input switch
        {
            JsonObject jsonObject => ValueJsonObject(jsonObject),
            JsonArray jsonArray => jsonArray.Sum(Value!),
            _ => (input as JsonValue)!.GetValueKind() is JsonValueKind.Number
                ? (input as JsonValue)!.GetValue<long>()
                : 0
        };
    }

    private long ValueJsonObject(JsonObject jsonObject)
    {
        return _excludeRed && jsonObject.Any(property =>
            property.Value!.GetValueKind() is JsonValueKind.String && property.Value.GetValue<string>() == "red")
            ? 0
            : jsonObject.Sum(property => Value(property.Value!));
    }
}