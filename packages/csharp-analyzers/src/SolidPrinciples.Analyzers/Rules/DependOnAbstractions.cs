using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL009: high-level layers do not depend on concrete low-level layers.</summary>
internal sealed class DependOnAbstractions() : Rule(
    "SOL009",
    "depend-on-abstractions",
    "DIP",
    "error",
    "High-level code depends on a concrete layer",
    "High-level layers (domain, application) do not depend on concrete low-level layers (infrastructure, presentation).")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = new Dictionary<string, OptionSpec>(StringComparer.Ordinal)
    {
        ["abstract_layers"] = new(OptionType.List, "domain, application"),
        ["concrete_layers"] = new(OptionType.List, "infrastructure, presentation"),
    };

    public override void Check(FileContext context, RuleOptions options)
    {
        var from = context.Layer;
        if (from is null || !options.List("abstract_layers").Contains(from, StringComparer.Ordinal))
        {
            return;
        }

        var concrete = new HashSet<string>(options.List("concrete_layers"), StringComparer.Ordinal);
        var reported = new HashSet<string>(StringComparer.Ordinal);

        foreach (var directive in context.Index.Usings)
        {
            var ns = directive.Name is null ? null : Plain(directive.Name);
            if (ns is not null && Layers.ClassifyNamespace(ns, context.Settings) is { } to && concrete.Contains(to) && reported.Add(ns))
            {
                // An alias or `using static` names a type: its namespace is covered too.
                if (directive.Name is QualifiedNameSyntax qualified)
                {
                    reported.Add(Plain(qualified.Left));
                }

                Report(context, directive, from, to, "imports", ns);
            }
        }

        foreach (var qualified in context.Index.QualifiedNames)
        {
            var ns = Plain(qualified.Left);
            if (Layers.ClassifyNamespace(ns, context.Settings) is { } to && concrete.Contains(to) && reported.Add(ns))
            {
                Report(context, qualified, from, to, "uses", Plain(qualified));
            }
        }

        // Only names that some type in this compilation has can bind to a type declared in a concrete layer.
        var typeNames = context.Model.Compilation.Assembly.TypeNames;
        foreach (var name in context.Index.Names)
        {
            if (!typeNames.Contains(name.Identifier.ValueText))
            {
                continue;
            }

            var symbol = context.Model.GetSymbolInfo(name, context.CancellationToken).Symbol;
            if (symbol is not INamedTypeSymbol type)
            {
                continue;
            }

            type = type.OriginalDefinition;
            var ns = type.ContainingNamespace.ToDisplayString();
            var display = type.ToDisplayString();
            if (reported.Contains(ns) || reported.Contains(display) || context.LayerOf(type) is not { } to || !concrete.Contains(to))
            {
                continue;
            }

            reported.Add(display);
            Report(context, name, from, to, "uses", display);
        }
    }

    /// <summary>`Billing.Infrastructure` for `global::Billing.Infrastructure`.</summary>
    private static string Plain(NameSyntax name)
    {
        var text = name.ToString();
        return text.StartsWith("global::", StringComparison.Ordinal) ? text.Substring("global::".Length) : text;
    }

    private void Report(FileContext context, SyntaxNode node, string from, string to, string verb, string what) =>
        context.Report(this, node, $"{from} code {verb} {to} code (`{what}`). High-level policy must not depend on details: declare the abstraction it needs in the {from} layer and let {to} implement it.");
}
