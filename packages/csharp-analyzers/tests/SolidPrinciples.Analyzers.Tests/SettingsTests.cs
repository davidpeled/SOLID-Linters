using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using SolidPrinciples.Analyzers.Rules;
using Xunit;

namespace SolidPrinciples.Analyzers.Tests;

public class SettingsTests
{
    private const string BigClass = "namespace Billing.Application; public class Report { public void A() { } public void B() { } public void C() { } }";

    private static Settings Build(IReadOnlyDictionary<string, string>? raw = null, string? shared = null, string? projectDir = Analyze.ProjectDir) =>
        Settings.Build(raw ?? new Dictionary<string, string>(), projectDir, "/repo/solid.config.json", shared, RuleRegistry.Rules);

    private static Rule RuleNamed(string name) => RuleRegistry.Rules.Single(rule => rule.Name == name);

    [Fact]
    public void Defaults_come_from_the_catalog()
    {
        var settings = Build();
        Assert.Equal("/repo/src", settings.Root);
        Assert.Null(settings.SharedConfig);
        Assert.Equal(300, settings.OptionsFor(RuleNamed("class-size")).Int("max_lines"));
        Assert.Equal("error", settings.SeverityOf(RuleNamed("depend-on-abstractions")));
        Assert.Equal("domain", settings.LayerOfFolder("Domain"));
        Assert.Equal("application", settings.LayerOfFolder("application"));
    }

    [Fact]
    public void The_shared_config_is_overridden_by_globalconfig_keys()
    {
        const string Shared = """
            {
              "$schema": "../catalog/config.schema.json",
              "layers": { "infrastructure": "Adapters", "presentation": false, "shared": "Kernel" },
              "rules": {
                "class-size": { "severity": "error", "max_lines": 40, "max_methods": 5 },
                "class-cohesion": "off",
                "no-type-switch": { "discriminants": ["Kind", "Type"] }
              }
            }
            """;
        var settings = Build(Analyze.Settings(("rules.class-size.max_methods", "2"), ("rules.class-size.severity", "WARN")), Shared);
        Assert.Equal("/repo/solid.config.json", settings.SharedConfig);
        var size = settings.OptionsFor(RuleNamed("class-size"));
        Assert.Equal((40, 2), (size.Int("max_lines"), size.Int("max_methods")));
        Assert.Equal("warn", settings.SeverityOf(RuleNamed("class-size")));
        Assert.Equal("off", settings.SeverityOf(RuleNamed("class-cohesion")));
        Assert.Equal(["Kind", "Type"], settings.OptionsFor(RuleNamed("no-type-switch")).List("discriminants"));
        Assert.Equal("infrastructure", settings.LayerOfFolder("adapters"));
        Assert.Null(settings.LayerOfFolder("Infrastructure"));
        Assert.Null(settings.LayerOfFolder("Presentation"));
        Assert.Equal("shared", settings.LayerOfFolder("Kernel"));
    }

    [Fact]
    public void Shared_config_true_reads_it_and_only_solid_config_json_counts()
    {
        Assert.Equal("off", Build(Analyze.Settings(("shared_config", "TRUE")), "{ \"rules\": { \"class-size\": { \"severity\": \"off\" } } }").SeverityOf(RuleNamed("class-size")));
        Assert.Throws<ConfigException>(() => Settings.Build(new Dictionary<string, string>(), null, null, "{", RuleRegistry.Rules));
        var problems = Analyze.Files([("Application/Report.cs", BigClass)], sharedConfig: "{", sharedConfigPath: "/repo/other.json");
        Assert.DoesNotContain(problems, problem => problem.Id == "SOL000");
    }

    [Fact]
    public void A_root_of_slash_covers_every_absolute_path()
    {
        var problems = Analyze.Files(
            [("Infrastructure/Db.cs", "namespace Billing.Infrastructure; public sealed class Db { }"), ("Application/Service.cs", "namespace Billing.Application; public sealed class Service(Billing.Infrastructure.Db db) { public object Db { get; } = db; }")],
            Analyze.Settings(("solid.root", "/")));
        Assert.Equal(["SOL009"], problems.Codes());
    }

