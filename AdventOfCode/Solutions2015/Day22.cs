namespace AdventOfCode.Solutions2015;

public class Day22 : Solution<long?>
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
        var minManaToWin = long.MaxValue;
        var duels = new Queue<WizardDuel>();
        duels.Enqueue(new WizardDuel(input.Integers[0] == 14 ? new Wizard(10, 250) : new Wizard(50, 500),
            new Combatant(input.Integers[0], input.Integers[1]), isSecondSolution));
        while (duels.Count > 0)
        {
            var duel = duels.Dequeue();
            if (duel.ManaConsumed >= minManaToWin) continue;
            if (duel.IsWizardWinner is null)
                duel.AvailableSpells(minManaToWin).ForEach(spell => duels.Enqueue(new WizardDuel(duel, spell)));
            else if (duel.IsWizardWinner.Value) minManaToWin = duel.ManaConsumed;
        }

        return minManaToWin;
    }
}