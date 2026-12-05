using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class NoTypeSwitchTests
{
    private const string Types = """
        namespace Billing.Domain
        {
            public abstract class Payment { public int Kind; public string Name = ""; }
            public sealed class Card : Payment { }
            public sealed class Bank : Payment { }
            public sealed class Cash : Payment { }
            public static class Kinds { public const int A = 5; }
        }
        """;

    private static System.Collections.Generic.IReadOnlyList<Microsoft.CodeAnalysis.Diagnostic> Lint(string body, System.Collections.Generic.IReadOnlyDictionary<string, string>? settings = null) =>
        Analyze.Files(
            [
                ("Domain/Payments.cs", Types),
                ("Application/Fees.cs", $$"""
                    using Billing.Domain;
                    namespace Billing.Application;
                    public static class Fees
                    {
                        public static int Fee(Payment p, Payment q, object o)
                        {
                    {{body}}
                            return 0;
                        }
                    }
                    """),
            ],
            settings).WithoutMagicValues();

    [Theory]
    [InlineData("if (p is Card) return 1; else if (p is Bank) return 2;")]
    [InlineData("if (p is Card) return 1; else if (q is Bank) return 2; else if (o is Cash) return 3;")]
    [InlineData("if (p.Kind == 1) return 1; else if (p.Kind == 2) return 2; else if (p.Kind == 3) return 3;")]
    [InlineData("if (p is not Card) return 1; else if (p == null) return 2; else if (p.Name == \"x\") return 3;")]
    [InlineData("if (p is Card) return 1; else { if (p is Bank) return 2; if (p is Cash) return 3; }")]
    [InlineData("switch (p.Kind) { case 1: return 1; case 2: return 2; case Kinds.A: return 3; }")]
    [InlineData("var x = p.Kind switch { 1 => 1, 2 => 2, _ => 3 };")]
    [InlineData("var y = p switch { Card => 1, { Kind: 2 } => 2, _ => 3 };")]
    [InlineData("if (p.Name == \"\" || p is Card) return 1; else if (p is Bank || q is Bank) return 2; else if (p is Cash) return 3;")]
    [InlineData("static System.Type Make() => typeof(Card); if (Make() == typeof(Card)) return 1; else if (System.Type.GetType(\"x\") == typeof(Bank)) return 2; else if (typeof(Cash).GetElementType() == typeof(Cash)) return 3; else if (o == typeof(Card)) return 4;")]
    [InlineData("if (p is Card and { Kind: 1 }) return 1; else if (p is Bank or null) return 2; else if (p is null or Cash) return 3;")]
    public void Valid(string body) => Assert.Empty(Lint(body));

    [Theory]
    [InlineData("if (p is Card) return 1; else if (p is Bank b) return 2; else if (p is Cash { Kind: 1 }) return 3;", "if/else chain", "p", "SOL004 7:1")]
    [InlineData("if (p.GetType() == typeof(Card)) return 1; else if (typeof(Bank) == p.GetType()) return 2; else if ((p is Card || p is Cash)) return 3;", "if/else chain", "p", "SOL004 7:1")]
    [InlineData("switch (p) { case Card c: return 1; case Bank: return 2; case Cash or Card: return 3; default: return 4; }", "switch", "p", "SOL004 7:1")]
    [InlineData("return p switch { Card => 1, Bank b => 2, (Cash) => 3, _ => 0 };", "switch expression", "p", "SOL004 7:10")]
    public void Ladders_are_reported(string body, string statement, string subject, string at)
    {
        var problems = Lint(body);
        Assert.Equal([at], problems.Brief());
        Assert.StartsWith($"This {statement} branches on the type of `{subject}` 3 times.", problems[0].GetMessage(), System.StringComparison.Ordinal);
    }

    [Fact]
    public void Discriminants_are_opt_in()
    {
        var settings = Analyze.Settings(("solid.rules.no-type-switch.discriminants", "Kind"), ("solid.rules.no-type-switch.min_branches", "2"));
        Assert.Equal(["SOL004"], Lint("if (p.Kind == 1) return 1; else if (Kinds.A == p.Kind) return 2;", settings).Codes());
        Assert.Equal(["SOL004"], Lint("switch (p.Kind) { case 1: return 1; case 2: return 2; }", settings).Codes());
        Assert.Equal(["SOL004"], Lint("switch (p.Kind) { case 1 or 3: return 1; case > 5: return 3; case 2: return 2; }", settings).Codes());
        Assert.Equal(["SOL004"], Lint("var x = p.Kind switch { 1 => 1, 2 => 2, _ => 3 };", settings).Codes());
        Assert.Empty(Lint("int k = 1; if (p.Kind == k) return 1; else if (p.Kind == Fee(p, q, o)) return 2; else if (q.Name == \"x\") return 3; else if (o == null) return 4;", settings));
        Assert.Empty(Lint("switch (p.Kind) { case 1 and > 0: return 1; case > 5 or 1: return 2; case 2 or < 0: return 3; }", settings));
    }
}
