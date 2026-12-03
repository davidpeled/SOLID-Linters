using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL003: a constructor takes at most a handful of dependencies.</summary>
internal sealed class ConstructorDependencies() : Rule(
    "SOL003",
    "constructor-dependencies",
    "SRP",
    "warn",
    "Constructor takes too many dependencies",
    "A constructor takes at most a handful of dependencies; more means the class does too much.")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = new Dictionary<string, OptionSpec>(StringComparer.Ordinal)
    {
        ["max_dependencies"] = new(OptionType.Int, "5"),
    };

    public override void Check(FileContext context, RuleOptions options)
    {
        var max = options.Int("max_dependencies");
        foreach (var type in context.Index.Types)
        {
            // Records are data shapes: their parameters are fields, not collaborators.
            if (type is not (ClassDeclarationSyntax or StructDeclarationSyntax))
            {
                continue;
            }

            var name = type.Identifier.ValueText;
            if (type.ParameterList is { } primary && primary.Parameters.Count > max)
            {
                Report(context, type.Identifier, name, primary.Parameters.Count, max);
            }

            foreach (var constructor in type.Members.OfType<ConstructorDeclarationSyntax>())
            {
                if (!Members.IsStatic(constructor) && constructor.ParameterList.Parameters.Count > max)
                {
                    Report(context, constructor.Identifier, name, constructor.ParameterList.Parameters.Count, max);
                }
            }
        }
    }

    private void Report(FileContext context, SyntaxToken at, string name, int count, int max) =>
        context.Report(this, at, $"{name} takes {count} constructor dependencies (max {max}). A class that needs this many collaborators usually has more than one responsibility.");
}
