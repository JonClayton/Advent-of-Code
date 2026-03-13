namespace AdventOfCode.Solutions2016;

public class Day06 : Solution<string>
{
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
        return string.Concat(input.Strings.Aggregate(input.FirstString.Select(c => new List<char>()).ToList(),
                (agg, message) =>
                {
                    for (var i = 0; i < message.Length; i++) agg[i].Add(message[i]);
                    return agg;
                })
            .Select(indexList => indexList.GroupBy(c => c))
            .Select(charCounts => charCounts.Aggregate((agg, charCount) =>
                int.Sign(charCount.Count() - agg.Count()) == (isSecondSolution ? -1 : 1) ? charCount : agg).Key));
    }
}
