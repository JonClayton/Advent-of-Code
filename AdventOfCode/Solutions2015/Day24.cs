namespace AdventOfCode.Solutions2015;

public class Day24 : Solution<long?>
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
        var isTargetHit = false;
        var packages = input.Longs.OrderDescending().ToList();
        var target = packages.Sum() / (isSecondSolution ? 4 : 3);
        var sets = new List<HashSet<long>>{new()};
        while (!isTargetHit) sets = sets.SelectMany(Permutate).ToList();
        return sets.Where(set => set.Sum() == target).Select(item => item.Product()).Min();
        
        IEnumerable<HashSet<long>> Permutate(HashSet<long> set)
        {
            var remainingToTarget = target - set.Sum();
            if (packages.Contains(remainingToTarget))
            {
                isTargetHit = true;
                return [[..set, remainingToTarget]];
            }

            if (isTargetHit) return [];
            return packages.Where(item => set.Count == 0 || (set.Last() > item && remainingToTarget > item))
                    .Select(item => new HashSet<long>(set) { item });
        }
    }
}