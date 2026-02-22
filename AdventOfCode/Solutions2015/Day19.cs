namespace AdventOfCode.Solutions2015;

public partial class Day19 : Solution<long?>
{
    [GeneratedRegex("[A-Z]")]
    private static partial Regex Caps();

    [GeneratedRegex("Ar|Y")]
    private static partial Regex SpecialAtoms();

    protected override long? FirstSolution(InputObject input)
    {
        var (rules, molecule) = Parse(input);
        return rules.Aggregate(new HashSet<string>(),
            (set, fabricator) => set.AddRangeAndReturn(fabricator.Value.Matches(molecule).Select(match =>
                molecule[..match.Index] + fabricator.Key + molecule[(match.Index + match.Length)..]))).Count;
    }

    protected override long? SecondSolution(InputObject input)
    {
        var (_, molecule) = Parse(input);
        return Caps().Count(molecule) - 2 * SpecialAtoms().Count(molecule) - (molecule.Contains('Y') ? 1 : 0);
    }

    private static (Dictionary<string, Regex>, string) Parse(InputObject input)
    {
        return (
            input.Separated.First().Select(r => r.Split(" => "))
                .ToDictionary(pair => pair[1], pair => new Regex(pair[0])), input.Separated.Last().First());
    }
}