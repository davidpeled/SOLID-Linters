using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using SolidPrinciples.Analyzers.Rules;
using Xunit;

namespace SolidPrinciples.Analyzers.Tests;

/// <summary>Every rule matches catalog/rules.json, and is registered once, documented, tested and listed.</summary>
public partial class PackageTests
{
    private static readonly JsonElement Catalog = JsonDocument.Parse(File.ReadAllText(Repo.PathTo("catalog", "rules.json"))).RootElement;

    [GeneratedRegex(@"^\| (SOL\d{3}) \| [A-Z]+ +\| \[([a-z-]+)\]", RegexOptions.Multiline)]
    private static partial Regex ReadmeRow();

    [Fact]
    public void Rules_match_the_catalog()
    {
        var entries = Catalog.GetProperty("rules").EnumerateArray().ToArray();
        Assert.Equal(entries.Select(entry => entry.GetProperty("code").GetString()), RuleRegistry.Rules.Select(rule => rule.Code));
        foreach (var (rule, entry) in RuleRegistry.Rules.Zip(entries))
        {
            Assert.Equal(entry.GetProperty("name").GetString(), rule.Name);
            Assert.Equal(entry.GetProperty("principle").GetString(), rule.Principle);
            Assert.Equal(entry.GetProperty("severity").GetString(), rule.Severity);
            Assert.Equal(rule.Severity == "error" ? DiagnosticSeverity.Error : DiagnosticSeverity.Warning, rule.Descriptor.DefaultSeverity);
            Assert.Equal(entry.GetProperty("description").GetString(), rule.Descriptor.Description.ToString());

            var options = entry.GetProperty("options").EnumerateObject().ToArray();
            Assert.Equal(options.Select(option => option.Name), rule.Options.Keys);
            foreach (var option in options)
            {
                var value = option.Value.ValueKind == JsonValueKind.Object ? option.Value.GetProperty("csharp") : option.Value;
                var expected = value.ValueKind == JsonValueKind.Array
                    ? string.Join(", ", value.EnumerateArray().Select(item => item.GetString()))
                    : value.GetRawText();
                Assert.Equal(expected, rule.Options[option.Name].Default);
            }
        }
    }

    [Fact]
    public void Layers_match_the_catalog()
    {
        var layers = Catalog.GetProperty("settings").GetProperty("layers").EnumerateObject().Select(layer => (layer.Name, layer.Value.GetString()!));
        Assert.Equal(layers, Settings.DefaultLayers);
    }

    [Fact]
    public void Codes_and_names_are_unique_and_ordered()
    {
        var codes = RuleRegistry.Rules.Select(rule => rule.Code);
        Assert.Equal(Enumerable.Range(1, RuleRegistry.Rules.Count).Select(index => $"SOL{index:000}"), codes);
        Assert.Equal(RuleRegistry.Rules.Count, RuleRegistry.Rules.Select(rule => rule.Name).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void The_analyzer_supports_every_rule_and_the_settings_code()
    {
        var supported = new SolidAnalyzer().SupportedDiagnostics.Select(descriptor => descriptor.Id);
        Assert.Equal(RuleRegistry.Rules.Select(rule => rule.Code).Prepend("SOL000"), supported);
    }

    [Fact]
    public void The_eslint_and_python_plugins_have_the_same_rules()
    {
        var names = RuleRegistry.Rules.Select(rule => rule.Name).Order(StringComparer.Ordinal).ToArray();
        var eslint = Directory.EnumerateFiles(Repo.PathTo("docs", "eslint-plugin", "rules"), "*.md")
            .Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal);
        Assert.Equal(names, eslint);

        foreach (var rule in RuleRegistry.Rules)
        {
            var python = File.ReadLines(Repo.PathTo("docs", "python-plugin", "rules", rule.Name + ".md")).First();
            Assert.Equal($"# {rule.Code} {rule.Name}", python);
        }
    }

    [Fact]
    public void Every_rule_has_a_doc_and_tests()
    {
        foreach (var rule in RuleRegistry.Rules)
        {
            var doc = Repo.PathTo("docs", "csharp-analyzers", "rules", rule.Name + ".md");
            Assert.True(File.Exists(doc), $"missing {doc}");
            Assert.Equal($"# {rule.Code} {rule.Name}", File.ReadLines(doc).First());
            Assert.EndsWith(rule.Name + ".md", rule.Descriptor.HelpLinkUri, StringComparison.Ordinal);

            var tests = Repo.PathTo("packages", "csharp-analyzers", "tests", "SolidPrinciples.Analyzers.Tests", "Rules", rule.GetType().Name + "Tests.cs");
            Assert.True(File.Exists(tests), $"missing {tests}");
        }
    }

    [Fact]
    public void The_readme_lists_every_rule()
    {
        var readme = File.ReadAllText(Repo.PathTo("packages", "csharp-analyzers", "README.md"));
        var listed = ReadmeRow().Matches(readme).Select(match => (match.Groups[1].Value, match.Groups[2].Value));
        Assert.Equal(RuleRegistry.Rules.Select(rule => (rule.Code, rule.Name)), listed);
    }
}
