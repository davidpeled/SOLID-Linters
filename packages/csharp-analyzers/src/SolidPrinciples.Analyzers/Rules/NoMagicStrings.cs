using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL011: code does not branch on string literals.</summary>
internal sealed class NoMagicStrings() : Rule(
    "SOL011",
    "no-magic-strings",
    "OCP",
    "warn",
    "Magic string",
    "Code does not branch on string literals (comparisons, case labels); the values it branches on are named once as constants or an enum.")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = new Dictionary<string, OptionSpec>(StringComparer.Ordinal)
    {
        ["ignored_strings"] = new(OptionType.List, string.Empty),
    };

    public override void Check(FileContext context, RuleOptions options)
    {
        var ignored = new HashSet<string>(options.List("ignored_strings"), StringComparer.Ordinal);
        foreach (var literal in context.Index.Literals)
        {
            if (!literal.IsKind(SyntaxKind.StringLiteralExpression))
            {
                continue;
            }

            var value = literal.Token.ValueText;
            if (value.Length > 0 && !ignored.Contains(value) && DecidesBranch(literal))
            {
                context.Report(this, literal, $"Magic string \"{value}\" decides a branch. Name it once (a constant or an enum) so a typo is a compile error and a new value is a change in one place.");
            }
        }
    }

    /// <summary>An operand of `==` or `!=`, a `case` label, a constant pattern, or the argument of an `Equals` call.</summary>
    private static bool DecidesBranch(LiteralExpressionSyntax literal)
    {
        var parent = literal.Parent;
        while (parent is ParenthesizedExpressionSyntax)
        {
            parent = parent.Parent;
        }

        return parent switch
        {
            BinaryExpressionSyntax binary => binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression),
            CaseSwitchLabelSyntax or ConstantPatternSyntax => true,
            ArgumentSyntax { Parent.Parent: InvocationExpressionSyntax call } => IsEquals(call.Expression),
            _ => false,
        };
    }

    private static bool IsEquals(ExpressionSyntax callee) => callee switch
    {
        MemberAccessExpressionSyntax member => member.Name.Identifier.ValueText == "Equals",
        IdentifierNameSyntax name => name.Identifier.ValueText == "Equals",
        _ => false,
    };
}