    [Fact]
    public void The_shared_config_can_be_ignored_and_layers_set_back()
    {
        var settings = Build(Analyze.Settings(("shared_config", "false")), "{ \"rules\": { \"class-size\": \"off\" } }");
        Assert.Null(settings.SharedConfig);
        Assert.Equal("warn", settings.SeverityOf(RuleNamed("class-size")));

        settings = Build(Analyze.Settings(("layers.presentation", "Api")), "{ \"layers\": { \"presentation\": false } }");
        Assert.Equal("presentation", settings.LayerOfFolder("api"));
    }

    [Theory]
    [InlineData(null, "/repo/src/Billing/", "/repo/src")]
    [InlineData("..", "/repo/src/Billing/", "/repo/src")]
    [InlineData(".", "C:\\repo\\src\\Billing\\", "C:/repo/src/Billing")]
    [InlineData("/abs/", "/repo/src/Billing/", "/abs")]
    [InlineData("lib/", null, "lib")]
    [InlineData(null, null, null)]
    [InlineData(null, "/Billing/", null)]
    [InlineData("/", "/repo/src/Billing/", "")]
    public void The_root_defaults_to_the_folder_above_the_project(string? root, string? projectDir, string? expected)
    {
        var raw = root is null ? null : Analyze.Settings(("root", root));
        Assert.Equal(expected, Build(raw, projectDir: projectDir).Root);
    }

