namespace AdventOfCode11.Solutions2015.RPG;

public class Combatant(int hitPoints, int damage, int armorClass = 0)
{
    public Combatant(Combatant combatant) : this(combatant.HitPoints, combatant.Damage, combatant.ArmorClass)
    {
        HitPoints = combatant.HitPoints;
        ArmorClass = combatant.ArmorClass;
    }

    public bool IsDead => HitPoints <= 0;
    public int ArmorClass { get; set; } = armorClass;
    public int HitPoints { get; set; } = hitPoints;
    private int Damage { get; } = damage;

    public void Hits(Combatant target)
    {
        target.HitPoints -= Damage > target.ArmorClass ? Damage - target.ArmorClass : 1;
    }
}