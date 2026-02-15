namespace AdventOfCode.Solutions2015;

public class Day20 : Solution<long?>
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
        var target = long.Parse(input.FirstString, CultureInfo.InvariantCulture);
        var house = 0;
        while (true)
        {
            house++;
            var result = isSecondSolution ? SecondScore(house) : FirstScore(house);
            if (result >= target) return house;
        }
    }

    private static List<long> FactorsWithComplementUnder50(long num)
    {
        var factors = new List<long>();
        var sqrt = (int)Math.Sqrt(num);
        for (var i = 1; i < 51 && i <= sqrt; i++)
            if (num % i == 0)
            {
                var complement = num / i;
                factors.Add(complement);
                if (complement <= 50 && complement != i) factors.Add(i);
            }

        return factors;
    }
    
    private static long FirstScore(long num)
    {
        return Utilities.Factor(num).Select(factor => num / factor * 10).Sum();
    }

    private static long SecondScore(long num)
    {
        return FactorsWithComplementUnder50(num).Select(factor => factor * 11).Sum();
    }
}