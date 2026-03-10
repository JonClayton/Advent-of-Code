namespace AdventOfCode.Solutions2016;

public class Day02 : Solution<long?>
{
    private static readonly Map<char> Keyboard = new ([['7', '8', '9'], ['4', '5', '6'], ['1', '2', '3']]);
    private static readonly Dictionary<char, Direction> Directions = new()
    {
        { 'U', Direction.N },
        { 'D', Direction.S },
        { 'R', Direction.E },
        { 'L', Direction.W },
    };
    
    protected override long? FirstSolution(InputObject input)
    {
        return long.Read(string.Concat(input.Strings.Select(line => line.Select(c => Directions[c])).Select(ApplyMoves)));
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input.Strings, false);
    }

    private static long GeneralSolution(List<string> lines, bool isSecondSolution = false)
    {
        return isSecondSolution ? 42 : lines.Count;
    }

    private static char ApplyMoves(IEnumerable<Direction> moves)
    {
        foreach (var move in moves) Keyboard.Move(move);
        return '1';
    }
}
