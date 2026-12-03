using System.Collections.Generic;
using System.Text;

namespace SolidPrinciples.Analyzers;

/// <summary>Name and path helpers shared by settings and classification.</summary>
internal static class Names
{
    /// <summary>Lower-cases and drops `-`, `_` and `.`, so `UseCases`, `use_cases` and `use-cases` compare equal.</summary>
    public static string Normalize(string value) =>
        value.Replace("-", "").Replace("_", "").Replace(".", "").ToLowerInvariant();

    /// <summary>`Domain` for a folder named `Billing.Domain`, as projects are often named.</summary>
    public static string LastDotPart(string folder)
    {
        var dot = folder.LastIndexOf('.');
        return dot < 0 ? folder : folder.Substring(dot + 1);
    }

    /// <summary>Uses `/` separators and drops a trailing separator, so the root `/` becomes "".</summary>
    public static string TrimPath(string path) => path.Replace('\\', '/').TrimEnd('/');

    /// <summary>Resolves `.` and `..` segments without touching the file system.</summary>
    public static string CollapseDots(string path)
    {
        var parts = new List<string>();
        foreach (var part in path.Split('/'))
        {
            if (part == ".")
            {
                continue;
            }

            if (part == ".." && parts.Count > 1)
            {
                parts.RemoveAt(parts.Count - 1);
                continue;
            }

            parts.Add(part);
        }

        return string.Join("/", parts);
    }
}
