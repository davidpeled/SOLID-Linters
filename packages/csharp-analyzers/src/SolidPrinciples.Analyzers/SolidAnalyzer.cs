using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SolidPrinciples.Analyzers.Rules;

namespace SolidPrinciples.Analyzers;

/// <summary>
/// Runs the SOLID rules over each file. Settings are loaded once per compilation, rules turned off in the settings
/// never run, and test files return before anything is bound.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SolidAnalyzer : DiagnosticAnalyzer
{
    /// <summary>Reported at the top of each file when a `solid.*` setting or `solid.config.json` cannot be used.</summary>
    internal static readonly DiagnosticDescriptor ConfigError = new(
        "SOL000",
        "SOLID settings cannot be used",
        "{0}",
        Rule.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A solid.* key in the analyzer config, or solid.config.json, is unknown or has a value the analyzers cannot use.",
        helpLinkUri: "https://github.com/davidpeled/solid-principles-linters/blob/main/docs/csharp-analyzers/getting-started.md#troubleshooting");

    private static readonly ConditionalWeakTable<AnalyzerOptions, SettingsResult> SettingsCache = new();

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        RuleRegistry.Rules.Select(rule => rule.Descriptor).Prepend(ConfigError).ToImmutableArray();

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var result = LoadSettings(start.Options);
            if (result.Error is not null)
            {
                start.RegisterSyntaxTreeAction(tree =>
                    tree.ReportDiagnostic(Diagnostic.Create(ConfigError, Location.Create(tree.Tree, default), result.Error)));
                return;
            }

            var settings = result.Settings!;
            var active = RuleRegistry.Rules.Where(rule => settings.SeverityOf(rule) != "off").ToArray();
            if (active.Length > 0)
            {
                start.RegisterSemanticModelAction(model => AnalyzeFile(model, settings, active));
            }
        });
    }

    /// <summary>The settings for one set of analyzer options, loaded once: the IDE re-runs analysis on every edit.</summary>
    internal static SettingsResult LoadSettings(AnalyzerOptions options) =>
        SettingsCache.GetValue(options, key =>
        {
            try
            {
                var global = key.AnalyzerConfigOptionsProvider.GlobalOptions;
                return new SettingsResult(Settings.Load(global, key.AdditionalFiles, RuleRegistry.Rules), null);
            }
            catch (ConfigException error)
            {
                return new SettingsResult(null, error.Message);
            }
        });

    private static void AnalyzeFile(SemanticModelAnalysisContext analysis, Settings settings, Rule[] rules)
    {
        if (Layers.IsTestFile(analysis.SemanticModel.SyntaxTree.FilePath, settings))
        {
            return;
        }

        var file = new FileContext(analysis.SemanticModel, settings, analysis.ReportDiagnostic, analysis.CancellationToken);
        foreach (var rule in rules)
        {
            rule.Check(file, settings.OptionsFor(rule));
        }
    }

    internal sealed class SettingsResult(Settings? settings, string? error)
    {
        public Settings? Settings { get; } = settings;

        public string? Error { get; } = error;
    }
}
