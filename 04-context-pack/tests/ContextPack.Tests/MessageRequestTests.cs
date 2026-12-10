using System.Text.Json.Nodes;
using Xunit;

namespace ContextPack.Tests;

public class MessageRequestTests
{
    [Fact]
    public void Create_MarksOnlyTheDocumentsBlockForCaching()
    {
        var request = MessageRequest.Create("<documents>...</documents>", "<task>Fix it</task>");

        var content = request["messages"]![0]!["content"]!.AsArray();

        Assert.Equal(MessageRequest.DefaultModel, request["model"]!.GetValue<string>());
        Assert.Equal("<documents>...</documents>", content[0]!["text"]!.GetValue<string>());
        Assert.Equal("ephemeral", content[0]!["cache_control"]!["type"]!.GetValue<string>());
        Assert.Equal("<task>Fix it</task>", content[1]!["text"]!.GetValue<string>());
        Assert.Null(content[1]!["cache_control"]);
    }

    [Fact]
    public void Create_AcceptsAnotherModelAndOutputLimit()
    {
        var request = MessageRequest.Create("docs", "task", model: "claude-opus-5-5", maxTokens: 4_000);

        Assert.Equal("claude-opus-5-5", request["model"]!.GetValue<string>());
        Assert.Equal(4_000, request["max_tokens"]!.GetValue<int>());
    }
}
