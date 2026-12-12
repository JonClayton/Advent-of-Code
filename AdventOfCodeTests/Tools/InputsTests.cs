using System.Text.Json;
using AdventOfCode.Tools;
using FluentAssertions;

namespace AdventOfCodeTests.Tools;

[TestClass]
public sealed class InputsTests
{
    [TestMethod]
    public void EmptyObjectTests()
    {
        var emptyObject = new Inputs<long>();
        // emptyObject.TestInput.Should().Be(string.Empty);
    }

    [TestMethod]
    public void SimplestObjectTests()
    {
        var inputs = JsonSerializer.Deserialize<Inputs<long>>(File.ReadAllText("../../../Tools/TestFiles/01.json"))!;
        var expectedTestParameter = (new InputObject(["2x3x4","1x1x10"]), 101);
        inputs.TestParameters().Should().BeEquivalentTo(new List<(InputObject, long)> {expectedTestParameter});
        expectedTestParameter.Item2 = 48;
        inputs.TestParameters(true).Should().BeEquivalentTo(new List<(InputObject, long)> {expectedTestParameter});
    }
    
    [TestMethod]
    public void InputListObjectTests()
    {
        var inputs = JsonSerializer.Deserialize<Inputs<long>>(File.ReadAllText("../../../Tools/TestFiles/02.json"))!;
        var expectedTestParameter1 = (new InputObject([]), 0);
        var expectedTestParameter2 = (new InputObject([]), 3);
        var expected = new List<(InputObject, long)> { expectedTestParameter1, expectedTestParameter2 }; 
        inputs.TestParameters().Should().BeEquivalentTo(expected);
        // expectedTestParameter1.Item2 = 1;
        // expectedTestParameter2.Item2 = 5;
        // inputs.TestParameters(true).Should().BeEquivalentTo(expected);
    }
}