namespace AdventOfCode.Maps;

public class Map<TType>
{
    private readonly TType _defaultValue = default!;
    private Direction _direction = Direction.N;

    public Map(int xRange, int yRange, TType defaultValue)
    {
        _defaultValue = defaultValue;
        Locations = CreateDirectory(Enumerable.Range(0, xRange).SelectMany(x =>
            Enumerable.Range(0, yRange)
                .Select(y => new Location<TType> { Coordinates = new Vector2(x, y), Value = defaultValue })));
        CurrentLocation = Locations[Vector2.Zero];
    }

    public Map(List<List<TType>> input)
    {
        Locations = CreateDirectory(input.SelectMany((line, y) =>
            line.Select((value, x) => new Location<TType> { Coordinates = new Vector2(x, y), Value = value })));
        CurrentLocation = Locations[Vector2.Zero];
        AssignNeighbors();
    }

    public Location<TType> CurrentLocation { get; private set; }
    public Dictionary<Vector2, Location<TType>> Locations { get; }

    public void Move(Direction direction)
    {
        if (CurrentLocation.Neighbors.TryGetValue(direction, out var nextLocation)) CurrentLocation = nextLocation;
    }
    
    
    public void Move(int distance)
    {
        var newCoordinates = CurrentLocation.Coordinates + Vector2.Multiply(Tools.Moves[_direction], distance);
        if (Locations.TryGetValue(newCoordinates, out var existingLocation))
        {
            CurrentLocation = existingLocation;
            return;
        }

        CurrentLocation = new Location<TType> { Coordinates = newCoordinates, Value = _defaultValue };
        Locations.Add(newCoordinates, CurrentLocation);
    }

    public void RotateLeft()
    {
        _direction = _direction switch
        {
            Direction.E => Direction.N,
            Direction.N => Direction.W,
            Direction.W => Direction.S,
            Direction.S => Direction.E,
            Direction.Ne => throw new ArgumentOutOfRangeException(),
            Direction.Nw => throw new ArgumentOutOfRangeException(),
            Direction.Se => throw new ArgumentOutOfRangeException(),
            Direction.Sw => throw new ArgumentOutOfRangeException(),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public void RotateRight()
    {
        _direction = _direction switch
        {
            Direction.E => Direction.S,
            Direction.N => Direction.E,
            Direction.S => Direction.W,
            Direction.W => Direction.N,
            Direction.Ne => throw new ArgumentOutOfRangeException(),
            Direction.Nw => throw new ArgumentOutOfRangeException(),
            Direction.Se => throw new ArgumentOutOfRangeException(),
            Direction.Sw => throw new ArgumentOutOfRangeException(),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    private static Dictionary<Vector2, Location<TType>> CreateDirectory(IEnumerable<Location<TType>> locations)
    {
        return locations.ToDictionary(location => location.Coordinates, location => location);
    }

    private void AssignNeighbors()
    {
        foreach (var location in Locations.Values)
        foreach (var (direction, vector) in Tools.Moves)
            if (Locations.TryGetValue(location.Coordinates - vector, out var neighbor))
                neighbor.Neighbors.Add(direction, location);
    }
}