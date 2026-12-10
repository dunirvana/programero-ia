namespace ContextPack.Tests;

internal sealed class TempProject : IDisposable
{
    public TempProject() => Root = Directory.CreateTempSubdirectory("context-pack-").FullName;

    public string Root { get; }

    public TempProject With(string path, string content)
    {
        var fullPath = Path.Combine(Root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        File.WriteAllText(fullPath, content);
        return this;
    }

    public void Dispose() => Directory.Delete(Root, recursive: true);
}
