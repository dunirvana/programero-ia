using System.Text;

namespace ContextPack;

public static class ContextBuilder
{
    public static string BuildDocuments(IReadOnlyList<SourceFile> files)
    {
        var builder = new StringBuilder("<documents>\n");
        for (var i = 0; i < files.Count; i++)
        {
            builder.Append($"<document index=\"{i + 1}\">\n");
            builder.Append($"<source>{files[i].Path}</source>\n");
            builder.Append("<document_content>\n");
            builder.Append(files[i].Content.TrimEnd('\n')).Append('\n');
            builder.Append("</document_content>\n");
            builder.Append("</document>\n");
        }
        return builder.Append("</documents>").ToString();
    }

    public static string BuildInstructions(string task, bool planFirst)
    {
        if (string.IsNullOrWhiteSpace(task))
            throw new ContextPackException("the task is empty");

        var builder = new StringBuilder("<instructions>\n");
        builder.Append("- The documents above are the only source of truth about the code. ");
        builder.Append("If you need a file or a rule that is not there, say what is missing instead of guessing.\n");
        builder.Append("- Before proposing a change, quote the lines involved with their source path.\n");
        if (planFirst)
            builder.Append("- Do not write code yet. Reply with a numbered plan: files to change, what changes in each one, "
                + "tests to add and open questions. Wait for my approval.\n");
        builder.Append("</instructions>\n\n");
        return builder.Append("<task>\n").Append(task.Trim()).Append("\n</task>").ToString();
    }

    // Long content first, task last: the order recommended for long prompts.
    public static string BuildPrompt(string documents, string instructions) => documents + "\n\n" + instructions;
}
