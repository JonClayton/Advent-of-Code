namespace AdventOfCode.Tools;

public class InputObject(List<string> input)
{
    public string FirstString => input.First();

    public List<List<string>> Separated =>
    [
        input[..input.FindIndex(string.IsNullOrEmpty)], input[(input.FindIndex(string.IsNullOrEmpty) + 1)..]
    ];
    
    public List<string> Strings => input;
    
    public List<int> Integers => input.Select(int.Parse).ToList();
    
    public List<long> Longs => input.Select(long.Parse).ToList();
    //
    // public List<List<int>> IntegerLists
    // {
    //     get
    //     {
    //         var chunkedIntegers = new List<List<int>> { new() };
    //         foreach (var str in input)
    //         {
    //             if (string.IsNullOrEmpty(str)) chunkedIntegers.Add([]);
    //             else
    //             {
    //                 if (int.TryParse(str, out var value)) chunkedIntegers[^1].Add(value);
    //                 else chunkedIntegers.Add(str.Split(",").Select(int.Parse).ToList());
    //             }
    //         }
    //
    //         if (chunkedIntegers.First().Count == 0) chunkedIntegers.RemoveAt(0);
    //         return chunkedIntegers;
    //     }
    // }
}