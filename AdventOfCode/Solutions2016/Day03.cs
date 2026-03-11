namespace AdventOfCode.Solutions2016;

public class Day03 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input.IntegerLists);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input.IntegerLists.Chunk(3).SelectMany(chunk => new List<List<int>>
        {
            new() { chunk[0][0], chunk[1][0], chunk[2][0] }, 
            new() { chunk[0][1], chunk[1][1], chunk[2][1] },
            new() { chunk[0][2], chunk[1][2], chunk[2][2] }
        }));
    }

    private static long GeneralSolution(IEnumerable<List<int>> lines)
    {
        return lines.Count(line => line.All(i => i < (float)line.Sum() / 2));
    }
}
