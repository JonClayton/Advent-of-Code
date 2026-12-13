namespace AdventOfCode11.Tools.Extensions;

public static class HashSetExtensions
{
    extension<TType>(HashSet<TType> hashSet)
    {
        public void AddRange(IEnumerable<TType> input)
        {
            foreach (var member in input) hashSet.Add(member);
        }

        public HashSet<TType> AddRangeAndReturn(IEnumerable<TType> input)
        {
            hashSet.AddRange(input);
            return hashSet;
        }
    }

    public static long Product(this HashSet<long> nums)
    {
        return nums.Aggregate((i, i1) => i * i1);
    }
}