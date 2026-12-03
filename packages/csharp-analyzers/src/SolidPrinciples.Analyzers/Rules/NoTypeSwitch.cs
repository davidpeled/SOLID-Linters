using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL004: no if/else or switch ladders over the runtime type of a value.</summary>
internal sealed class NoTypeSwitch() : Rule(
    "SOL004",
    "no-type-switch",
    "OCP",
    "warn",
    "Branching on the type of a value",
    "No if/else or switch ladders over the runtime type of a value; use polymorphism so new types need no edits here.")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = new Dictionary<string, OptionSpec>(StringComparer.Ordinal)
    {
        ["min_branches"] = new(OptionType.Int, "3"),
        ["discriminants"] = new(OptionType.List, ""),
    };

    public override void Check(FileContext context, RuleOptions options)
    {
        var minimum = options.Int("min_branches");
        var discriminants = options.List("discriminants");
        foreach (var node in context.Index.Ifs)
        {
            if (node.Parent is ElseClauseSyntax)
            {
                continue;
            }

            var subjects = new List<string>();
            for (IfStatementSyntax? current = node; current is not null; current = current.Else?.Statement as IfStatementSyntax)
            {
                if (TestedSubject(context, current.Condition, discriminants) is { } subject)
                {
                    subjects.Add(subject);
                }
            }

            var (largest, count) = subjects
                .GroupBy(text => text, StringComparer.Ordinal)
                .Select(group => (group.Key, group.Count()))
                .OrderByDescending(group => group.Item2)
                .FirstOrDefault();
            if (count >= minimum)
            {
                context.Report(this, node.IfKeyword, Message("if/else chain", largest, count));
            }
        }

        foreach (var node in context.Index.SwitchStatements)
        {
            var byValue = IsDiscriminant(node.Expression, discriminants);
            var count = node.Sections.Count(section => section.Labels.Any(label => label switch
            {
                CasePatternSwitchLabelSyntax pattern => byValue ? IsValuePattern(pattern.Pattern) : IsTypePattern(context, pattern.Pattern),
                CaseSwitchLabelSyntax value => byValue || NamesAType(context, value.Value),
                _ => false,
            }));
            if (count >= minimum)
            {
                context.Report(this, node.SwitchKeyword, Message("switch", node.Expression.ToString(), count));
            }
        }

        foreach (var node in context.Index.SwitchExpressions)
        {
            var byValue = IsDiscriminant(node.GoverningExpression, discriminants);
            var count = node.Arms.Count(arm => byValue ? IsValuePattern(arm.Pattern) : IsTypePattern(context, arm.Pattern));
            if (count >= minimum)
            {
                context.Report(this, node.SwitchKeyword, Message("switch expression", node.GoverningExpression.ToString(), count));
            }
        }
    }

    private static string Message(string statement, string subject, int count) =>
        $"This {statement} branches on the type of `{subject}` {count} times. Every new type means editing it again: move the behaviour into the types (a method, a strategy or a lookup table).";

    /// <summary>The value whose type a condition tests, as source text, or null when it is no type test.</summary>
    private static string? TestedSubject(FileContext context, ExpressionSyntax condition, IReadOnlyList<string> discriminants)
    {
        switch (condition)
        {
            case ParenthesizedExpressionSyntax parenthesized:
                return TestedSubject(context, parenthesized.Expression, discriminants);
            case BinaryExpressionSyntax logical when logical.IsKind(SyntaxKind.LogicalOrExpression):
                var left = TestedSubject(context, logical.Left, discriminants);
                return left is not null && left == TestedSubject(context, logical.Right, discriminants) ? left : null;
            case BinaryExpressionSyntax isType when isType.IsKind(SyntaxKind.IsExpression):
                return isType.Left.ToString();
            case IsPatternExpressionSyntax isPattern when IsTypePattern(context, isPattern.Pattern):
                return isPattern.Expression.ToString();
            case BinaryExpressionSyntax equals when equals.IsKind(SyntaxKind.EqualsExpression):
                foreach (var (side, other) in new[] { (equals.Left, equals.Right), (equals.Right, equals.Left) })
                {
                    if (other is TypeOfExpressionSyntax && GetTypeTarget(side) is { } target)
                    {
                        return target.ToString();
                    }

                    if (IsDiscriminant(side, discriminants) && other is LiteralExpressionSyntax or MemberAccessExpressionSyntax or IdentifierNameSyntax)
                    {
                        return side.ToString();
                    }
                }

                return null;
            default:
                return null;
        }
    }

    /// <summary>`x` in `x.GetType()`.</summary>
    private static ExpressionSyntax? GetTypeTarget(ExpressionSyntax expression) =>
        expression is InvocationExpressionSyntax { ArgumentList.Arguments.Count: 0, Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "GetType" } access }
            ? access.Expression
            : null;

    private static bool IsDiscriminant(ExpressionSyntax expression, IReadOnlyList<string> discriminants) =>
        discriminants.Count > 0 &&
        expression is MemberAccessExpressionSyntax access &&
        discriminants.Contains(access.Name.Identifier.ValueText, StringComparer.Ordinal);

    private static bool IsTypePattern(FileContext context, PatternSyntax pattern) => pattern switch
    {
        DeclarationPatternSyntax or TypePatternSyntax => true,
        RecursivePatternSyntax recursive => recursive.Type is not null,
        ParenthesizedPatternSyntax parenthesized => IsTypePattern(context, parenthesized.Pattern),
        BinaryPatternSyntax binary => binary.IsKind(SyntaxKind.OrPattern) && IsTypePattern(context, binary.Left) && IsTypePattern(context, binary.Right),
        ConstantPatternSyntax constant => NamesAType(context, constant.Expression),
        _ => false,
    };

    private static bool IsValuePattern(PatternSyntax pattern) => pattern switch
    {
        ConstantPatternSyntax => true,
        BinaryPatternSyntax binary => binary.IsKind(SyntaxKind.OrPattern) && IsValuePattern(binary.Left) && IsValuePattern(binary.Right),
        _ => false,
    };

    /// <summary>`case Card:` and `Card or Cash`: the parser cannot tell a type from a constant, the binder can.</summary>
    private static bool NamesAType(FileContext context, ExpressionSyntax expression) => expression switch
    {
        ParenthesizedExpressionSyntax parenthesized => NamesAType(context, parenthesized.Expression),
        NameSyntax => context.Model.GetSymbolInfo(expression, context.CancellationToken).Symbol is ITypeSymbol,
        _ => false,
    };
}
