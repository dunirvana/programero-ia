using System.Text.RegularExpressions;

namespace ContextPack;

public static partial class SensitiveFileRules
{
    private static readonly string[] BlockedFolders = ["bin", "obj", ".git"];
    private static readonly string[] BlockedExtensions = [".pfx", ".pem", ".key", ".snk"];
    private static readonly string[] BlockedNames = ["secrets.json", "appsettings.Production.json"];

    // Returns why the file must not be sent, or null when it is fine.
    public static string? Check(string relativePath, string content)
    {
        var segments = relativePath.Split('/');
        var name = segments[^1];

        if (segments[..^1].Any(folder => BlockedFolders.Contains(folder, StringComparer.OrdinalIgnoreCase)))
            return "build output or repository metadata";
        if (IsEnvironmentFile(name))
            return "environment file";
        if (BlockedExtensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            return "certificate or key file";
        if (BlockedNames.Contains(name, StringComparer.OrdinalIgnoreCase))
            return "secrets or production settings";
        if (PrivateKey().IsMatch(content))
            return "contains a private key";
        if (InlinePassword().IsMatch(content))
            return "contains a password";
        return null;
    }

    private static bool IsEnvironmentFile(string name) =>
        name.Equals(".env", StringComparison.OrdinalIgnoreCase)
        || (name.StartsWith(".env.", StringComparison.OrdinalIgnoreCase)
            && !name.EndsWith(".example", StringComparison.OrdinalIgnoreCase));

    [GeneratedRegex("-----BEGIN [A-Z ]*PRIVATE KEY-----")]
    private static partial Regex PrivateKey();

    [GeneratedRegex(@"\b(password|pwd)\s*=\s*[^;""'\s{]", RegexOptions.IgnoreCase)]
    private static partial Regex InlinePassword();
}
