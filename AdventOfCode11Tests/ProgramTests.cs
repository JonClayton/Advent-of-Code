global using AwesomeAssertions;

namespace AdventOfCode11Tests;

[TestClass]
public sealed class ProgramTests
{
    [TestMethod]
    public void ProgramDoesNotCrash()
    {   
        var entryPoint = typeof(Program).Assembly.EntryPoint!;
        var act = () => entryPoint.Invoke(null, [(string[])["test"]]);
        act.Should().NotThrow();
    }
}