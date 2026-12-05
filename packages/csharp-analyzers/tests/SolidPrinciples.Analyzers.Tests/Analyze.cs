using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace SolidPrinciples.Analyzers.Tests;

/// <summary>Runs the analyzer over in-memory files, as the compiler would for one project.</summary>
internal static class Analyze
{
    /// <summary>The project folder of the files under test. The layer root defaults to its parent, `/repo/src`.</summary>
    public const string ProjectDir = "/repo/src/Billing/";

    private static readonly Lazy<ImmutableArray<MetadataReference>> FrameworkReferences = new(() =>
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Where(path => path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToImmutableArray());

    public static IReadOnlyList<MetadataReference> Framework => FrameworkReferences.Value;

    /// <summary>Problems in one file at `path` (relative to the project folder).</summary>
    public static IReadOnlyList<Diagnostic> File(
        string path,
        string source,
        IReadOnlyDictionary<string, string>? settings = null,
        string? sharedConfig = null) =>
        Files([(path, source)], settings, sharedConfig: sharedConfig);

    /// <summary>Problems in one file in the application layer, the most common case in the rule tests.</summary>
    public static IReadOnlyList<Diagnostic> Code(string source, IReadOnlyDictionary<string, string>? settings = null) =>
        File("Application/Services/Code.cs", source, settings);

    /// <summary>Problems in several files compiled together.</summary>
    public static IReadOnlyList<Diagnostic> Files(
        IEnumerable<(string Path, string Source)> files,
        IReadOnlyDictionary<string, string>? settings = null,
        string? projectDir = ProjectDir,
        string? sharedConfig = null,
        string sharedConfigPath = "/repo/solid.config.json",
        OutputKind outputKind = OutputKind.DynamicallyLinkedLibrary,
        bool allowErrors = false)
    {
        var parse = new CSharpParseOptions(LanguageVersion.Latest);
        var trees = files.Select(file => CSharpSyntaxTree.ParseText(
            file.Source,
            parse,
            path: Path.IsPathRooted(file.Path) || projectDir is null ? file.Path : projectDir + file.Path));
        var compilation = CSharpCompilation.Create(
            "Billing",
            trees,
            Framework,
            new CSharpCompilationOptions(outputKind, nullableContextOptions: NullableContextOptions.Enable));
        var additional = sharedConfig is null ? [] : new[] { new Text(sharedConfigPath, sharedConfig) };
        return Run(compilation, settings, projectDir, additional, allowErrors);
    }

    public static IReadOnlyList<Diagnostic> Run(
        Compilation compilation,
        IReadOnlyDictionary<string, string>? settings,
        string? projectDir,
        IEnumerable<AdditionalText> additionalFiles,
        bool allowErrors = false)
    {
        var globals = new Dictionary<string, string>(StringComparer.Ordinal);
        if (projectDir is not null)
        {
            globals["build_property.projectdir"] = projectDir;
        }

        foreach (var pair in settings ?? new Dictionary<string, string>())
        {
            globals[pair.Key] = pair.Value;
        }

        var options = new AnalyzerOptions([.. additionalFiles], new OptionsProvider(globals));
        var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new SolidAnalyzer());
        var errors = compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToList();
        if (errors.Count > 0 && !allowErrors)
        {
            throw new InvalidOperationException("The test code does not compile:\n" + string.Join("\n", errors));
        }

        return compilation.WithAnalyzers(analyzers, options)
            .GetAnalyzerDiagnosticsAsync()
            .GetAwaiter()
            .GetResult()
            .OrderBy(diagnostic => diagnostic.Location.SourceTree?.FilePath, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToList();
    }

    /// <summary>`SOL003 4:5`: the code and the 1-based line and column, for compact assertions.</summary>
    public static string[] Brief(this IEnumerable<Diagnostic> diagnostics) =>
        diagnostics.Select(diagnostic =>
        {
            var position = diagnostic.Location.GetLineSpan().StartLinePosition;
            return $"{diagnostic.Id} {position.Line + 1}:{position.Character + 1}";
        }).ToArray();

    /// <summary>Leaves out SOL010 and SOL011, for the suites of other rules, whose sources use literals freely.</summary>
    public static IReadOnlyList<Diagnostic> WithoutMagicValues(this IEnumerable<Diagnostic> diagnostics) =>
        diagnostics.Where(diagnostic => diagnostic.Id is not ("SOL010" or "SOL011")).ToList();

    public static string[] Codes(this IEnumerable<Diagnostic> diagnostics) =>
        diagnostics.Select(diagnostic => diagnostic.Id).ToArray();

    public static string[] Messages(this IEnumerable<Diagnostic> diagnostics) =>
        diagnostics.Select(diagnostic => diagnostic.GetMessage()).ToArray();

    public static IReadOnlyDictionary<string, string> Settings(params (string Key, string Value)[] pairs) =>
        pairs.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);

    internal sealed class Text(string path, string text) : AdditionalText
    {
        public override string Path { get; } = path;

        public override SourceText GetText(CancellationToken cancellationToken = default) => SourceText.From(text);
    }

    private sealed class OptionsProvider(IReadOnlyDictionary<string, string> globals) : AnalyzerConfigOptionsProvider
    {
        public override AnalyzerConfigOptions GlobalOptions { get; } = new Options(globals);

        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => Options.Empty;

        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => Options.Empty;
    }

    private sealed class Options(IReadOnlyDictionary<string, string> values) : AnalyzerConfigOptions
    {
        public static readonly Options Empty = new(new Dictionary<string, string>());

        public override IEnumerable<string> Keys => values.Keys;

        public override bool TryGetValue(string key, out string value)
        {
            foreach (var pair in values)
            {
                if (KeyComparer.Equals(pair.Key, key))
                {
                    value = pair.Value;
                    return true;
                }
            }

            value = "";
            return false;
        }
    }
}
