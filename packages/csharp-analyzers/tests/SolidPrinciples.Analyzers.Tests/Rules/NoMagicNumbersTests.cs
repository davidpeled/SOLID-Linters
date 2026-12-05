using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class NoMagicNumbersTests
{
    private static System.Collections.Generic.IReadOnlyList<Microsoft.CodeAnalysis.Diagnostic> Lint(string members, System.Collections.Generic.IReadOnlyDictionary<string, string>? settings = null) =>
        Analyze.Code(
            $$"""
            using System;
            namespace Billing.Application;
            public sealed class Fees
            {
            {{members}}
            }
            """,
            settings);

    [Theory]
    // Ignored by default.
    [InlineData("public int Next(int[] a, int i) => a[i + 1] - a[a.Length - 1] * 0;")]
    // The whole value of a named binding.
    [InlineData("private int _retries = 3; public decimal Vat { get; } = 0.17m; public int Max => 5; public void M() { var big = -10; long l = (long)20; }")]
    // Default values and attribute arguments.
    [InlineData("public void Pay(decimal amount, int attempts = 3, double delay = 0.25) { }")]
    [InlineData("[Obsolete(\"x\", DiagnosticId = \"A\")] [System.ComponentModel.DefaultValue(42)] public int P { get; set; }")]
    // Anywhere inside a constant definition.
    [InlineData("private const int SecondsPerDay = 60 * 60 * 24; private static readonly int[] Limits = [1000, 20000]; private readonly TimeSpan _window = TimeSpan.FromSeconds(30);")]
    [InlineData("public int M() { const int MaxTotal = 100 * 1000; return MaxTotal; }")]
    [InlineData("public enum Priority { Low = 10, High = 1 << 4 }")]
    // Strings and booleans are not numbers.
    [InlineData("public bool M(string s, bool b) => s == \"\" || b == true;")]
    public void Named_numbers_pass(string members) => Assert.Empty(Lint(members));

    [Fact]
    public void Magic_numbers_are_reported()
    {
        var problems = Lint("""
                public decimal Fee(decimal amount) => amount * 0.015m + 25;
                public void M(int attempts, Action<int> retry)
                {
                    if (attempts > 3) { retry(-5); }
                    var total = attempts * 1.17;
                    Func<int, int> f = x => x * 2;
                    switch (attempts) { case 7: break; }
                }
                private int _window = 2 * 500;
            """);
        Assert.Equal(
            ["SOL010 5:52", "SOL010 5:61", "SOL010 8:24", "SOL010 8:35", "SOL010 9:32", "SOL010 10:37", "SOL010 11:34", "SOL010 13:27", "SOL010 13:31"],
            problems.Brief());
        Assert.Equal(
            "Magic number 0.015m. Name it (a constant, an enum member or a setting) so its meaning is clear and a change of policy edits one definition.",
            problems[0].GetMessage());
        Assert.Equal("Magic number -5.", problems[3].GetMessage()[..16]);
    }

    [Fact]
    public void Ignored_numbers_are_configurable()
    {
        const string Members = "public bool M(double x) => x > 2 && x * 0.5 > 1;";
        Assert.Equal(["SOL010 5:32"], Lint(Members, Analyze.Settings(("solid.rules.no-magic-numbers.ignored_numbers", "0.50, 1, 1e0"))).Brief());

        var bad = Lint(Members, Analyze.Settings(("solid.rules.no-magic-numbers.ignored_numbers", "1, two")));
        Assert.Equal(["SOL000"], bad.Codes());
        Assert.Equal("solid.rules.no-magic-numbers.ignored_numbers must list numbers, and \"two\" is not one.", bad[0].GetMessage());
    }
}
