using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL005: an override does not just throw a not-implemented or not-supported error.</summary>
internal sealed class NoUnsupportedOverride() : Rule(
    "SOL005",
    "no-unsupported-override",
    "LSP",
    "warn",
    "Override only throws",
    "An override does not just throw a not-implemented or not-supported error, which breaks callers of the base type.")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = UnsupportedOptions();

    public override void Check(FileContext context, RuleOptions options)
    {
        foreach (var type in context.Index.Types)
        {
            foreach (var member in type.Members)
            {
                if (!member.Modifiers.Any(SyntaxKind.OverrideKeyword))
                {
                    continue;
                }

                var throws = member switch
                {
                    MethodDeclarationSyntax method => Members.OnlyThrowsUnsupported(method, options),
                    BasePropertyDeclarationSyntax property => Members.OnlyThrowsUnsupported(property, options),
                    _ => false,
                };
                if (!throws)
                {
                    continue;
                }

                var name = type.Identifier.ValueText;
                var symbol = context.Model.GetDeclaredSymbol(member, context.CancellationToken)!;
                var overridden = symbol switch
                {
                    IMethodSymbol method => (ISymbol?)method.OverriddenMethod,
                    IPropertySymbol property => property.OverriddenProperty,
                    _ => ((IEventSymbol)symbol).OverriddenEvent,
                };
                var baseName = overridden?.ContainingType.Name ?? "its base class";
                context.Report(this, symbol.Locations[0], $"{name}.{symbol.Name} overrides a member of {baseName} only to throw. Code written against {baseName} breaks when handed a {name}: do not derive from {baseName}, or split it so {name} only inherits what it supports.");
            }
        }
    }
}
