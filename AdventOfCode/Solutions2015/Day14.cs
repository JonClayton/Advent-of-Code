namespace AdventOfCode.Solutions2015;

public class Day14 : Solution<long?>
{
    private const int TimeLimit = 2503;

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
        var herd = input.IntegerLists.Select(line => new Reindeer(line)).ToList();
        if (!isSecondSolution) return herd.Select(reindeer => reindeer.DistanceTraveled(TimeLimit)).Max();
        var t = 1;
        while (t <= TimeLimit)
        {
            var scoreboard = herd.ToDictionary(reindeer => reindeer, reindeer => reindeer.DistanceTraveled(t));
            scoreboard.Where(pair => pair.Value == scoreboard.Values.Max()).ToList().ForEach(pair => pair.Key.Score++);
            t++;
        }

        return herd.Select(reindeer => reindeer.Score).Max();
    }

    private class Reindeer(List<int> input)
    {
        public long Score { get; set; }
        private int Endurance { get; } = input[1];
        private int Rest { get; } = input[2];
        private int Speed { get; } = input[0];

        public long DistanceTraveled(int seconds)
        {
            var cycles = seconds / (Endurance + Rest);
            var modulo = seconds % (Endurance + Rest);
            return Speed * (Endurance * cycles + (modulo > Endurance ? Endurance : modulo));
        }
    }
}