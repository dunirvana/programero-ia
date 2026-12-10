namespace ContextPack;

public sealed record CliOptions(
    string Root, string Task, IReadOnlyList<string> Files, bool PlanFirst, bool EmitRequest, int MaxTokens)
{
    public const int DefaultMaxTokens = 30_000;

    public static CliOptions Parse(string[] args)
    {
        var root = ".";
        string? task = null;
        var files = new List<string>();
        var planFirst = false;
        var emitRequest = false;
        var maxTokens = DefaultMaxTokens;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--root": root = Next(args, ref i); break;
                case "--task": task = ReadValue(Next(args, ref i)); break;
                case "--plan": planFirst = true; break;
                case "--request": emitRequest = true; break;
                case "--max-tokens":
                    if (!int.TryParse(Next(args, ref i), out maxTokens) || maxTokens <= 0)
                        throw new ContextPackException("--max-tokens must be a positive number");
                    break;
                case var option when option.StartsWith("--"):
                    throw new ContextPackException($"unknown option {option}");
                case var list when list.StartsWith('@'):
                    files.AddRange(ReadList(list[1..]));
                    break;
                default: files.Add(args[i]); break;
            }
        }

        if (string.IsNullOrWhiteSpace(task))
            throw new ContextPackException("--task is required (text or @file)");
        if (files.Count == 0)
            throw new ContextPackException("select at least one file (paths or @list.txt)");

        return new CliOptions(root, task, files, planFirst, emitRequest, maxTokens);
    }

    private static string Next(string[] args, ref int i) =>
        ++i < args.Length ? args[i] : throw new ContextPackException($"{args[i - 1]} needs a value");

    private static string ReadValue(string value) => value.StartsWith('@') ? ReadFile(value[1..]) : value;

    // A list file has one path per line; blank lines and lines starting with # are ignored.
    private static IEnumerable<string> ReadList(string path) =>
        ReadFile(path)
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0 && !line.StartsWith('#'));

    private static string ReadFile(string path) =>
        File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n") : throw new ContextPackException($"{path}: file not found");
}
