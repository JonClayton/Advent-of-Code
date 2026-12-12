using AdventOfCode11.Tools;

namespace AdventOfCode11.SolutionsTest;

public class Day01 : Solution
{
    protected override long FirstSolution(string input)
    {
        return input.Aggregate(0, MoveToNextFloor);
    }

    protected override long SecondSolution(string input)
    {
        var floor = 0;
        return input.TakeWhile(NotInBasement).Count() + 1; 
        bool NotInBasement(char c)
        {
            floor += c == '(' ? 1 : -1;
            return floor != -1;
        }
    }

    private static int MoveToNextFloor(int lastFloor, char move)
    {
        return lastFloor + (move == '(' ? 1 : -1);
    }
}