using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers;

/// <summary>One file being analyzed. Its layer and the nodes the rules look at are found once and shared by every rule.</summary>
internal sealed class FileContext(
    SemanticModel model,
    Settings settings,
    Action<Diagnostic> report,
    CancellationToken cancellationToken)
{
    private SyntaxIndex? _index;

    public SemanticModel Model { get; } = model;

    public SyntaxTree Tree => Model.SyntaxTree;

    public CompilationUnitSyntax Root => Tree.GetCompilationUnitRoot(CancellationToken);

    public Settings Settings { get; } = settings;

    public CancellationToken CancellationToken { get; } = cancellationToken;

    /// <summary>The file's layer (for SOL009), or null when it is outside every layer.</summary>
    public string? Layer => Layers.ClassifyFile(Tree.FilePath, Settings);

    /// <summary>Type declarations, `if` statements, switches, names and literals, collected in one walk.</summary>
    public SyntaxIndex Index => _index ??= SyntaxIndex.Build(Root);

    /// <summary>The layer of a type: its source file's layer, or its namespace's for a type from a reference.</summary>
    public string? LayerOf(INamedTypeSymbol type)
    {
        var tree = type.DeclaringSyntaxReferences.FirstOrDefault()?.SyntaxTree;
        return tree is not null
            ? Layers.ClassifyFile(tree.FilePath, Settings)
            : Layers.ClassifyNamespace(type.ContainingNamespace.ToDisplayString(), Settings);
    }

    public void Report(Rule rule, SyntaxNode node, string message) => Report(rule, node.GetLocation(), message);

    public void Report(Rule rule, SyntaxToken token, string message) => Report(rule, token.GetLocation(), message);

    public void Report(Rule rule, Location location, string message) =>
        report(Diagnostic.Create(
            rule.Descriptor,
            location,
            Settings.ToDiagnosticSeverity(Settings.SeverityOf(rule)),
            additionalLocations: null,
            properties: null,
            message));
}

/// <summary>The nodes the rules need, found in one pass over the file.</summary>
internal sealed class SyntaxIndex : CSharpSyntaxWalker
{
    private SyntaxIndex()
    {
    }

    public List<TypeDeclarationSyntax> Types { get; } = [];

    public List<IfStatementSyntax> Ifs { get; } = [];

    public List<SwitchStatementSyntax> SwitchStatements { get; } = [];

    public List<SwitchExpressionSyntax> SwitchExpressions { get; } = [];

    /// <summary>Simple names outside `using` directives: the type references SOL009 binds.</summary>
    public List<SimpleNameSyntax> Names { get; } = [];

    /// <summary>Outermost qualified names outside `using` directives (`Billing.Infrastructure.Db`).</summary>
    public List<QualifiedNameSyntax> QualifiedNames { get; } = [];

    public List<UsingDirectiveSyntax> Usings { get; } = [];

    /// <summary>Numeric and string literals, for SOL010 and SOL011.</summary>
    public List<LiteralExpressionSyntax> Literals { get; } = [];

    public static SyntaxIndex Build(CompilationUnitSyntax root)
    {
        var index = new SyntaxIndex();
        index.Visit(root);
        return index;
    }

    public override void VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        Types.Add(node);
        base.VisitClassDeclaration(node);
    }

    public override void VisitStructDeclaration(StructDeclarationSyntax node)
    {
        Types.Add(node);
        base.VisitStructDeclaration(node);
    }

    public override void VisitRecordDeclaration(RecordDeclarationSyntax node)
    {
        Types.Add(node);
        base.VisitRecordDeclaration(node);
    }

    public override void VisitInterfaceDeclaration(InterfaceDeclarationSyntax node)
    {
        Types.Add(node);
        base.VisitInterfaceDeclaration(node);
    }

    public override void VisitIfStatement(IfStatementSyntax node)
    {
        Ifs.Add(node);
        base.VisitIfStatement(node);
    }

    public override void VisitSwitchStatement(SwitchStatementSyntax node)
    {
        SwitchStatements.Add(node);
        base.VisitSwitchStatement(node);
    }

    public override void VisitSwitchExpression(SwitchExpressionSyntax node)
    {
        SwitchExpressions.Add(node);
        base.VisitSwitchExpression(node);
    }

    public override void VisitUsingDirective(UsingDirectiveSyntax node) => Usings.Add(node);

    public override void VisitLiteralExpression(LiteralExpressionSyntax node)
    {
        if (node.IsKind(SyntaxKind.NumericLiteralExpression) || node.IsKind(SyntaxKind.StringLiteralExpression))
        {
            Literals.Add(node);
        }
    }

    /// <summary>A namespace's own name is not a reference to it: only its members are walked.</summary>
    public override void VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
    {
        foreach (var child in node.Usings)
        {
            Visit(child);
        }

        foreach (var member in node.Members)
        {
            Visit(member);
        }
    }

    public override void VisitFileScopedNamespaceDeclaration(FileScopedNamespaceDeclarationSyntax node)
    {
        foreach (var child in node.Usings)
        {
            Visit(child);
        }

        foreach (var member in node.Members)
        {
            Visit(member);
        }
    }

    public override void VisitQualifiedName(QualifiedNameSyntax node)
    {
        if (node.Parent is not QualifiedNameSyntax)
        {
            QualifiedNames.Add(node);
        }

        base.VisitQualifiedName(node);
    }

    public override void VisitIdentifierName(IdentifierNameSyntax node) => Names.Add(node);

    public override void VisitGenericName(GenericNameSyntax node)
    {
        Names.Add(node);
        base.VisitGenericName(node);
    }
}
