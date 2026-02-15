namespace AdventOfCode.Solutions2015;

public partial class Day21 : Solution<long?>
{
    private const int Budget = 100;

    [GeneratedRegex(Utilities.RegexForNumberFind)]
    private static partial Regex NumsRegex();

    private static readonly Dictionary<string, Item> Armor = new()
    {
        { "None", new Item(0, 0, 0) },
        { "Leather", new Item(13, 0, 1) },
        { "Chainmail", new Item(31, 0, 2) },
        { "SplintMail", new Item(53, 0, 3) },
        { "BandedMail", new Item(75, 0, 4) },
        { "PlateMail", new Item(102, 0, 5) }
    };

    private static readonly Dictionary<string, Item> Rings = new()
    {
        { "D1", new Item(25, 1, 0) },
        { "D2", new Item(50, 2, 0) },
        { "D3", new Item(100, 3, 0) },
        { "A1", new Item(20, 0, 1) },
        { "A2", new Item(40, 0, 2) },
        { "A3", new Item(80, 0, 3) },
        { "Empty", new Item(0, 0, 0) },
    };

    private static readonly Dictionary<string, Item> Weapons = new()
    {
        { "Dagger", new Item(8, 4, 0) },
        { "WarHammer", new Item(10, 5, 0) },
        { "ShortSword", new Item(25, 6, 0) },
        { "Longsword", new Item(40, 7, 0) },
        { "GreatAxe", new Item(75, 8, 0) }
    };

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
        var inputs = input.Strings.Select(line => int.Read(NumsRegex().Match(line).Value)).ToList();
        var hitPoints = inputs[0];
        var builds = isSecondSolution
            ? GetBuilds(isSecondSolution).OrderByDescending(items => items.Sum(item => item.Cost)).ToList()
            : GetBuilds().OrderBy(items => items.Sum(item => item.Cost)).ToList();
        var characterHitPoints = hitPoints == 12 ? 8 : 100;
        return builds
            .First(build => !isSecondSolution == new Battle(new Character(build, characterHitPoints),
                new Character([], hitPoints, inputs[1], inputs[2])).IsWonByHero()).Sum(item => item.Cost);
    }

    private static IEnumerable<List<Item>> GetBuilds(bool isMaxBudget = false)
    {
        var ringSets = Rings.Select(ring => ring)
            .SelectMany(ring1 => Rings.Where(ring => ring.Key != ring1.Key)
                .Select(ring2 => new List<Item> { ring1.Value, ring2.Value }))
            .ToList();
        ringSets.Add([Rings["Empty"], Rings["Empty"]]);
        return from weapon in Weapons
            from armor in Armor
            from rings in ringSets
            select new List<Item> { weapon.Value, armor.Value, rings[0], rings[1] }
            into build
            where isMaxBudget || build.Sum(item => item.Cost) <= Budget
            select build;
    }
}