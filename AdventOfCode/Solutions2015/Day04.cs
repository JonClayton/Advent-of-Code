using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;

namespace AdventOfCode.Solutions2015;

public class Day04 : Solution<long?>
{
    private static readonly byte ByteZero = byte.Parse("0", CultureInfo.InvariantCulture);
    private long _part1Result;

    protected override long? FirstSolution(List<string> lines)
    {
        return GeneralSolution(lines, true);
    }

    protected override long? SecondSolution(List<string> lines)
    {
        return GeneralSolution(lines, false);
    }

    private long GeneralSolution(List<string> lines, bool isFirstSolution)
    {
        var result = isFirstSolution ? 0 : _part1Result;
        var input = lines.First();
        while (!IsValid(UseBrokenHashAlgorithm(result))) result++;
        if (isFirstSolution) _part1Result = result;
        return result;

        bool IsValid(byte[] bytes)
        {
            return bytes[0] == ByteZero && bytes[1] == ByteZero &&
                   (isFirstSolution
                       ? Convert.ToHexString(bytes[2..3]).StartsWith('0')
                       : bytes[2] == ByteZero);
        }

        [SuppressMessage("Microsoft.Performance", "CA5351: Do Not Use Broken Cryptographic Algorithms")]
        byte[] UseBrokenHashAlgorithm(long num)
        {
            return MD5.HashData(Encoding.UTF8.GetBytes($"{input}{num}"));
        }
    }
}