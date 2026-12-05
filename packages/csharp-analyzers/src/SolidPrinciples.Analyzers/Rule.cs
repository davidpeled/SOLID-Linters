using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace SolidPrinciples.Analyzers;

internal enum OptionType
{
    /// <summary>A whole number, at least 0.</summary>
    Int,

    /// <summary>A comma-separated list (a JSON array in `solid.config.json`).</summary>
    List,

    /// <summary>A list whose items are numbers (`-1, 0, 1`), checked when the settings load.</summary>
    NumberList,
}

/// <summary>An option a rule accepts, with its default as written in a `.globalconfig`.</summary>
internal sealed class OptionSpec(OptionType type, string defaultValue)
{
    public OptionType Type { get; } = type;

    public string Default { get; } = defaultValue;
}

/// <summary>A rule's options: the catalog defaults, overridden by `solid.config.json`, overridden by `solid.rules.&lt;rule&gt;.&lt;option&gt;`.</summary>
internal sealed class RuleOptions
{
    private readonly Dictionary<string, int> _ints = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IReadOnlyList<string>> _lists = new(StringComparer.Ordinal);

    public int Int(string name) => _ints[name];

    public IReadOnlyList<string> List(string name) => _lists[name];

    /// <summary>A number written in a setting (`0.5`, `-1`, `1e3`), or null when it is not one.</summary>
    public static double? ParseNumber(string text) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <param name="rule">The rule.</param>
    /// <param name="given">Option name to its value as text, and where the value came from (for messages).</param>
    /// <exception cref="ConfigException">An option is unknown or has a value of the wrong type.</exception>
    public static RuleOptions Resolve(Rule rule, IReadOnlyDictionary<string, (string Value, string Where)> given)
    {
        var options = new RuleOptions();
        foreach (var pair in rule.Options)
        {
            options.Set(pair.Key, pair.Value, pair.Value.Default, pair.Key);
        }

        foreach (var pair in given)
        {
            if (!rule.Options.TryGetValue(pair.Key, out var spec))
            {
                var allowed = rule.Options.Count == 0 ? "none" : string.Join(", ", rule.Options.Keys);
                throw new ConfigException($"{pair.Value.Where} is not an option of {rule.Name}. Options: severity, {allowed}.");
            }

            options.Set(pair.Key, spec, pair.Value.Value, pair.Value.Where);
        }

        return options;
    }

    private void Set(string name, OptionSpec spec, string value, string where)
    {
        if (spec.Type != OptionType.Int)
        {
            var items = Settings.ParseList(value);
            var notNumber = spec.Type == OptionType.NumberList ? items.FirstOrDefault(item => ParseNumber(item) is null) : null;
            if (notNumber is not null)
            {
                throw new ConfigException($"{where} must list numbers, and \"{notNumber}\" is not one.");
            }

            _lists[name] = items;
            return;
        }

        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number))
        {
            throw new ConfigException($"{where} must be a whole number, not \"{value}\".");
        }

        _ints[name] = number;
    }
}

/// <summary>One rule: its code, name, principle, default severity, options and check.</summary>
internal abstract class Rule
{
    public const string Category = "SolidPrinciples";
    private const string DocsUrl = "https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/";

    protected Rule(string code, string name, string principle, string severity, string title, string description)
    {
        Code = code;
        Name = name;
        Principle = principle;
        Severity = severity;
        Descriptor = new DiagnosticDescriptor(
            code,
            title,
            "{0}",
            Category,
            Settings.ToDiagnosticSeverity(severity),
            isEnabledByDefault: true,
            description: description,
            helpLinkUri: DocsUrl + name + ".md",
            customTags: [principle]);
    }

    public string Code { get; }

    /// <summary>The kebab-case name shared with the ESLint and Python plugins.</summary>
    public string Name { get; }

    /// <summary>SRP, OCP, LSP, ISP or DIP.</summary>
    public string Principle { get; }

    /// <summary>The catalog severity: `warn` or `error`.</summary>
    public string Severity { get; }

    public DiagnosticDescriptor Descriptor { get; }

    public virtual IReadOnlyDictionary<string, OptionSpec> Options { get; } = new Dictionary<string, OptionSpec>();

    public abstract void Check(FileContext context, RuleOptions options);

    /// <summary>The options `no-unsupported-override` and `no-empty-implementation` share (catalog/rules.json, C# defaults).</summary>
    protected static Dictionary<string, OptionSpec> UnsupportedOptions() => new(StringComparer.Ordinal)
    {
        ["exceptions"] = new(OptionType.List, "NotImplementedException, NotSupportedException, PlatformNotSupportedException"),
        ["messages"] = new(OptionType.List, "not implemented, not yet implemented, not supported, unsupported"),
    };
}
