namespace AdventOfCode11.Solutions2015.RPG;

public class Wizard(int hitPoints, int mana, int damage = 0, int armorClass = 0)
    : Combatant(hitPoints, damage, armorClass)
{
    public Wizard(Wizard wizard) : this(wizard.HitPoints, wizard.Mana)
    {
    }

    public int Mana { get; set; } = mana;
}

public enum Spell
{
    Drain,
    Missile,
    Poison,
    Recharge,
    Shield
}