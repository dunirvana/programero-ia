namespace ContextPack;

public static class FileSelector
{
    public static IReadOnlyList<SourceFile> Load(string root, IEnumerable<string> paths)
    {
        var fullRoot = Path.GetFullPath(root);
        var files = new SortedDictionary<string, SourceFile>(StringComparer.Ordinal);
        var errors = new List<string>();

        foreach (var path in paths)
        {
            var fullPath = Path.GetFullPath(Path.Combine(fullRoot, path.Replace('\\', '/')));
            var relative = Path.GetRelativePath(fullRoot, fullPath).Replace('\\', '/');

            if (relative == ".." || relative.StartsWith("../") || Path.IsPathRooted(relative))
                errors.Add($"{path}: outside the project root");
            else if (!File.Exists(fullPath))
                errors.Add($"{relative}: file not found");
            else
            {
                var content = File.ReadAllText(fullPath).ReplaceLineEndings("\n");
                var reason = SensitiveFileRules.Check(relative, content);
                if (reason is null)
                    files[relative] = new SourceFile(relative, content);
                else
                    errors.Add($"{relative}: {reason}");
            }
        }

        if (errors.Count > 0)
            throw new ContextPackException(string.Join(Environment.NewLine, errors));

        // Sorted by path: the same selection always produces the same text, which keeps the prompt cache warm.
        return [.. files.Values];
    }
}
