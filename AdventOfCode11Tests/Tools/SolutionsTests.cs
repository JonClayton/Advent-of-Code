using AdventOfCode11.SolutionsTest;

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