using AdventOfCode11.Tools.PuzzleInput;

namespace AdventOfCode11Tests.Tools;

[TestClass]
public class PuzzleObjectTests
{
    string _longPath = "../../../../AdventOfCode11Tests/Tools/TestFiles/Long.json";
    string _stringPath = "../../../../AdventOfCode11Tests/Tools/TestFiles/String.json";
    string _missingFilePath = "../../../../AdventOfCode11Tests/Tools/TestFiles/Missing.json";
    string _noPuzzleInputPath = "../../../../AdventOfCode11Tests/Tools/TestFiles/NoPuzzleInput.json";

    [TestMethod]
    public void LongExpectedReadsCorrectly()
    {
        var inputs = new PuzzleObject(_longPath);
        Assert.IsNotNull(inputs);
    }

    [TestMethod]
    public void StringExpectedReadsCorrectly()
    {
        var inputs = new PuzzleObject(_stringPath);
        Assert.IsNotNull(inputs);
    }

    [TestMethod]
    public void MissingFileThrows()
    {
        var act = () => new PuzzleObject(_missingFilePath);
        act.Should().Throw<ArgumentException>().WithMessage("Input file not found at ../../../../AdventOfCode11Tests/Tools/TestFiles/Missing.json");
    }
    
    [TestMethod]
    public void NoPuzzleInputThrows()
    {
        var act = () => new PuzzleObject(_noPuzzleInputPath);
        act.Should().Throw<ArgumentException>().WithMessage("Input file not found at ../../../../AdventOfCode11Tests/Tools/TestFiles/Missing.json");
    }
}