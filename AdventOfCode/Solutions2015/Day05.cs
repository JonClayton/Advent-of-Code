namespace AdventOfCode.Solutions2015;

public partial class Day05 : Solution<long?>
{
    [GeneratedRegex("ab|cd|pq|xy")]
    private static partial Regex HasBadRegex();

    [GeneratedRegex(@"(.)\1")]
    private static partial Regex HasPairRegex();

    [GeneratedRegex("a|e|i|o|u")]
    private static partial Regex HasVowelsRegex();

    protected override long? FirstSolution(InputObject input)
    {
        return input.Strings.Where(IsNiceFirst).Count();
    }

    protected override long? SecondSolution(InputObject input)
    {
        return input.Strings.Where(IsNiceSecond).Count();
    }

    private static bool HasBookends(string arg)
    {
        for (var i = 2; i < arg.Length; i++)
            if (arg[i] == arg[i - 2])
                return true;
        return false;
    }

    private static bool HasTwinPair(string arg)
    {
        var hashSet = new HashSet<string>();
        var priorPair = string.Empty;
        for (var i = 0; i < arg.Length - 1; i++)
        {
            var pair = arg.Substring(i, 2);
            if (priorPair == pair)
            {
                priorPair = string.Empty;
                continue;
            }

            if (!hashSet.Add(pair)) return true;
            priorPair = pair;
        }

        return false;
    }

    private static bool IsNiceFirst(string arg)
    {
        return !HasBadRegex().IsMatch(arg) && HasPairRegex().IsMatch(arg) && HasVowelsRegex().Count(arg) > 2;
    }

    private static bool IsNiceSecond(string arg)
    {
        return HasBookends(arg) && HasTwinPair(arg);
    }
}