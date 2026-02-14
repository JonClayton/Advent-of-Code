namespace AdventOfCode.Solutions2015;

public partial class Day07 : Solution<long?>
{
    private readonly Dictionary<string, uint> _wireSignals = new();

    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, true);
    }

    private static uint TruncateTo16Bit(uint value)
    {
        return value % uint.MaxValue;
    }

    private long GeneralSolution(InputObject input, bool isSecond = false)
    {
        _wireSignals.Clear();
        var instructions = input.Strings.Select(line => line.Split(" -> ")).Select(halves => new Instruction(halves))
            .ToList();
        if (isSecond) instructions.Add(new Instruction(["46065", "b"]));
        while (instructions.Count > 0)
            instructions = instructions.Where(instruction => !TryFollowInstruction(instruction)).ToList();
        return _wireSignals["a"];
    }

    private uint GetValue(string input)
    {
        return uint.TryParse(input, out var result) ? result : _wireSignals[input];
    }

    private bool TryFollowInstruction(Instruction instruction)
    {
        try
        {
            _wireSignals[instruction.Target] = TruncateTo16Bit(instruction.Action switch
            {
                "RSHIFT" => GetValue(instruction.Remainder[0]) >> int.Read(instruction.Remainder[1]), // OK
                "LSHIFT" => GetValue(instruction.Remainder[0]) << int.Read(instruction.Remainder[1]), // OK
                "NOT" => 65535 - GetValue(instruction.Remainder[1]),
                "AND" => GetValue(instruction.Remainder[0]) & GetValue(instruction.Remainder[1]), // OK
                "OR" => GetValue(instruction.Remainder[0]) | GetValue(instruction.Remainder[1]),
                _ => GetValue(instruction.Remainder[0])
            });
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private partial class Instruction
    {
        [GeneratedRegex("([A-Z]+)")]
        private static partial Regex InstructionRegex();        
        
        public string Action { get; }
        public List<string> Remainder { get; }
        public string Target { get; }
        
        public Instruction(string[] inputs)
        {
            Target = inputs[1];
            var match = InstructionRegex().Match(inputs[0]);
            Action = match.Success ? match.Groups[1].Value : string.Empty;
            Remainder = inputs[0].Split(Action).Select(str => str.Trim()).ToList();
        }
    }
}