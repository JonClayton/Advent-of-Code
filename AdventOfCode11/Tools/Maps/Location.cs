namespace AdventOfCode11.Tools.Maps;

public class Location<TType>(TType value)
{
    public Location() : this(default!)
    {
    }

    public Vector2 Coordinates { get; init; } = Vector2.Zero;
    public Dictionary<Direction, Location<TType>> Neighbors { get; } = new();
    public TType Value { get; set; } = value;
}