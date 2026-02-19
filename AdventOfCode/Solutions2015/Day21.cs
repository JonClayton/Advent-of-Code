namespace AdventOfCode.Solutions2015;

public class Day21 : Solution<long?>
{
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
        var hitPoints = input.Integers[0];
        var characterHitPoints = hitPoints == 12 ? 8 : 100;
        var builds = new List<Build>(Build.AvailableBuilds);
        if (isSecondSolution) builds.Reverse();
        return builds
            .First(build =>
                !isSecondSolution ==
                new Battle(new Combatant(characterHitPoints, build.Damage, build.ArmorClass),
                    new Combatant(hitPoints, input.Integers[1], input.Integers[2])).FightToTheDeath().IsHeroWinner)
            .Cost;
    }
}