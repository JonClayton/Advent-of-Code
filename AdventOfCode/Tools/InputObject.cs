namespace AdventOfCode.Tools;

public partial class InputObject(List<string> input)
{
    [GeneratedRegex(@"-\d+|\d+")]
    private static partial Regex ParseNumbers();

    public string FirstString => input.First();

    public List<List<int>> IntegerLists => input
        .Select(line => ParseNumbers().Matches(line).Select(match => int.Parse(match.Value)).ToList()).ToList();

    public List<int> Integers => IntegerLists.SelectMany(line => line).ToList();
    public List<long> Longs => Integers.Select(i => (long)i).ToList();

    public List<List<char>> GridInputs
    {
        get
        {
            var map = input.Select(line => line.Select(c => c).ToList()).ToList();
            map.Reverse();
            return map;
        }
    }


    public List<List<string>> Separated =>
    [
        input[..input.FindIndex(string.IsNullOrEmpty)], input[(input.FindIndex(string.IsNullOrEmpty) + 1)..]
    ];
    
    public List<List<string>> Split => input.Select(line => line.Split(",").Select(s => s.Trim()).ToList()).ToList();

    public List<string> Strings => input;
}