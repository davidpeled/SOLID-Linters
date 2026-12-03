using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>
/// SOL006: an override accepts every call its base member accepts. The compiler already enforces override
/// signatures in C#, so what is left is hiding: a member declared `new` replaces an inherited member only for
/// callers that hold the derived type.
/// </summary>
internal sealed class ConsistentOverrideSignature() : Rule(
    "SOL006",
    "consistent-override-signature",
    "LSP",
    "warn",
    "Member hides an inherited member",
    "An override accepts every call its base member accepts: it does not require more arguments, drop parameters, or hide the base member.")
{
    public override void Check(FileContext context, RuleOptions options)
    {
        foreach (var type in context.Index.Types)
        {
            foreach (var member in type.Members)
            {
                if (!member.Modifiers.Any(SyntaxKind.NewKeyword) || member is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax)
                {
                    continue;
                }

                var symbol = (member is BaseFieldDeclarationSyntax field
                    ? context.Model.GetDeclaredSymbol(field.Declaration.Variables[0], context.CancellationToken)
                    : context.Model.GetDeclaredSymbol(member, context.CancellationToken))!;
                var hidden = HiddenMember(symbol);
                if (hidden is null)
                {
                    continue;
                }

                var name = type.Identifier.ValueText;
                var owner = hidden.ContainingType.Name;
                context.Report(this, symbol.Locations[0], $"{name}.{symbol.Name} hides {owner}.{hidden.Name} with `new`. Callers that hold {Article(owner)} {owner} still get {owner}'s behaviour, so a {name} does not substitute for it: override a virtual member, or give this one its own name.");
            }
        }
    }

    private static ISymbol? HiddenMember(ISymbol symbol)
    {
        var type = symbol.ContainingType;
        var bases = new List<INamedTypeSymbol>();
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            bases.Add(current);
        }

        bases.AddRange(type.AllInterfaces);
        return bases.SelectMany(candidate => candidate.GetMembers(symbol.Name)).FirstOrDefault(member => !member.IsImplicitlyDeclared);
    }

    private static string Article(string word) => "AEIOU".IndexOf(word[0]) >= 0 ? "an" : "a";
}
