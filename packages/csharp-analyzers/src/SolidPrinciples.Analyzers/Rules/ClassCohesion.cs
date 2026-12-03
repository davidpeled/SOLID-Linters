using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>SOL002: a class's methods share its state (LCOM4).</summary>
internal sealed class ClassCohesion() : Rule(
    "SOL002",
    "class-cohesion",
    "SRP",
    "warn",
    "Class has unrelated groups of methods",
    "A class's methods share its state; groups of methods that share nothing are separate responsibilities.")
{
    public override IReadOnlyDictionary<string, OptionSpec> Options { get; } = new Dictionary<string, OptionSpec>(StringComparer.Ordinal)
    {
        ["max_components"] = new(OptionType.Int, "1"),
        ["min_methods"] = new(OptionType.Int, "4"),
    };

    public override void Check(FileContext context, RuleOptions options)
    {
        foreach (var type in context.Index.Types)
        {
            if (type is InterfaceDeclarationSyntax || Members.IsStatic(type))
            {
                continue;
            }

            var groups = Groups(context, type, options.Int("min_methods"));
            if (groups is not null && groups.Count > options.Int("max_components"))
            {
                var listed = string.Join(", ", groups.Select(group => $"[{string.Join(", ", group)}]"));
                context.Report(this, type.Identifier, $"{type.Identifier.ValueText} has {groups.Count} groups of methods that share no fields: {listed}. Each group is a separate responsibility; move it to its own class.");
            }
        }
    }

    /// <summary>The connected groups of stateful methods, or null when too few methods use state to judge.</summary>
    private static List<List<string>>? Groups(FileContext context, TypeDeclarationSyntax type, int minMethods)
    {
        // Nodes: instance methods, and properties or indexers with a body. Their bodies are what gets scanned.
        var bodies = new List<(string Name, SyntaxNode Body)>();
        foreach (var member in type.Members)
        {
            if (Members.IsStatic(member))
            {
                continue;
            }

            switch (member)
            {
                case MethodDeclarationSyntax method when ((SyntaxNode?)method.Body ?? method.ExpressionBody) is { } body:
                    bodies.Add((method.Identifier.ValueText, body));
                    break;
                case BasePropertyDeclarationSyntax property when HasBody(property):
                    bodies.Add((Members.NamesOf(property).First(), property));
                    break;
            }
        }

        var names = new HashSet<string>(type.Members.SelectMany(Members.NamesOf), StringComparer.Ordinal);
        if (bodies.Count < minMethods)
        {
            return null;
        }

        var self = context.Model.GetDeclaredSymbol(type, context.CancellationToken)!;

        var nodes = new HashSet<string>(bodies.Select(body => body.Name), StringComparer.Ordinal);
        var uses = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var (name, body) in bodies)
        {
            if (!uses.TryGetValue(name, out var used))
            {
                uses[name] = used = new HashSet<string>(StringComparer.Ordinal);
            }

            foreach (var identifier in body.DescendantNodes().OfType<IdentifierNameSyntax>())
            {
                var text = identifier.Identifier.ValueText;
                if (text == name || !names.Contains(text))
                {
                    continue;
                }

                var symbol = context.Model.GetSymbolInfo(identifier, context.CancellationToken).Symbol;
                if (symbol is IFieldSymbol or IPropertySymbol or IMethodSymbol or IEventSymbol &&
                    !symbol.IsStatic &&
                    SymbolEqualityComparer.Default.Equals(symbol.ContainingType.OriginalDefinition, self))
                {
                    used.Add(symbol.Name);
                }
            }

            if (body is IndexerDeclarationSyntax || body.DescendantNodes().OfType<ElementAccessExpressionSyntax>().Any(access => access.Expression is ThisExpressionSyntax))
            {
                used.Add("this[]");
            }

            used.Remove(name);
        }

        if (uses.Values.Count(used => used.Count > 0) < minMethods)
        {
            return null;
        }

        return Components(uses, nodes);
    }

    private static bool HasBody(BasePropertyDeclarationSyntax property) =>
        property switch
        {
            PropertyDeclarationSyntax { ExpressionBody: not null } => true,
            IndexerDeclarationSyntax { ExpressionBody: not null } => true,
            _ => property.AccessorList!.Accessors.Any(accessor => accessor.Body is not null || accessor.ExpressionBody is not null),
        };

    /// <summary>Union-find over methods linked by a shared field or a call. Methods that use no state are left out.</summary>
    internal static List<List<string>> Components(IReadOnlyDictionary<string, HashSet<string>> uses, ISet<string> nodes)
    {
        var parent = new Dictionary<string, string>(StringComparer.Ordinal);
        string Find(string name)
        {
            var root = name;
            while (parent[root] != root)
            {
                root = parent[root];
            }

            parent[name] = root;
            return root;
        }

        var fieldOwner = new Dictionary<string, string>(StringComparer.Ordinal);
        var stateful = uses.Where(pair => pair.Value.Count > 0).ToList();
        foreach (var pair in stateful)
        {
            parent[pair.Key] = pair.Key;
        }

        foreach (var pair in stateful)
        {
            foreach (var use in pair.Value.OrderBy(use => use, StringComparer.Ordinal))
            {
                if (nodes.Contains(use))
                {
                    if (!parent.ContainsKey(use))
                    {
                        parent[use] = use;
                    }

                    parent[Find(pair.Key)] = Find(use);
                }
                else if (fieldOwner.TryGetValue(use, out var owner))
                {
                    parent[Find(pair.Key)] = Find(owner);
                }
                else
                {
                    fieldOwner[use] = pair.Key;
                }
            }
        }

        var groups = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var name in parent.Keys.ToList())
        {
            var root = Find(name);
            if (!groups.TryGetValue(root, out var group))
            {
                groups[root] = group = [];
            }

            group.Add(name);
        }

        return groups.Values.ToList();
    }
}
