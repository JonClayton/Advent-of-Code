namespace AdventOfCode.Maps;

public class MapWithCardinalMovement
{
    public enum Direction
    {
        N,
        E,
        S,
        W
    }

    private readonly Dictionary<Direction, (int, int)> _vectors = new()
    {
        { Direction.N, (0, 1) },
        { Direction.E, (1, 0) },
        { Direction.S, (0, -1) },
        { Direction.W, (-1, 0) }
    };

    private Direction _direction;

    public MapWithCardinalMovement()
    {
    }

    public MapWithCardinalMovement((int, int) startingPoint)
    {
        Location = startingPoint;
    }

    public (int, int) Location { get; private set; }

    public void Move(int distance)
    {
        Move((_vectors[_direction].Item1 * distance, _vectors[_direction].Item2 * distance));
    }

    public void Move((int, int) vector)
    {
        Location = (Location.Item1 + vector.Item1, Location.Item2 + vector.Item2);
    }

    public void SetDirection(string input)
    {
        var shortCap = input[..1].ToUpper(CultureInfo.InvariantCulture);
        _direction = shortCap switch
        {
            "U" or "N" => Direction.N,
            "D" or "S" => Direction.S,
            "L" or "W" => Direction.W,
            "E" or "R" => Direction.E,
            _ => throw new ArgumentOutOfRangeException(nameof(input))
        };
    }

    public void SetDirection(Direction direction)
    {
        _direction = direction;
    }

    public void RotateLeft()
    {
        _direction = _direction switch
        {
            Direction.E => Direction.N,
            Direction.N => Direction.W,
            Direction.W => Direction.S,
            Direction.S => Direction.E,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public void RotateRight()
    {
        _direction = _direction switch
        {
            Direction.E => Direction.S,
            Direction.N => Direction.E,
            Direction.W => Direction.N,
            Direction.S => Direction.W,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public double DistanceFromOrigin(bool isDiagonalAllowed = true)
    {
        return Distance(Location, (0, 0), isDiagonalAllowed);
    }

    public static double Distance((int, int) point1, (int, int) point2, bool isDiagonalAllowed = true)
    {
        var (x1, y1) = point1;
        var (x0, y0) = point2;
        if (!isDiagonalAllowed) return (double)Math.Abs(x1 - x0) + Math.Abs(y1 - y0);
        var x = x1 - x0;
        var y = y1 - y0;
        return Math.Sqrt(x * x + y * y);
    }
}