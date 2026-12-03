using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL008: a class does not implement an interface member with an empty body or a not-supported error.</summary>
internal sealed class NoEmptyImplementation() : Rule(
    "SOL008",
    "no-empty-implementation",
    "ISP",
    "error",
    "Interface member implemented with an empty body or a throw",
    "A class does not implement an interface member with an empty body or a not-implemented error; the interface is too wide for it.")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = UnsupportedOptions();

    public override void Check(FileContext context, RuleOptions options)
    {
        foreach (var type in context.Index.Types)
        {
            if (type is InterfaceDeclarationSyntax || type.BaseList is null)
            {
                continue;
            }

            INamedTypeSymbol? self = null;
            foreach (var method in type.Members.OfType<MethodDeclarationSyntax>())
            {
                if (Members.IsStatic(method))
                {
                    continue;
                }

                var empty = Members.IsEmpty(method.Body);
                // A throwing override is SOL005's: one problem is never reported twice.
                var throws = !empty && !method.Modifiers.Any(SyntaxKind.OverrideKeyword) && Members.OnlyThrowsUnsupported(method, options);
                if (!empty && !throws)
                {
                    continue;
                }

                self ??= context.Model.GetDeclaredSymbol(type, context.CancellationToken)!;
                var symbol = context.Model.GetDeclaredSymbol(method, context.CancellationToken)!;
                var interfaces = Implemented(self, symbol);
                if (interfaces.Count == 0)
                {
                    continue;
                }

                var name = type.Identifier.ValueText;
                var listed = string.Join(", ", interfaces);
                context.Report(this, method.Identifier, empty
                    ? $"{name}.{symbol.Name} implements {listed} with an empty body. If {name} has nothing to do here, the interface is too wide for it: split it so {name} implements only what it uses. If doing nothing is correct, say why in a comment inside the body."
                    : $"{name}.{symbol.Name} implements {listed} only to throw. Split the interface so {name} implements only what it supports.");
            }
        }
    }

    /// <summary>The interfaces (by name) whose members this method implements, as the compiler maps them.</summary>
    private static List<string> Implemented(INamedTypeSymbol type, IMethodSymbol method)
    {
        var names = method.ExplicitInterfaceImplementations.Select(member => member.ContainingType.Name).ToList();
        foreach (var candidate in type.AllInterfaces)
        {
            foreach (var member in candidate.GetMembers(method.Name))
            {
                // An override implements the member its base class mapped to the interface.
                var implementation = type.FindImplementationForInterfaceMember(member);
                var implements = false;
                for (var current = method; current is not null && !implements; current = current.OverriddenMethod)
                {
                    implements = SymbolEqualityComparer.Default.Equals(implementation, current);
                }

                // An explicit implementation's name never matches, so no interface is listed twice.
                if (implements)
                {
                    names.Add(candidate.Name);
                }
            }
        }

        return names;
    }
}
