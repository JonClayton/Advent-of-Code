namespace AdventOfCode.Solutions2015;

public class Day03 : Solution<long?>
{
    private static readonly Dictionary<char, Vector2> Moves = new()
    {
        { '^', Vector2.UnitY },
        { 'v', -Vector2.UnitY },
        { '>', Vector2.UnitX },
        { '<', -Vector2.UnitX }
    };

    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input, 1);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, 2);
    }

    private static long GeneralSolution(InputObject input, int index)
    {
        return input.FirstString.Aggregate(new List<Vector2> { Vector2.Zero, Vector2.Zero },
            (agg, move) => LocationAggregator(agg, move, index)).ToHashSet().Count;
    }

    private static List<Vector2> LocationAggregator(List<Vector2> locations, char move, int index)
    {
        var prior = locations[^index];
        locations.Add(prior + Moves[move]);
        return locations;
    }
}