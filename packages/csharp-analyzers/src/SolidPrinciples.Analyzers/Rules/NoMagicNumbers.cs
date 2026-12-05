using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL010: numbers that carry meaning are named.</summary>
internal sealed class NoMagicNumbers() : Rule(
    "SOL010",
    "no-magic-numbers",
    "OCP",
    "warn",
    "Magic number",
    "Numbers that carry meaning are named (a constant, an enum member, a setting) instead of written inline, so a change of policy edits one definition.")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = new Dictionary<string, OptionSpec>(StringComparer.Ordinal)
    {
        ["ignored_numbers"] = new(OptionType.NumberList, "-1, 0, 1"),
    };

    public override void Check(FileContext context, RuleOptions options)
    {
        var ignored = new HashSet<double>(options.List("ignored_numbers").Select(item => RuleOptions.ParseNumber(item)!.Value));
        foreach (var literal in context.Index.Literals)
        {
            if (!literal.IsKind(SyntaxKind.NumericLiteralExpression))
            {
                continue;
            }

            var value = Convert.ToDouble(literal.Token.Value, CultureInfo.InvariantCulture);
            ExpressionSyntax node = literal;
            if (literal.Parent is PrefixUnaryExpressionSyntax minus && minus.IsKind(SyntaxKind.UnaryMinusExpression))
            {
                node = minus;
                value = -value;
            }

            if (!ignored.Contains(value) && !IsNamed(node))
            {
                context.Report(this, node, $"Magic number {node}. Name it (a constant, an enum member or a setting) so its meaning is clear and a change of policy edits one definition.");
            }
        }
    }

    /// <summary>Whether the number is the whole value of a named binding, a default value, or inside a constant definition.</summary>
    private static bool IsNamed(ExpressionSyntax node)
    {
        SyntaxNode child = node;
        var whole = true;
        for (var parent = node.Parent; parent is not null; child = parent, parent = parent.Parent)
        {
            switch (parent)
            {
                case ParenthesizedExpressionSyntax or CastExpressionSyntax or CheckedExpressionSyntax or EqualsValueClauseSyntax:
                    continue;
                case AttributeArgumentSyntax or EnumMemberDeclarationSyntax or ParameterSyntax:
                    return true;
                case VariableDeclaratorSyntax declarator:
                    return whole || IsConstant(declarator);
                case PropertyDeclarationSyntax or ArrowExpressionClauseSyntax { Parent: PropertyDeclarationSyntax }:
                    return whole;
                case AnonymousFunctionExpressionSyntax or StatementSyntax or MemberDeclarationSyntax or ArrowExpressionClauseSyntax:
                    return false;
            }

            whole = false;
        }

        return false;
    }

    /// <summary>A `const` field or local, or a `readonly` field.</summary>
    private static bool IsConstant(VariableDeclaratorSyntax declarator) => declarator.Parent?.Parent switch
    {
        FieldDeclarationSyntax field => field.Modifiers.Any(SyntaxKind.ConstKeyword) || field.Modifiers.Any(SyntaxKind.ReadOnlyKeyword),
        LocalDeclarationStatementSyntax local => local.IsConst,
        _ => false,
    };
}
