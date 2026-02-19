using System.Text.Json;
using System.Text.Json.Nodes;

namespace AdventOfCode.Solutions2015;

public class Day12 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return input.Integers.Sum();
    }

    protected override long? SecondSolution(InputObject input)
    {
        return Value(JsonNode.Parse(input.FirstString)!);

        long Value(dynamic value)
        {
            return value switch
            {
                JsonArray jsonArray => jsonArray.Sum(Value!),
                JsonObject jsonObject => ValueJsonObject(jsonObject),
                _ => ValueOther(value)
            };
        }

        long ValueJsonObject(JsonObject jsonObject)
        {
            return jsonObject.Any(property =>
                property.Value!.GetValueKind() is JsonValueKind.String &&
                property.Value.GetValue<string>() == "red")
                ? 0
                : jsonObject.Sum(property => Value(property.Value!));
        }

        long ValueOther(dynamic value)
        {
            return (value as JsonValue)!.GetValueKind() is JsonValueKind.Number
                ? (value as JsonValue)!.GetValue<long>()
                : 0;
        }
    }
}