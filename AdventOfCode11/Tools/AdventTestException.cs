namespace AdventOfCode11.Tools;

public class AdventTestException(int testNumber, int iteration, string input, string expected, string output)
    : Exception(
        $"Test {testNumber} failed on input {iteration} with input: {input}, expected result {expected} and actual result {output}");