namespace AdventOfCode11.Solutions2015.RPG;

public class Battle(Combatant hero, Combatant monster)
{
    private Combatant Hero { get; } = hero;
    protected Combatant Monster { get; } = monster;

    public Battle FightToTheDeath()
    {
        while (Monster.IsAlive && Hero.IsAlive) FightRound();
        return this;
    }

    public bool IsHeroWinner => Hero.IsAlive && !Monster.IsAlive;
    
    private void FightRound()
    {
        Hero.Hits(Monster);
        if (Monster.IsAlive) Monster.Hits(Hero);
    }
}