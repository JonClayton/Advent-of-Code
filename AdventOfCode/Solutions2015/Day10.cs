namespace AdventOfCode.Solutions2015;

public class Day10 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input, true);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, false);
    }

    private static long GeneralSolution(InputObject input, bool isFirstSolution)
    {
        var iterations = isFirstSolution ? 40 : 50;
        var str = input.FirstString;
        var i = 0;
        while (i < iterations)
        {
            str = LookAndSay(str);
            i++;
        }

        return str.Length;
    }

    private static string LookAndSay(string str)
    {
        var builder = new StringBuilder();
        var counter = 0;
        var last = 'X';
        foreach (var c in str)
            if (c == last)
            {
                counter++;
            }
            else
            {
                if (counter > 0) builder.Append(CultureInfo.InvariantCulture, $"{counter}{last}");
                counter = 1;
                last = c;
            }

        builder.Append(CultureInfo.InvariantCulture, $"{counter}{last}");
        return builder.ToString();
    }
}