using Xunit;

namespace ContextPack.Tests;

public class CliOptionsTests
{
    [Fact]
    public void Parse_ReadsOptionsAndFiles()
    {
        var options = CliOptions.Parse(
            ["--root", "src", "--task", "Cap the discount.", "--plan", "--max-tokens", "5000", "Orders/Order.cs"]);

        Assert.Equal("src", options.Root);
        Assert.Equal("Cap the discount.", options.Task);
        Assert.True(options.PlanFirst);
        Assert.False(options.EmitRequest);
        Assert.Equal(5_000, options.MaxTokens);
        Assert.Equal(new[] { "Orders/Order.cs" }, options.Files);
    }

    [Fact]
    public void Parse_ReadsTaskAndFileListFromFiles()
    {
        using var project = new TempProject()
            .With("task.md", "Cap the discount.\r\n")
            .With("files.txt", "# discount feature\nOrders/Order.cs\n\n  Orders/DiscountPolicy.cs  \n");

        var options = CliOptions.Parse(
            ["--task", "@" + Path.Combine(project.Root, "task.md"), "@" + Path.Combine(project.Root, "files.txt")]);

        Assert.Equal("Cap the discount.\n", options.Task);
        Assert.Equal(new[] { "Orders/Order.cs", "Orders/DiscountPolicy.cs" }, options.Files);
    }

    [Theory]
    [InlineData(new[] { "Order.cs" }, "--task is required")]
    [InlineData(new[] { "--task", "Fix it" }, "select at least one file")]
    [InlineData(new[] { "--task", "Fix it", "--verbose", "Order.cs" }, "unknown option --verbose")]
    [InlineData(new[] { "--task", "Fix it", "--max-tokens", "zero", "Order.cs" }, "--max-tokens must be a positive number")]
    [InlineData(new[] { "Order.cs", "--task" }, "--task needs a value")]
    public void Parse_RejectsInvalidArguments(string[] args, string message)
    {
        var error = Assert.Throws<ContextPackException>(() => CliOptions.Parse(args));

        Assert.Contains(message, error.Message);
    }
}
