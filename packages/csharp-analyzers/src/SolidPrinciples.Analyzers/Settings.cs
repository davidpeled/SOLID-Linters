using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace SolidPrinciples.Analyzers;

/// <summary>A `solid.*` key or `solid.config.json` holds a value the analyzer cannot use.</summary>
internal sealed class ConfigException(string message) : Exception(message);

/// <summary>
/// Project settings. Each value comes from, in increasing order of precedence: the defaults (catalog/rules.json),
/// the nearest `solid.config.json` (shared with the ESLint and Python plugins, passed in as an additional file),
/// and `solid.*` keys in the analyzer config (`.globalconfig`).
/// </summary>
internal sealed class Settings
{
    public const string Prefix = "solid.";
    public const string ProjectDirKey = "build_property.projectdir";
    public const string SharedConfigFile = "solid.config.json";

    /// <summary>Layer name to folder (catalog/rules.json `settings.layers`).</summary>
    public static readonly IReadOnlyList<(string Name, string Folder)> DefaultLayers =
    [
        ("domain", "domain"),
        ("application", "application"),
        ("infrastructure", "infrastructure"),
        ("presentation", "presentation"),
    ];

    private static readonly string[] Severities = ["off", "warn", "error"];

    private Settings(
        string? root,
        IReadOnlyDictionary<string, string> layers,
        IReadOnlyDictionary<string, RuleOptions> rules,
        IReadOnlyDictionary<string, string> severities,
        string? sharedConfig)
    {
        Root = root;
        LayersByFolder = layers;
        Rules = rules;
        RuleSeverities = severities;
        SharedConfig = sharedConfig;
    }

    /// <summary>Absolute folder (with `/` separators, no trailing slash) layer folders are searched under; null searches the whole path.</summary>
    public string? Root { get; }

    /// <summary>Normalized folder to layer name.</summary>
    public IReadOnlyDictionary<string, string> LayersByFolder { get; }

    public IReadOnlyDictionary<string, RuleOptions> Rules { get; }

    /// <summary>Rule name to `off`, `warn` or `error`.</summary>
    public IReadOnlyDictionary<string, string> RuleSeverities { get; }

    /// <summary>The `solid.config.json` the settings were read from, if any.</summary>
    public string? SharedConfig { get; }

    /// <summary>Path to layer, so the rules share one classification per file.</summary>
    public ConcurrentDictionary<string, string?> FileCache { get; } = new(StringComparer.Ordinal);

    /// <summary>Namespace to layer.</summary>
    public ConcurrentDictionary<string, string?> NamespaceCache { get; } = new(StringComparer.Ordinal);

    public string? LayerOfFolder(string folder) =>
        LayersByFolder.TryGetValue(Names.Normalize(folder), out var layer) ? layer : null;

    public RuleOptions OptionsFor(Rule rule) => Rules[rule.Name];

    public string SeverityOf(Rule rule) => RuleSeverities[rule.Name];

    public static DiagnosticSeverity ToDiagnosticSeverity(string severity) =>
        severity == "error" ? DiagnosticSeverity.Error : DiagnosticSeverity.Warning;

    /// <summary>Resolves the `solid.*` keys and the shared config (possibly none) against the defaults.</summary>
    /// <exception cref="ConfigException">A key is unknown or a value cannot be used.</exception>
    public static Settings Load(AnalyzerConfigOptions options, IEnumerable<AdditionalText> additionalFiles, IReadOnlyList<Rule> rules)
    {
        var raw = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in options.Keys)
        {
            var lower = key.ToLowerInvariant();
            if (lower.StartsWith(Prefix, StringComparison.Ordinal) && options.TryGetValue(key, out var value))
            {
                raw[lower.Substring(Prefix.Length)] = value.Trim();
            }
        }

