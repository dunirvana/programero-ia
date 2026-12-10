using Xunit;

namespace ContextPack.Tests;

public class FileSelectorTests
{
    [Fact]
    public void Load_SortsByPathAndRemovesDuplicates()
    {
        using var project = new TempProject()
            .With("Orders/OrderService.cs", "class OrderService {}")
            .With("Orders/Order.cs", "class Order {}");

        var files = FileSelector.Load(project.Root, ["Orders/OrderService.cs", "./Orders/Order.cs", "Orders/Order.cs"]);

        Assert.Equal(new[] { "Orders/Order.cs", "Orders/OrderService.cs" }, files.Select(f => f.Path));
    }

    [Fact]
    public void Load_NormalizesWindowsLineEndings()
    {
        using var project = new TempProject().With("Order.cs", "class Order\r\n{\r\n}\r\n");

        var file = Assert.Single(FileSelector.Load(project.Root, ["Order.cs"]));

        Assert.Equal("class Order\n{\n}\n", file.Content);
    }

    [Fact]
    public void Load_RejectsPathOutsideRoot()
    {
        using var project = new TempProject();

        var error = Assert.Throws<ContextPackException>(() => FileSelector.Load(project.Root, ["../outside.cs"]));

        Assert.Contains("outside the project root", error.Message);
    }

    [Theory]
    [InlineData(".env", "API_KEY=abc", "environment file")]
    [InlineData(".env.local", "API_KEY=abc", "environment file")]
    [InlineData("certs/api.pfx", "binary", "certificate or key file")]
    [InlineData("bin/Debug/Orders.deps.json", "{}", "build output")]
    [InlineData("appsettings.Production.json", "{}", "production settings")]
    [InlineData("Data/Db.cs", "const string Cs = \"Host=db;Password=s3cret\";", "contains a password")]
    [InlineData("Keys.cs", "-----BEGIN RSA PRIVATE KEY-----", "contains a private key")]
    public void Load_RejectsSensitiveFiles(string path, string content, string reason)
    {
        using var project = new TempProject().With(path, content);

        var error = Assert.Throws<ContextPackException>(() => FileSelector.Load(project.Root, [path]));

        Assert.Contains(reason, error.Message);
    }

    [Fact]
    public void Load_AcceptsExampleEnvironmentFileAndPasswordPlaceholders()
    {
        using var project = new TempProject()
            .With(".env.example", "API_KEY=")
            .With("Db.cs", "var cs = $\"Host=db;Password={password}\";");

        var files = FileSelector.Load(project.Root, [".env.example", "Db.cs"]);

        Assert.Equal(2, files.Count);
    }

    [Fact]
    public void Load_ReportsEveryProblemAtOnce()
    {
        using var project = new TempProject().With(".env", "API_KEY=abc");

        var error = Assert.Throws<ContextPackException>(() => FileSelector.Load(project.Root, [".env", "Missing.cs"]));

        Assert.Contains(".env: environment file", error.Message);
        Assert.Contains("Missing.cs: file not found", error.Message);
    }
}
