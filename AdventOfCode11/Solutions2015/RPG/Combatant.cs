namespace AdventOfCode11.Solutions2015.RPG;

public class Combatant(int hitPoints, int damage, int armorClass = 0)
{
    private readonly int _damage = damage;

    public Combatant(Combatant combatant) : this(combatant.HitPoints, combatant._damage, combatant.ArmorClass)
    {
        HitPoints = combatant.HitPoints;
        ArmorClass = combatant.ArmorClass;
    }

    public int ArmorClass { get; set; } = armorClass;
    public int HitPoints { get; set; } = hitPoints;
    public bool IsAlive => HitPoints > 0;

    public void Hits(Combatant target)
    {
        target.HitPoints -= _damage > target.ArmorClass ? _damage - target.ArmorClass : 1;
    }
}