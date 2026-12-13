namespace AdventOfCode11.Tools.Maps;

public static class Tools
{
    public static readonly Dictionary<Direction, Vector2> Moves = new()
    {
        { Direction.N, Vector2.UnitY },
        { Direction.Ne, Vector2.UnitX + Vector2.UnitY },
        { Direction.E, Vector2.UnitX },
        { Direction.Se, Vector2.UnitX - Vector2.UnitY },
        { Direction.S, -Vector2.UnitY },
        { Direction.Sw, -Vector2.UnitY - Vector2.UnitX },
        { Direction.W, -Vector2.UnitX },
        { Direction.Nw, Vector2.UnitY - Vector2.UnitX }
    };

    public static List<List<char>> CreateGrid(string input)
    {
        var map = input.StringList.Select(line => line.Select(c => c).ToList()).ToList();
        map.Reverse();
        return map;
    }
}