    [Theory]
    [InlineData("bogus", "1", "solid.bogus is not a known setting")]
    [InlineData("layers.domain.folder", "x", "solid.layers.domain.folder is not a known setting")]
    [InlineData("layers.domain", "", "solid.layers.domain must be a folder name or false")]
    [InlineData("rules.class-size", "1", "solid.rules.class-size needs a rule and an option")]
    [InlineData("rules.nope.x", "1", "solid.rules.nope is not a rule. Rules: class-size,")]
    [InlineData("rules.class-size.max_line", "1", "solid.rules.class-size.max_line is not an option of class-size. Options: severity, max_lines, max_methods.")]
    [InlineData("rules.consistent-override-signature.x", "1", "Options: severity, none.")]
    [InlineData("rules.class-size.max_lines", "-3", "solid.rules.class-size.max_lines must be a whole number, not \"-3\"")]
    [InlineData("rules.class-size.severity", "loud", "solid.rules.class-size.severity must be off, warn or error")]
    [InlineData("shared_config", "maybe", "solid.shared_config must be true or false")]
    public void Invalid_keys_are_errors(string key, string value, string message)
    {
        var error = Assert.Throws<ConfigException>(() => Build(Analyze.Settings((key, value))));
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{", "/repo/solid.config.json is not valid JSON: expected a property name at character 2.")]
    [InlineData("[]", "must hold a JSON object")]
    [InlineData("{ \"extends\": 1 }", "has an unknown key: extends. Allowed: $schema, layers, rules.")]
    [InlineData("{ \"layers\": [] }", "/repo/solid.config.json: layers must be an object")]
    [InlineData("{ \"layers\": { \"domain\": 1 } }", "layers.domain must be a folder name or false")]
    [InlineData("{ \"layers\": { \"domain\": \"\" } }", "layers.domain must be a folder name or false")]
    [InlineData("{ \"rules\": { \"nope\": \"off\" } }", "/repo/solid.config.json: rules.nope is not a rule")]
    [InlineData("{ \"rules\": { \"class-size\": 3 } }", "rules.class-size must be an object")]
    [InlineData("{ \"rules\": { \"class-size\": { \"max_lines\": 1.5 } } }", "rules.class-size.max_lines must be a whole number, a boolean or a list of strings")]
    [InlineData("{ \"rules\": { \"class-size\": { \"max_lines\": [1] } } }", "must be a whole number, a boolean or a list of strings")]
    [InlineData("{ \"rules\": { \"class-size\": { \"max_lines\": true } } }", "rules.class-size.max_lines must be a whole number, not \"true\"")]
    [InlineData("{ \"rules\": { \"class-size\": { \"max_lines\": \"x\" } } }", "must be a whole number, not \"x\"")]
    [InlineData("{ \"rules\": { \"class-size\": { \"max_lines\": false } } }", "must be a whole number, not \"false\"")]
    [InlineData("{ \"rules\": { \"class-size\": { \"severity\": \"loud\" } } }", "rules.class-size.severity must be off, warn or error")]
    public void Invalid_shared_configs_are_errors(string json, string message)
    {
        var error = Assert.Throws<ConfigException>(() => Build(shared: json));
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Config_errors_are_reported_as_SOL000_on_every_file()
    {
        var problems = Analyze.Files(
            [("Application/A.cs", "namespace Billing.Application; class A { }"), ("Application/B.cs", "namespace Billing.Application; class B { }")],
            Analyze.Settings(("solid.bogus", "1")));
        Assert.Equal(["SOL000 1:1", "SOL000 1:1"], problems.Brief());
        Assert.Equal(DiagnosticSeverity.Error, problems[0].Severity);
    }

    [Fact]
    public void Severities_apply_and_off_turns_a_rule_off()
    {
        var small = ("solid.rules.class-size.max_methods", "2");
        Assert.Equal(DiagnosticSeverity.Warning, Analyze.Code(BigClass, Analyze.Settings(small)).Single().Severity);
        Assert.Equal(DiagnosticSeverity.Error, Analyze.Code(BigClass, Analyze.Settings(small, ("solid.rules.class-size.severity", "error"))).Single().Severity);
        Assert.Empty(Analyze.Code(BigClass, Analyze.Settings(small, ("solid.rules.class-size.severity", "off"))));

        var allOff = RuleRegistry.Rules.Select(rule => ($"solid.rules.{rule.Name}.severity", "off")).ToArray();
        Assert.Empty(Analyze.Code(BigClass, Analyze.Settings([.. allOff, small])));
    }

    [Fact]
    public void The_shared_config_reaches_the_analyzer_as_an_additional_file()
    {
        var problems = Analyze.File("Application/Report.cs", BigClass, sharedConfig: "{ \"rules\": { \"class-size\": { \"severity\": \"error\", \"max_methods\": 2 } } }");
        Assert.Equal(DiagnosticSeverity.Error, problems.Single().Severity);
        var other = Analyze.Files([("Application/Report.cs", BigClass)], sharedConfig: "{ \"rules\": { \"class-size\": { \"max_methods\": 2 } } }", sharedConfigPath: "/repo/other.json");
        Assert.Empty(other);
    }

    [Theory]
    [InlineData("Application/ReportTests.cs")]
    [InlineData("Application/ReportTest.cs")]
    [InlineData("../Billing.Tests/Application/Report.cs")]
    [InlineData("Application/obj/Report.cs")]
    public void Test_files_and_build_output_are_skipped(string path) =>
        Assert.Empty(Analyze.File(path, BigClass, Analyze.Settings(("solid.rules.class-size.max_methods", "2"))));

    [Fact]
    public void Files_outside_the_root_still_get_the_class_rules_but_no_layer()
    {
        var settings = Build();
        Assert.Null(Layers.ClassifyFile("/elsewhere/Domain/X.cs", settings));
        Assert.Equal("domain", Layers.ClassifyFile("/repo/src/Billing/Domain/X.cs", settings));
        Assert.Equal("domain", Layers.ClassifyFile("/repo/src/Billing.Domain/X.cs", settings));
        Assert.Equal("domain", Layers.ClassifyFile("/repo/src/Billing/Infrastructure/Billing/Domain/X.cs", settings));
        Assert.Null(Layers.ClassifyFile("/repo/src/Billing/Main.cs", settings));
        Assert.False(Layers.IsTestFile("/home/tests/repo/src/Billing/X.cs", settings));
        Assert.True(Layers.IsTestFile("/home/tests/X.cs", Build(projectDir: null)));
        Assert.Equal("infrastructure", Layers.ClassifyNamespace("Billing.Infrastructure.Db", settings));
        Assert.Null(Layers.ClassifyNamespace("System.IO", settings));
    }
}
