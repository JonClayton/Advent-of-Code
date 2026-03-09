namespace AdventOfCode.Maps;

public class MapWithNeighbors<TType, TType2> : Map<TType, TType2> where TType : LocationWithNeighbors<TType2>
{
    public MapWithNeighbors(IEnumerable<string> input, Func<char, TType> locationFactory, bool assignNeighbors = false)
        : base(input, locationFactory)
    {
        if (assignNeighbors) AssignNeighbors();
    }

    // public MapWithNeighbors(int xRange, int yRange, Func<TType> locationFactory, bool assignNeighbors = false) : base(xRange, yRange, locationFactory)
    // {
    //     if (assignNeighbors) AssignNeighbors();
    // }

    private void AssignNeighbors()
    {
        foreach (var location in Locations.Values)
        foreach (var (direction, vector) in Tools.Moves)
            if (Locations.TryGetValue(location.Coordinates - vector, out var neighbor))
                neighbor.Neighbors.Add(direction, location);
    }
}