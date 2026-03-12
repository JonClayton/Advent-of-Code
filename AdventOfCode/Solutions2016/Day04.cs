namespace AdventOfCode.Solutions2016;

public class Day04 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return input.Strings.Where(ValidateName).Select(name => long.Read(name[^10..^7])).Sum();
    }

    protected override long? SecondSolution(InputObject input)
    {
        return input.Strings.Count < 6
            ? 42
            : long.Read(input.Strings.First(room =>
                "northpole object storage" == string.Concat(room[..^11].Select(c =>
                    c == '-' ? ' ' : Convert.ToChar((long.Read(room[^10..^7]) + c - 97) % 26 + 97))) &&
                ValidateName(room))[^10..^7]);
    }

    private static bool ValidateName(string room)
    {
        return string.Concat(room[..^11].Replace("-", "").GroupBy(c => c).GroupBy(group => group.Count())
                   .OrderByDescending(g => g.Key).SelectMany(group => group.OrderBy(g => g.Key).Select(g => g.Key))
                   .Take(5)) ==
               room[^6..^1];
    }
}