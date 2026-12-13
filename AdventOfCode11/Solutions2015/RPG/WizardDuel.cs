namespace AdventOfCode11.Solutions2015.RPG;

public class WizardDuel(Wizard wizard, Combatant monster, bool isSecondSolution = false) : Battle(wizard, monster)
{
    private static readonly Dictionary<Spell, int> Spells = new()
    {
        { Spell.Drain, 73 },
        { Spell.Missile, 53 },
        { Spell.Poison, 173 },
        { Spell.Recharge, 229 },
        { Spell.Shield, 113 }
    };

    private readonly bool _isSecondSolution = isSecondSolution;
    private int _poisonTimer;
    private int _rechargeTimer;
    private int _shieldTimer;

    public WizardDuel(WizardDuel duel, Spell nextSpell) : this(new Wizard(duel.Wizard), new Combatant(duel.Monster))
    {
        _isSecondSolution = duel._isSecondSolution;
        ManaConsumed = duel.ManaConsumed;
        _poisonTimer = duel._poisonTimer;
        _rechargeTimer = duel._rechargeTimer;
        _shieldTimer = duel._shieldTimer;
        FightRound(nextSpell);
    }
    
    public enum Spell
    {
        Drain,
        Missile,
        Poison,
        Recharge,
        Shield
    }

    public bool? IsWizardWinner { get; private set; }
    public long ManaConsumed { get; private set; }

    private Wizard Wizard => wizard;

    public HashSet<Spell> AvailableSpells(long minManaToWin)
    {
        HashSet<Spell> result =
        [
            Spell.Missile,
            .. Spells.Where(spell => spell.Value <= wizard.Mana && spell.Value < minManaToWin - ManaConsumed)
                .Select(spell => spell.Key)
        ];
        if (_poisonTimer > 1) result.Remove(Spell.Poison);
        if (_rechargeTimer > 1) result.Remove(Spell.Recharge);
        if (_shieldTimer > 1) result.Remove(Spell.Shield);
        return result;
    }

    private bool EffectsKillMonster()
    {
        if (_poisonTimer > 0)
        {
            _poisonTimer--;
            Monster.HitPoints -= 3;
        }

        if (_rechargeTimer > 0)
        {
            _rechargeTimer--;
            wizard.Mana += 101;
        }

        if (_shieldTimer > 0)
        {
            _shieldTimer--;
            wizard.ArmorClass = 7;
        }
        else
        {
            wizard.ArmorClass = 0;
        }

        if (Monster.HitPoints > 0) return false;
        IsWizardWinner = true;
        return true;
    }
    
    private void FightRound(Spell spell)
    {
        if (_isSecondSolution)
        {
            wizard.HitPoints--;
            if (wizard.HitPoints <= 0)
            {
                IsWizardWinner = false;
                return;
            }
        }

        if (EffectsKillMonster()) return;
        if (SpellEndsDuel(spell)) return;
        if (EffectsKillMonster()) return;
        Monster.Hits(wizard);
        if (wizard.HitPoints <= 0) IsWizardWinner = false;
    }

    private bool SpellEndsDuel(Spell spell)
    {
        var manaCost = Spells[spell];
        if (manaCost > wizard.Mana)
        {
            IsWizardWinner = false;
            return true;
        }

        ManaConsumed += manaCost;
        wizard.Mana -= manaCost;
        switch (spell)
        {
            case Spell.Drain:
                Monster.HitPoints -= 2;
                wizard.HitPoints += 2;
                break;
            case Spell.Missile:
                Monster.HitPoints -= 4;
                break;
            case Spell.Poison:
                _poisonTimer = 6;
                break;
            case Spell.Recharge:
                _rechargeTimer = 5;
                break;
            case Spell.Shield:
                _shieldTimer = 6;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(spell), spell, null);
        }

        if (Monster.HitPoints > 0) return false;
        IsWizardWinner = true;
        return true;
    }
}