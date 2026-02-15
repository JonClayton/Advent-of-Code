namespace AdventOfCode.Solutions2015;

public partial class Day11 : Solution<string>
{
    [GeneratedRegex("i|o|l")]
    private static partial Regex HasBadRegex();

    [GeneratedRegex(@"(.)\1")]
    private static partial Regex HasPairRegex();

    protected override string FirstSolution(InputObject input)
    {
        return GeneralSolution(input);
    }

    protected override string SecondSolution(InputObject input)
    {
        return GeneralSolution(input, true);
    }

    private static string GeneralSolution(InputObject input, bool isSecondSolution = false)
    {
        var password = input.FirstString;
        while (true)
        {
            password = Increment(password);
            if (!IsValid(password)) continue;
            if (isSecondSolution)
                isSecondSolution = false;
            else
                return password;
            // return 0;
        }
    }

    private static bool HasTwoPairs(string password)
    {
        return HasPairRegex().Matches(password).Select(x => x.Value).ToHashSet().Count > 1;
    }

    private static bool HasStraight(string password)
    {
        for (var i = 1; i < password.Length - 1; i++)
            if (password[i] - password[i - 1] == 1 && password[i + 1] - password[i] == 1)
                return true;
        return false;
    }

    private static char Increment(char c)
    {
        return (char)(c + 1);
    }
    
    private static string Increment(string password)
    {
        if (password.Length == 1) return Increment(password[0]).ToString();
        return password[^1] != 'z'
            ? $"{password[..^1]}{Increment(password[^1])}"
            : $"{Increment(password[..^1])}a";
    }
    
    private static bool IsValid(string password)
    {
        return !HasBadRegex().IsMatch(password) && HasTwoPairs(password) && HasStraight(password);
    }
}