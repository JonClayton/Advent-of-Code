namespace AdventOfCode11.Solutions2015;

public class Day10 : Solution
{
    protected override long FirstSolution(string input)
    {
        return GeneralSolution(input);
    }

    protected override long SecondSolution(string input)
    {
        return GeneralSolution(input, true);
    }

    private static long GeneralSolution(string input, bool isSecondSolution = false)
    {
        var str = input;
        for (var i = 0; i < (isSecondSolution ? 50 : 40); i++) str = LookAndSay(str);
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