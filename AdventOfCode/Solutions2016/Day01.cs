namespace AdventOfCode.Solutions2016;

public class Day01 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, true);
    }

    private static long GeneralSolution(InputObject input, bool isSecondSolution = false)
    {
        var map = new Map<bool>(1, 1, false);
        foreach (var move in input.Split.First())
        {
            if (move[0] == 'R') map.RotateRight();
            else map.RotateLeft();
            var steps = int.Read(move[1..]);
            while (steps > 0)
            {
                map.CurrentLocation.Value = true;
                map.Move(1);
                if (isSecondSolution && map.CurrentLocation.Value)
                    return (long)Vector2.Sum(Vector2.Abs(map.CurrentLocation.Coordinates));
                steps--;
            }
        }

        return (long)Vector2.Sum(Vector2.Abs(map.CurrentLocation.Coordinates));
    }
}