namespace AdventOfCode.Solutions2016;

public class Day01 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        var map = new MapWithCardinalMovement();
        map.SetDirection(MapWithCardinalMovement.Direction.N);
        input.Split[0].ForEach(move =>
        {
            if (move[0..1] == "R") map.RotateRight();
            else map.RotateLeft();
            map.Move(int.Parse(move[1..(move.Length)]));
        });
        return (long)map.DistanceFromOrigin(false);
    }

    protected override long? SecondSolution(InputObject input)
    {
        var locationsVisited = new HashSet<(int, int)>();
        var map = new MapWithCardinalMovement();
        map.SetDirection(MapWithCardinalMovement.Direction.N);
        foreach (var move in input.Split[0])
        {
            if (move[0..1] == "R") map.RotateRight();
            else map.RotateLeft();
            var block = 0;
            while (block < int.Parse(move[1..(move.Length)]))
            {
                map.Move(1);
                if (!locationsVisited.Add(map.Location)) return (long)map.DistanceFromOrigin(false);
                block++;
            }
        }

        return (long)map.DistanceFromOrigin(false);
    }
}
