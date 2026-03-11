namespace AdventOfCode.Solutions2016;

public class Day02 : Solution<string>
{
    private static readonly Dictionary<char, Direction> Directions = new()
    {
        { 'U', Direction.N },
        { 'D', Direction.S },
        { 'R', Direction.E },
        { 'L', Direction.W },
    };

    protected override string FirstSolution(InputObject input)
    {
        var keyboard = new Map<char>([['7', '8', '9'], ['4', '5', '6'], ['1', '2', '3']], new Vector2(1, 1));
        return GeneralSolution(input, keyboard);
    }

    protected override string SecondSolution(InputObject input)
    {
        var keyboard = new Map<char>([['D'], ['A','B','C'], ['5','6','7', '8', '9'], ['2', '3', '4'],['1']], new Vector2(-2, 0), true);
        return GeneralSolution(input, keyboard);
    }

    private static string GeneralSolution(InputObject input, Map<char> keyboard)
    {
        return string.Concat(input.Strings.Select(line => line.Select(c => Directions[c])).Select(moves =>
        {
            foreach (var move in moves) keyboard.Move(move);
            return keyboard.CurrentLocation.Value;
        }));
    }
}
