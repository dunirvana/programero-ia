using System.Text.Encodings.Web;
using System.Text.Json;
using ContextPack;

var jsonOptions = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

try
{
    var options = CliOptions.Parse(args);
    var files = FileSelector.Load(options.Root, options.Files);
    var documents = ContextBuilder.BuildDocuments(files);
    var instructions = ContextBuilder.BuildInstructions(options.Task, options.PlanFirst);
    var prompt = ContextBuilder.BuildPrompt(documents, instructions);
    var report = ContextReport.Create(files, prompt, options.MaxTokens);

    // The report goes to stderr, so stdout can be piped or redirected to a file.
    foreach (var file in report.Files)
        Console.Error.WriteLine($"{file.Tokens,8:N0}  {file.Path}");
    Console.Error.WriteLine($"{report.TotalTokens,8:N0}  total (estimate), budget {report.Budget:N0}");

    if (report.OverBudget)
    {
        Console.Error.WriteLine("Over budget: drop files or split the task.");
        return 2;
    }

    Console.WriteLine(options.EmitRequest
        ? MessageRequest.Create(documents, instructions).ToJsonString(jsonOptions)
        : prompt);
    return 0;
}
catch (ContextPackException error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
