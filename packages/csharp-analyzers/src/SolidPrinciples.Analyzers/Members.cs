using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SolidPrinciples.Analyzers;

/// <summary>Member helpers the class rules share: bodies, throws and names.</summary>
internal static class Members
{
    /// <summary>`Db` for `Db`, `Infrastructure.Db` and `Db&lt;T&gt;`.</summary>
    public static string LastName(TypeSyntax type) => type.ToString().Split('<')[0].Split('.', ':').Last();

    public static bool IsStatic(MemberDeclarationSyntax member) => member.Modifiers.Any(SyntaxKind.StaticKeyword);

    /// <summary>A body with no statements and no comment inside it.</summary>
    public static bool IsEmpty(BlockSyntax? body) =>
        body is not null &&
        body.Statements.Count == 0 &&
        !HasComment(body.OpenBraceToken.TrailingTrivia) &&
        !HasComment(body.CloseBraceToken.LeadingTrivia);

    /// <summary>Whether a method's whole body is one `throw` of a "not supported" error.</summary>
    public static bool OnlyThrowsUnsupported(BaseMethodDeclarationSyntax method, RuleOptions options) =>
        OnlyThrowsUnsupported(method.Body, method.ExpressionBody, options);

    public static bool OnlyThrowsUnsupported(BlockSyntax? body, ArrowExpressionClauseSyntax? arrow, RuleOptions options)
    {
        ExpressionSyntax? thrown = null;
        if (arrow?.Expression is ThrowExpressionSyntax throwExpression)
        {
            thrown = throwExpression.Expression;
        }
        else if (body is { Statements.Count: 1 } && body.Statements[0] is ThrowStatementSyntax throwStatement)
        {
            thrown = throwStatement.Expression;
        }

        return thrown is not null && IsUnsupportedError(thrown, options);
    }

    /// <summary>A property or indexer whose expression body, or every accessor with a body, only throws.</summary>
    public static bool OnlyThrowsUnsupported(BasePropertyDeclarationSyntax property, RuleOptions options)
    {
        var arrow = ExpressionBodyOf(property);
        if (arrow is not null)
        {
            return OnlyThrowsUnsupported(null, arrow, options);
        }

        var accessors = property.AccessorList!.Accessors.Where(a => a.Body is not null || a.ExpressionBody is not null).ToList();
        return accessors.Count > 0 && accessors.All(a => OnlyThrowsUnsupported(a.Body, a.ExpressionBody, options));
    }

    /// <summary>`=> ...` of a property or indexer; events have none.</summary>
    public static ArrowExpressionClauseSyntax? ExpressionBodyOf(BasePropertyDeclarationSyntax property) => property switch
    {
        PropertyDeclarationSyntax p => p.ExpressionBody,
        IndexerDeclarationSyntax i => i.ExpressionBody,
        _ => null,
    };

    /// <summary>`new NotSupportedException(...)`, or any error whose message literal says "not supported".</summary>
    public static bool IsUnsupportedError(ExpressionSyntax thrown, RuleOptions options)
    {
        if (thrown is not ObjectCreationExpressionSyntax creation)
        {
            return false;
        }

        if (options.List("exceptions").Contains(LastName(creation.Type), StringComparer.Ordinal))
        {
            return true;
        }

        var arguments = creation.ArgumentList;
        var message = arguments is { Arguments.Count: > 0 } ? LiteralText(arguments.Arguments[0].Expression) : null;
        if (message is null)
        {
            return false;
        }

        var normalized = string.Join(" ", message.ToLowerInvariant().Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));
        return options.List("messages").Any(phrase => normalized.Contains(phrase.ToLowerInvariant()));
    }

    /// <summary>The name a member is known by: `Run`, `this[]` for an indexer.</summary>
    public static IEnumerable<string> NamesOf(MemberDeclarationSyntax member) => member switch
    {
        MethodDeclarationSyntax method => [method.Identifier.ValueText],
        PropertyDeclarationSyntax property => [property.Identifier.ValueText],
        EventDeclarationSyntax @event => [@event.Identifier.ValueText],
        IndexerDeclarationSyntax => ["this[]"],
        BaseFieldDeclarationSyntax field => field.Declaration.Variables.Select(variable => variable.Identifier.ValueText),
        _ => [],
    };

    private static string? LiteralText(ExpressionSyntax expression) => expression switch
    {
        LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.StringLiteralExpression) => literal.Token.ValueText,
        InterpolatedStringExpressionSyntax interpolated => string.Join(
            " ",
            interpolated.Contents.OfType<InterpolatedStringTextSyntax>().Select(text => text.TextToken.ValueText)),
        _ => null,
    };

    private static bool HasComment(SyntaxTriviaList trivia) =>
        trivia.Any(item => item.IsKind(SyntaxKind.SingleLineCommentTrivia) || item.IsKind(SyntaxKind.MultiLineCommentTrivia));
}
