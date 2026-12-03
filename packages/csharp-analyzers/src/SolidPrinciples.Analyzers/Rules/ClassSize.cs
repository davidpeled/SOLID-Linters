using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL001: a class stays under a line and method budget.</summary>
internal sealed class ClassSize() : Rule(
    "SOL001",
    "class-size",
    "SRP",
    "warn",
    "Class is too large",
    "A class stays under a line and method budget, so it keeps one reason to change.")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = new Dictionary<string, OptionSpec>(StringComparer.Ordinal)
    {
        ["max_lines"] = new(OptionType.Int, "300"),
        ["max_methods"] = new(OptionType.Int, "20"),
    };

    public override void Check(FileContext context, RuleOptions options)
    {
        var maxLines = options.Int("max_lines");
        var maxMethods = options.Int("max_methods");
        foreach (var type in context.Index.Types)
        {
            if (type is InterfaceDeclarationSyntax)
            {
                continue;
            }

            var first = context.Tree.GetLineSpan(type.Keyword.Span).StartLinePosition.Line;
            var last = context.Tree.GetLineSpan(type.Span).EndLinePosition.Line;
            var lines = last - first + 1;
            if (lines > maxLines)
            {
                context.Report(this, type.Identifier, $"{type.Identifier.ValueText} is {lines} lines long (max {maxLines}). A class this size usually has more than one reason to change: split it by responsibility.");
            }

            var methods = type.Members.OfType<MethodDeclarationSyntax>().Select(method => method.Identifier.ValueText).Distinct(StringComparer.Ordinal).Count();
            if (methods > maxMethods)
            {
                context.Report(this, type.Identifier, $"{type.Identifier.ValueText} has {methods} methods (max {maxMethods}). Group them by the state they use and move each group to its own class.");
            }
        }
    }
}
