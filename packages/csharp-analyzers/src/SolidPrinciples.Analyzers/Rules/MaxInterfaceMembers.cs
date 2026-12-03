using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL007: an interface stays small.</summary>
internal sealed class MaxInterfaceMembers() : Rule(
    "SOL007",
    "max-interface-members",
    "ISP",
    "warn",
    "Interface has too many members",
    "An interface stays small, so clients depend only on the members they use.")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = new Dictionary<string, OptionSpec>(StringComparer.Ordinal)
    {
        ["max_members"] = new(OptionType.Int, "7"),
    };

    public override void Check(FileContext context, RuleOptions options)
    {
        var max = options.Int("max_members");
        foreach (var type in context.Index.Types)
        {
            if (type is not InterfaceDeclarationSyntax)
            {
                continue;
            }

            // Methods, properties, events and indexers the interface declares itself; overloads count once.
            var count = type.Members
                .Where(member => !Members.IsStatic(member))
                .SelectMany(Members.NamesOf)
                .Distinct(StringComparer.Ordinal)
                .Count();
            if (count > max)
            {
                context.Report(this, type.Identifier, $"{type.Identifier.ValueText} declares {count} members (max {max}). Clients that use a few of them still depend on all of them: split it into role interfaces.");
            }
        }
    }
}
