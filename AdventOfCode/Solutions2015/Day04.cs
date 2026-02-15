using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;

namespace AdventOfCode.Solutions2015;

public class Day04 : Solution<long?>
{
    private static readonly byte ByteZero = byte.Parse("0", CultureInfo.InvariantCulture);
    private long _part1Result;

    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, true);
    }

    private long GeneralSolution(InputObject input, bool isSecondSolution = false)
    {
        var key  = input.FirstString;
        var result = isSecondSolution ? _part1Result : 0;
        while (!IsValid(UseBrokenHashAlgorithm(result))) result++;
        if (!isSecondSolution) _part1Result = result;
        return result;

        bool IsValid(byte[] bytes)
        {
            return bytes[0] == ByteZero && bytes[1] == ByteZero &&
                   (isSecondSolution
                       ? bytes[2] == ByteZero
                       : Convert.ToHexString(bytes[2..3]).StartsWith('0'));
        }

        [SuppressMessage("Microsoft.Performance", "CA5351: Do Not Use Broken Cryptographic Algorithms")]
        byte[] UseBrokenHashAlgorithm(long num)
        {
            return MD5.HashData(Encoding.UTF8.GetBytes($"{key}{num}"));
        }
    }
}