        options.TryGetValue(ProjectDirKey, out var projectDir);
        var shared = additionalFiles.FirstOrDefault(file =>
            string.Equals(Path.GetFileName(file.Path), SharedConfigFile, StringComparison.OrdinalIgnoreCase));
        return shared is null
            ? Build(raw, projectDir, null, null, rules)
            : Build(raw, projectDir, shared.Path, shared.GetText()?.ToString(), rules);
    }

    /// <summary>Resolves settings from keys without the `solid.` prefix and the text of a shared config.</summary>
    public static Settings Build(
        IReadOnlyDictionary<string, string> raw,
        string? projectDir,
        string? sharedPath,
        string? sharedText,
        IReadOnlyList<Rule> rules)
    {
        var layers = DefaultLayers.ToDictionary(layer => layer.Name, layer => (string?)layer.Folder, StringComparer.Ordinal);
        var ruleValues = rules.ToDictionary(
            rule => rule.Name,
            _ => new Dictionary<string, (string Value, string Where)>(StringComparer.Ordinal),
            StringComparer.Ordinal);

        var useShared = !raw.TryGetValue("shared_config", out var useSharedSetting) || ParseBool(useSharedSetting, "solid.shared_config");
        if (!useShared || sharedText is null)
        {
            sharedPath = null;
        }
        else
        {
            ReadShared(sharedPath ?? SharedConfigFile, sharedText, layers, ruleValues);
        }

        foreach (var pair in raw.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            var key = pair.Key;
            if (key is "root" or "shared_config")
            {
                continue;
            }

            if (key.StartsWith("layers.", StringComparison.Ordinal) && key.Length > "layers.".Length && key.IndexOf('.', "layers.".Length) < 0)
            {
                layers[key.Substring("layers.".Length)] = LayerFolder(pair.Value, $"solid.{key}");
                continue;
            }

            if (TrySplitRule(key, out var ruleName, out var option))
            {
                if (!ruleValues.TryGetValue(ruleName, out var values))
                {
                    throw UnknownRule($"solid.rules.{ruleName}", ruleValues.Keys);
                }

                values[option] = (pair.Value, $"solid.{key}");
                continue;
            }

            throw new ConfigException($"solid.{key} is not a known setting. Known: solid.root, solid.shared_config, solid.layers.<layer>, solid.rules.<rule>.<option>.");
        }

        var options = new Dictionary<string, RuleOptions>(StringComparer.Ordinal);
        var severities = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var rule in rules)
        {
            var values = ruleValues[rule.Name];
            var severity = rule.Severity;
            if (values.TryGetValue("severity", out var given))
            {
                severity = given.Value.ToLowerInvariant();
                if (Array.IndexOf(Severities, severity) < 0)
                {
                    throw new ConfigException($"{given.Where} must be off, warn or error, not \"{given.Value}\".");
                }

                values.Remove("severity");
            }

            severities[rule.Name] = severity;
            options[rule.Name] = RuleOptions.Resolve(rule, values);
        }

        var byFolder = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var layer in layers.OrderBy(layer => layer.Key, StringComparer.Ordinal))
        {
            if (layer.Value is not null)
            {
                byFolder[Names.Normalize(layer.Value)] = layer.Key;
            }
        }

        var root = ResolveRoot(raw.TryGetValue("root", out var rootSetting) ? rootSetting : null, projectDir);
        return new Settings(root, byFolder, options, severities, sharedPath);
    }

    public static IReadOnlyList<string> ParseList(string value) =>
        value.Split(',').Select(item => item.Trim()).Where(item => item.Length > 0).ToArray();

    public static bool ParseBool(string value, string key) => value.ToLowerInvariant() switch
    {
        "true" => true,
        "false" => false,
        _ => throw new ConfigException($"{key} must be true or false, not \"{value}\"."),
    };

    private static void ReadShared(
        string path,
        string text,
        Dictionary<string, string?> layers,
        Dictionary<string, Dictionary<string, (string Value, string Where)>> ruleValues)
    {
        object? data;
        try
        {
            data = Json.Parse(text);
        }
        catch (FormatException error)
        {
            throw new ConfigException($"{path} is not valid JSON: {error.Message}.");
        }

        if (data is not Dictionary<string, object?> root)
        {
            throw new ConfigException($"{path} must hold a JSON object.");
        }

        foreach (var pair in root)
        {
            switch (pair.Key)
            {
                case "$schema":
                    break;
                case "layers":
                    foreach (var layer in Table(pair.Value, $"{path}: layers"))
                    {
                        layers[layer.Key] = layer.Value switch
                        {
                            false => null,
                            string folder when folder.Length > 0 => folder,
                            _ => throw new ConfigException($"{path}: layers.{layer.Key} must be a folder name or false."),
                        };
                    }

                    break;
                case "rules":
                    foreach (var rule in Table(pair.Value, $"{path}: rules"))
                    {
                        if (!ruleValues.TryGetValue(rule.Key, out var values))
                        {
                            throw UnknownRule($"{path}: rules.{rule.Key}", ruleValues.Keys);
                        }

                        var where = $"{path}: rules.{rule.Key}";
                        if (rule.Value is string severity)
                        {
                            values["severity"] = (severity, where);
                            continue;
                        }

                        foreach (var option in Table(rule.Value, where))
                        {
                            values[option.Key] = (JsonValueText(option.Value, $"{where}.{option.Key}"), $"{where}.{option.Key}");
                        }
                    }

                    break;
                default:
                    throw new ConfigException($"{path} has an unknown key: {pair.Key}. Allowed: $schema, layers, rules.");
            }
        }
    }

    private static Dictionary<string, object?> Table(object? value, string where) =>
        value as Dictionary<string, object?> ?? throw new ConfigException($"{where} must be an object.");

    /// <summary>A JSON option value in `.globalconfig` form: `40`, `a, b`, `true`.</summary>
    private static string JsonValueText(object? value, string where) => value switch
    {
        string text => text,
        bool flag => flag ? "true" : "false",
        double number when number >= 0 && Math.Floor(number) == number => number.ToString("0", CultureInfo.InvariantCulture),
        List<object?> items when items.All(item => item is string) => string.Join(", ", items.Cast<string>()),
        _ => throw new ConfigException($"{where} must be a whole number, a boolean or a list of strings."),
    };

    private static string? LayerFolder(string value, string key)
    {
        if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return value.Length > 0 ? value : throw new ConfigException($"{key} must be a folder name or false.");
    }

    private static ConfigException UnknownRule(string key, IEnumerable<string> rules) =>
        new($"{key} is not a rule. Rules: {string.Join(", ", rules)}.");

    /// <summary>Splits `rules.class-size.max_lines` into `class-size` and `max_lines`.</summary>
    private static bool TrySplitRule(string key, out string rule, out string option)
    {
        rule = option = "";
        const string RulesPrefix = "rules.";
        if (!key.StartsWith(RulesPrefix, StringComparison.Ordinal))
        {
            return false;
        }

        var tail = key.Substring(RulesPrefix.Length);
        var dot = tail.IndexOf('.');
        if (dot <= 0 || dot == tail.Length - 1)
        {
            throw new ConfigException($"solid.{key} needs a rule and an option, as in solid.rules.<rule>.<option>.");
        }

        rule = tail.Substring(0, dot);
        option = tail.Substring(dot + 1);
        return true;
    }

    private static string? ResolveRoot(string? root, string? projectDir)
    {
        if (string.IsNullOrWhiteSpace(projectDir))
        {
            return root is null ? null : Names.TrimPath(root);
        }

        var project = projectDir!.Replace('\\', '/').TrimEnd('/');
        if (root is null)
        {
            var slash = project.LastIndexOf('/');
            return slash <= 0 ? null : project.Substring(0, slash);
        }

        var combined = Path.IsPathRooted(root) ? root : project + "/" + root;
        return Names.TrimPath(Names.CollapseDots(combined.Replace('\\', '/')));
    }
}
