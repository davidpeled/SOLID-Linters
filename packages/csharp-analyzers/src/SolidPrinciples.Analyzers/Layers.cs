using System;
using System.Collections.Generic;

namespace SolidPrinciples.Analyzers;

/// <summary>File and namespace classification. Rules never parse paths or namespaces themselves.</summary>
internal static class Layers
{
    private static readonly HashSet<string> TestFolders = new(StringComparer.Ordinal) { "test", "tests", "unittests", "integrationtests", "functionaltests", "specs" };
    private static readonly HashSet<string> BuildFolders = new(StringComparer.Ordinal) { "bin", "obj" };

    /// <summary>
    /// Test files (`*Tests.cs`, `*Test.cs`, anything in a test project folder below the root) and build output.
    /// No rule checks them.
    /// </summary>
    public static bool IsTestFile(string path, Settings settings) => Split(path, settings).IsTest;

    /// <summary>The layer of a source file, or null for files outside every layer (or outside the root) and for tests.</summary>
    public static string? ClassifyFile(string path, Settings settings) =>
        settings.FileCache.GetOrAdd(path, key =>
        {
            var (folders, isTest) = Split(key, settings);
            return isTest || folders is null ? null : Innermost(folders, settings);
        });

    /// <summary>The layer of a namespace, for types the project does not declare.</summary>
    public static string? ClassifyNamespace(string ns, Settings settings) =>
        settings.NamespaceCache.GetOrAdd(ns, key => Innermost(key.Split('.'), settings));

    /// <summary>The folders between the root and the file (null when the file is outside the root), and whether it is a test.</summary>
    private static (string[]? Folders, bool IsTest) Split(string path, Settings settings)
    {
        var normalized = path.Replace('\\', '/');
        var slash = normalized.LastIndexOf('/');
        var fileName = normalized.Substring(slash + 1);
        var typeName = fileName.Split('.')[0];
        var isTest = typeName.EndsWith("Tests", StringComparison.Ordinal) || typeName.EndsWith("Test", StringComparison.Ordinal);

        var directory = normalized.Substring(0, Math.Max(slash, 0));
        string[]? folders = null;
        if (settings.Root is null)
        {
            folders = directory.Split(['/'], StringSplitOptions.RemoveEmptyEntries);
        }
        else if (directory.StartsWith(settings.Root + "/", StringComparison.Ordinal))
        {
            folders = directory.Substring(settings.Root.Length + 1).Split(['/'], StringSplitOptions.RemoveEmptyEntries);
        }

        foreach (var folder in folders ?? [])
        {
            isTest |= TestFolders.Contains(Names.Normalize(Names.LastDotPart(folder))) || BuildFolders.Contains(Names.Normalize(folder));
        }

        return (folders, isTest);
    }

    /// <summary>The innermost folder (or namespace segment) that names a layer wins, so nested bounded contexts get their own layers.</summary>
    private static string? Innermost(string[] segments, Settings settings)
    {
        for (var index = segments.Length - 1; index >= 0; index--)
        {
            var layer = settings.LayerOfFolder(segments[index]) ?? settings.LayerOfFolder(Names.LastDotPart(segments[index]));
            if (layer is not null)
            {
                return layer;
            }
        }

        return null;
    }
}
