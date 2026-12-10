using Xunit;

namespace ContextPack.Tests;

public class ContextReportTests
{
    [Fact]
    public void Create_ListsTheHeaviestFilesFirst()
    {
        SourceFile[] files = [new("Small.cs", new string('a', 30)), new("Big.cs", new string('a', 300))];

        var report = ContextReport.Create(files, "prompt", budget: 1_000);

        Assert.Equal(new[] { "Big.cs", "Small.cs" }, report.Files.Select(f => f.Path));
        Assert.Equal(100, report.Files[0].Tokens);
    }

    [Theory]
    [InlineData(2_999, false)]
    [InlineData(3_003, true)]
    public void OverBudget_ComparesThePromptEstimateWithTheBudget(int promptLength, bool expected)
    {
        var report = ContextReport.Create([], new string('a', promptLength), budget: 1_000);

        Assert.Equal(expected, report.OverBudget);
    }
}
