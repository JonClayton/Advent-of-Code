namespace AdventOfCode.Tools;

public abstract class YearBase
{
    public void Run(bool skip = false)
    {
        var year = GetType().Name[^4..];
        if (skip)
        {
            Console.WriteLine($"Skipping Year: {year}");
            return;
        }
        Console.WriteLine();
        Console.WriteLine($"Running Year: {year}");
        RunAllSolutions();
    }

    protected abstract void RunAllSolutions();
}