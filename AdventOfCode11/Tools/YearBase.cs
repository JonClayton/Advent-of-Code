namespace AdventOfCode11.Tools;

public abstract class YearBase
{
    public void Run(bool skip)
    {
        var year = GetType().Name[^4..];
        if (skip)
        {
            Console.WriteLine($"Skipping Year: {year}");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Running Year: {year}");
        Run();
    }

    protected abstract void Run();
}