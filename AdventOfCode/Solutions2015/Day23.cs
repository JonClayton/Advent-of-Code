namespace AdventOfCode.Solutions2015;

public class Day23 : Solution<long?>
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
        var registers = new Registers(input.Strings);
        if (isSecondSolution) registers.A.Increment();
        registers.ProcessInstructions();
        return registers.B.Value;
    }

    private class Registers
    {
        private readonly List<(string, Register, int)> _instructions;
        public readonly Register A = new();
        public readonly Register B = new();

        public Registers(List<string> lines)
        {
            _instructions = lines.Select(ParseLine).ToList();
        }

        public void ProcessInstructions()
        {
            var index = 0;
            while (index < _instructions.Count)
            {
                var instruction = _instructions[index];
                switch (instruction.Item1)
                {
                    case "hlf":
                        instruction.Item2.Half();
                        break;
                    case "tpl":
                        instruction.Item2.Triple();
                        break;
                    case "inc":
                        instruction.Item2.Increment();
                        break;
                    default:
                        if (instruction.Item1 == "jmp" ||
                            (instruction.Item1 == "jie" && instruction.Item2.Value % 2 == 0) ||
                            instruction is { Item1: "jio", Item2.Value: 1 }) index += instruction.Item3 - 1;
                        break;
                }

                index++;
            }
        }

        private (string, Register, int) ParseLine(string line)
        {
            var jump = 1;
            var instruction = line[..3];
            var register = line[4] == 'a' ? A : B;
            var index = line.IndexOf('-') + line.IndexOf('+') + 1;
            if (index > 0) jump = int.Read(line[index ..]);
            return (instruction, register, jump);
        }
    }

    private class Register
    {
        public long Value { get; private set; }

        public void Half()
        {
            Value /= 2;
        }

        public void Increment()
        {
            Value++;
        }

        public void Triple()
        {
            Value *= 3;
        }
    }
}