namespace AdventOfCode.Maps;

public class LocationWithNeighbors<TType>(TType value) : Location<TType>(value)
{
    public Dictionary<Direction, LocationWithNeighbors<TType>> Neighbors { get; } = new();
}