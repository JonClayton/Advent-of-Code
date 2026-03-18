using System.Reflection.Metadata.Ecma335;

namespace AdventOfCode.Solutions2016;

public class Day07 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return input.Strings.Count(AbbaPresent);

        bool AbbaPresent(string s)
        {
            var bracketDepth = 0;
            var result = false;
            for (var i = 0; i < s.Length - 3; i++)
            {
                if (s[i] == '[') bracketDepth++;
                if (s[i] == ']') bracketDepth--;
                if (s[i] != s[i + 3] || s[i + 1] != s[i + 2] || s[i] == s[i + 1]) continue;
                if (bracketDepth > 0) return false;
                result = true;
            }

            return result;
        }
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, true);
    }

    private static long GeneralSolution(InputObject input, bool isSecondSolution = false)
    {
        return 13;
    }
}
