namespace ContextPack;

public sealed record SourceFile(string Path, string Content);

public sealed class ContextPackException(string message) : Exception(message);
