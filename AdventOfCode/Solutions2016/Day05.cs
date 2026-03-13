namespace AdventOfCode.Solutions2016;

public class Day05 : Solution<string>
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
        var results = new Dictionary<int, char>();
        long counter = 0;
        while (results.Count < 8)
        {
            var hash = Utilities.UseBrokenHashAlgorithm(input.FirstString, counter);
            if (Utilities.StartsWithZeros(hash, 5))
            {
                if (isSecondSolution)
                {
                    var indexCandidate = Convert.ToHexString(hash[2..3])[1].ToString();
                    if (int.TryParse(indexCandidate, out var index) && index < 8) results.TryAdd(index, Convert.ToHexString(hash[3..4])[0]);
                }
                else results.Add(results.Count, Convert.ToHexString(hash[2..3])[1]);
            }
            counter++;
        }

        return string.Concat(Enumerable.Range(0, 8).Select(i => results[i])).ToLowerInvariant();
    }
}

// F9A2C309875E05C5A5D09F1B8C4
