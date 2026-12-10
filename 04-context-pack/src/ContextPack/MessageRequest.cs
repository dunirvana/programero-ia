using System.Text.Json.Nodes;

namespace ContextPack;

public static class MessageRequest
{
    public const string DefaultModel = "claude-sonnet-5-5";

    // Body for POST /v1/messages. Nothing is sent from here: the tool only prints it.
    public static JsonObject Create(string documents, string instructions, string model = DefaultModel, int maxTokens = 16_000) =>
        new()
        {
            ["model"] = model,
            ["max_tokens"] = maxTokens,
            ["messages"] = new JsonArray
            {
                new JsonObject
                {
                    ["role"] = "user",
                    ["content"] = new JsonArray
                    {
                        new JsonObject
                        {
                            ["type"] = "text",
                            ["text"] = documents,
                            ["cache_control"] = new JsonObject { ["type"] = "ephemeral" },
                        },
                        new JsonObject { ["type"] = "text", ["text"] = instructions },
                    },
                },
            },
        };
}
