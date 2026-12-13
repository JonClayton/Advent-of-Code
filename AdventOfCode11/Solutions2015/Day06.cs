namespace AdventOfCode11.Solutions2015;

public partial class Day06 : Solution
{
    [GeneratedRegex(@"(^\D+)(\d{1,3}),(\d{1,3})\D+(\d{1,3}),(\d{1,3})$")]
    private static partial Regex InstructionRegex();
    private readonly Map<int> _lightGrid = new(1000, 1000, 0);
    private List<Instruction> _instructions = [];

    protected override long FirstSolution(string input)
    {
        return GeneralSolution(input);
    }

    protected override long SecondSolution(string input)
    {
        return GeneralSolution(input, true);
    }

    private static void FollowInstruction(Instruction instruction, Action<string, float, float> action)
    {
        for (var x = instruction.Start.X; x <= instruction.End.X; x++)
        for (var y = instruction.Start.Y; y <= instruction.End.Y; y++)
            action(instruction.Action, x, y);
    }

    private long GeneralSolution(string input, bool isSecondSolution = false)
    {
        _instructions = [.. input.StringList.Select(line => new Instruction(InstructionRegex().Match(line).Groups))];
        _instructions.ForEach(instruction =>
            FollowInstruction(instruction, isSecondSolution ? PerformAction2 : PerformAction1));
        return _lightGrid.Locations.Sum(pair => pair.Value.Value);
    }

    private void PerformAction1(string action, float x, float y)
    {
        _lightGrid.Locations[new Vector2(x, y)].Value = action switch
        {
            "turn on" => 1,
            "toggle" => _lightGrid.Locations[new Vector2(x, y)].Value == 0 ? 1 : 0,
            "turn off" => 0,
            _ => _lightGrid.Locations[new Vector2(x, y)].Value
        };
    }

    private void PerformAction2(string action, float x, float y)
    {
        switch (action)
        {
            case "turn on":
                _lightGrid.Locations[new Vector2(x, y)].Value++;
                break;
            case "toggle":
                _lightGrid.Locations[new Vector2(x, y)].Value += 2;
                break;
            case "turn off":
                if (_lightGrid.Locations[new Vector2(x, y)].Value == 0) break;
                _lightGrid.Locations[new Vector2(x, y)].Value--;
                break;
        }
    }

    private class Instruction(GroupCollection captures)
    {
        public string Action { get; } = captures[1].Value.TrimEnd();
        public Vector2 Start { get; } = new(int.Read(captures[2].Value), int.Read(captures[3].Value));
        public Vector2 End { get; } = new(int.Read(captures[4].Value), int.Read(captures[5].Value));
    }
}