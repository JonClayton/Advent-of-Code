namespace AdventOfCode.Solutions2015.RPG;

public class Build
{
    private Build(List<Item> items)
    {
        ArmorClass = items.Select(i => i.ArmorClass).Sum();
        Cost = items.Select(i => i.Cost).Sum();
        Damage = items.Select(i => i.Damage).Sum();
    }

    public static List<Build> AvailableBuilds { get; } = GetAllBuilds().OrderBy(build => build.Cost).ToList();

    public int ArmorClass { get; }
    public int Cost { get; }
    public int Damage { get; }

    private static IEnumerable<Build> GetAllBuilds()
    {
        Dictionary<string, Item> rings = new()
        {
            { "D1", new Item(25, 1, 0) },
            { "D2", new Item(50, 2, 0) },
            { "D3", new Item(100, 3, 0) },
            { "A1", new Item(20, 0, 1) },
            { "A2", new Item(40, 0, 2) },
            { "A3", new Item(80, 0, 3) },
            { "Empty", new Item(0, 0, 0) }
        };
        var ringSets = rings.Select(ring => ring)
            .SelectMany(ring1 => rings.Where(ring => ring.Key != ring1.Key)
                .Select(ring2 => new List<Item> { ring1.Value, ring2.Value }))
            .ToList();
        ringSets.Add([rings["Empty"], rings["Empty"]]);
        Dictionary<string, Item> armors = new()
        {
            { "None", new Item(0, 0, 0) },
            { "Leather", new Item(13, 0, 1) },
            { "Chainmail", new Item(31, 0, 2) },
            { "SplintMail", new Item(53, 0, 3) },
            { "BandedMail", new Item(75, 0, 4) },
            { "PlateMail", new Item(102, 0, 5) }
        };
        Dictionary<string, Item> weapons = new()
        {
            { "Dagger", new Item(8, 4, 0) },
            { "WarHammer", new Item(10, 5, 0) },
            { "ShortSword", new Item(25, 6, 0) },
            { "Longsword", new Item(40, 7, 0) },
            { "GreatAxe", new Item(75, 8, 0) }
        };
        return from weapon in weapons
            from armor in armors
            from ringPair in ringSets
            select new List<Item> { weapon.Value, armor.Value, ringPair[0], ringPair[1] }
            into build
            select new Build(build);
    }

    private class Item(int cost, int damage, int armorClass)
    {
        public int Cost { get; } = cost;
        public int Damage { get; } = damage;
        public int ArmorClass { get; } = armorClass;
    }
}