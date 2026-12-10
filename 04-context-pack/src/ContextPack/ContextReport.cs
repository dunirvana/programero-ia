namespace ContextPack;

public static class TokenEstimator
{
    // Rough and on the safe side: code has fewer characters per token than prose.
    // For the exact number, use the token counting endpoint shown in post 01.
    public static int Estimate(string text) => (int)Math.Ceiling(text.Length / 3.0);
}

public sealed record FileEstimate(string Path, int Tokens);

public sealed record ContextReport(IReadOnlyList<FileEstimate> Files, int TotalTokens, int Budget)
{
    public bool OverBudget => TotalTokens > Budget;

    public static ContextReport Create(IReadOnlyList<SourceFile> files, string prompt, int budget) =>
        new(
            [.. files
                .Select(file => new FileEstimate(file.Path, TokenEstimator.Estimate(file.Content)))
                .OrderByDescending(file => file.Tokens)
                .ThenBy(file => file.Path, StringComparer.Ordinal)],
            TokenEstimator.Estimate(prompt),
            budget);
}
