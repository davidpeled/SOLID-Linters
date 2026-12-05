using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class ConsistentOverrideSignatureTests
{
    private const string Bases = """
        namespace Billing.Domain;
        public class Discount
        {
            public decimal Rate = 0.1m;
            public virtual decimal Apply(decimal amount) => amount;
            public decimal Describe() => Rate;
            public int Size { get; set; }
            public event System.EventHandler? Expired;
        }
        """;

    private static System.Collections.Generic.IReadOnlyList<Microsoft.CodeAnalysis.Diagnostic> Lint(string members) =>
        Analyze.Files(
            [
                ("Domain/Discount.cs", Bases),
                ("Domain/Loyalty.cs", $$"""
                    namespace Billing.Domain;
                    public class LoyaltyDiscount : Discount
                    {
                    {{members}}
                    }
                    """),
            ]).WithoutMagicValues();

    [Theory]
    [InlineData("public override decimal Apply(decimal amount) => amount * 0.9m;")]
    [InlineData("public decimal Describe(int years) => years;")]
    [InlineData("public new class Nested { }")]
    public void Valid(string members) => Assert.Empty(Lint(members));

    [Theory]
    [InlineData("public new decimal Describe() => 0;", "Describe", "Discount")]
    [InlineData("public new decimal Apply(decimal amount) => 0;", "Apply", "Discount")]
    [InlineData("public new int Size { get; set; }", "Size", "Discount")]
    [InlineData("public new decimal Rate = 0.2m;", "Rate", "Discount")]
    [InlineData("public new event System.EventHandler? Expired;", "Expired", "Discount")]
    public void Hiding_is_reported(string members, string member, string owner)
    {
        var problems = Lint(members);
        Assert.Equal(["SOL006"], problems.Codes());
        Assert.Equal(
            $"LoyaltyDiscount.{member} hides {owner}.{member} with `new`. Callers that hold a {owner} still get {owner}'s behaviour, so a LoyaltyDiscount does not substitute for it: override a virtual member, or give this one its own name.",
            problems[0].GetMessage());
    }

    [Fact]
    public void Interfaces_hiding_a_base_interface_member_are_reported()
    {
        const string Source = """
            namespace Billing.Domain;
            public interface IReader { string Read(); }
            public interface IStrictReader : IReader { new string Read(); }
            """;
        var problems = Analyze.File("Domain/Readers.cs", Source).WithoutMagicValues();
        Assert.Equal(["SOL006 3:55"], problems.Brief());
        Assert.Contains("IStrictReader.Read hides IReader.Read", problems[0].GetMessage(), System.StringComparison.Ordinal);
    }

    [Fact]
    public void The_article_fits_the_base_name()
    {
        const string Source = "namespace Billing.Domain; public class Entry { public int Id; } public class Order : Entry { public new int Id; }";
        Assert.Contains("Callers that hold an Entry", Analyze.File("Domain/Order.cs", Source).WithoutMagicValues().Messages()[0], System.StringComparison.Ordinal);
    }

    [Fact]
    public void New_without_anything_to_hide_is_left_to_the_compiler()
    {
        const string Source = "namespace Billing.Domain; public class A { public void Run() { } } public class B : A { public new void Stop() { } }";
        var problems = Analyze.Files([("Domain/A.cs", Source)], Analyze.Settings(("solid.rules.consistent-override-signature.severity", "error"))).WithoutMagicValues();
        Assert.Empty(problems);
    }
}
