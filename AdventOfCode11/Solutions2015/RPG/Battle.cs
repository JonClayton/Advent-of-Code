namespace AdventOfCode11.Solutions2015.RPG;

public class Battle(Combatant hero, Combatant monster)
{
    public bool IsHeroWinner => Monster.IsDead;
    private Combatant Hero { get; } = hero;
    protected Combatant Monster { get; } = monster;


    public Battle FightToTheDeath()
    {
        while (Monster.IsDead == Hero.IsDead) FightRound();
        return this;
    }

    private void FightRound()
    {
        Hero.Hits(Monster);
        if (Monster.IsDead) return;
        Monster.Hits(Hero);
    }
}