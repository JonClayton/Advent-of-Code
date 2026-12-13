global using AdventOfCode11.Tools;

using AdventOfCode11Tests.SolutionsTest;

namespace AdventOfCode11Tests.Tools;

[TestClass]
public class SolutionsTests
{
    [TestMethod]
    public void LongResultsReadsAsTypedInputs()
    {   
        var act = () =>  new YearTest().Run(false);
        act.Should().NotThrow();
    } 
}