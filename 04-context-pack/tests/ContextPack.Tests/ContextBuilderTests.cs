using Xunit;

namespace ContextPack.Tests;

public class ContextBuilderTests
{
    private static readonly SourceFile[] Files =
    [
        new("Orders/DiscountPolicy.cs", "public decimal Apply(List<Order> orders) => 0m;\n"),
        new("Orders/Order.cs", "public record Order(decimal Total);\n"),
    ];

    [Fact]
    public void BuildDocuments_WrapsEachFileWithIndexAndSource()
    {
        var documents = ContextBuilder.BuildDocuments(Files);

        Assert.StartsWith("<documents>\n<document index=\"1\">\n<source>Orders/DiscountPolicy.cs</source>", documents);
        Assert.Contains("<document index=\"2\">\n<source>Orders/Order.cs</source>", documents);
        Assert.EndsWith("</document>\n</documents>", documents);
    }

    [Fact]
    public void BuildDocuments_KeepsCodeAsIs()
    {
        var documents = ContextBuilder.BuildDocuments(Files);

        Assert.Contains("List<Order> orders", documents);
    }

    [Fact]
    public void BuildPrompt_PutsDocumentsFirstAndTaskLast()
    {
        var prompt = ContextBuilder.BuildPrompt(
            ContextBuilder.BuildDocuments(Files),
            ContextBuilder.BuildInstructions("Cap the discount at 30%.", planFirst: false));

        Assert.True(prompt.IndexOf("</documents>", StringComparison.Ordinal) < prompt.IndexOf("<instructions>", StringComparison.Ordinal));
        Assert.EndsWith("<task>\nCap the discount at 30%.\n</task>", prompt);
    }

    [Fact]
    public void BuildInstructions_AsksForPlanOnlyWhenRequested()
    {
        var withPlan = ContextBuilder.BuildInstructions("Cap the discount.", planFirst: true);
        var withoutPlan = ContextBuilder.BuildInstructions("Cap the discount.", planFirst: false);

        Assert.Contains("Do not write code yet", withPlan);
        Assert.DoesNotContain("Do not write code yet", withoutPlan);
    }

    [Fact]
    public void BuildInstructions_RejectsEmptyTask()
    {
        Assert.Throws<ContextPackException>(() => ContextBuilder.BuildInstructions("  ", planFirst: false));
    }

    [Fact]
    public void SameSelection_InAnyOrder_ProducesTheSameDocuments()
    {
        using var project = new TempProject()
            .With("Orders/Order.cs", "public record Order(decimal Total);")
            .With("Orders/DiscountPolicy.cs", "public class DiscountPolicy {}");

        var first = ContextBuilder.BuildDocuments(
            FileSelector.Load(project.Root, ["Orders/Order.cs", "Orders/DiscountPolicy.cs"]));
        var second = ContextBuilder.BuildDocuments(
            FileSelector.Load(project.Root, ["Orders/DiscountPolicy.cs", "Orders/Order.cs"]));

        Assert.Equal(first, second);
    }
}
