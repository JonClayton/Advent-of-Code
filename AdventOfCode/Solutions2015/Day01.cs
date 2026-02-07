namespace AdventOfCode.Solutions2015;

public class Day01 : Solution<long?>
{
    private int _floor;

    protected override long? FirstSolution(InputObject input)
    {
        return input.FirstString.Aggregate(0, MoveToNextFloor);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return input.FirstString.TakeWhile(NotInBasement).Count() + 1;
    }

    protected override void ResetSolution()
    {
        _floor = 0;
    }

    private static int MoveToNextFloor(int lastFloor, char move)
    {
        return lastFloor + (move == '(' ? 1 : -1);
    }

    private bool NotInBasement(char c)
    {
        _floor += c == '(' ? 1 : -1;
        return _floor != -1;
    }
}