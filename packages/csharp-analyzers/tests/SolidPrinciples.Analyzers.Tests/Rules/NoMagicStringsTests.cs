using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class NoMagicStringsTests
{
    private static System.Collections.Generic.IReadOnlyList<Microsoft.CodeAnalysis.Diagnostic> Lint(string body, System.Collections.Generic.IReadOnlyDictionary<string, string>? settings = null) =>
        Analyze.Code(
            $$"""
            namespace Billing.Application;
            public enum Status { Open, Paid }
            public static class Router
            {
                public const string Card = "card";
                public static string Route(string s, Status status, object o)
                {
            {{body}}
                    return s;
                }
            }
            """,
            settings);

    [Theory]
    // Named values.
    [InlineData("if (status == Status.Paid || s == Card) { return s; }")]
    [InlineData("switch (s) { case Card: break; }")]
    // The empty string, and strings that decide no branch.
    [InlineData("if (s == \"\" || s != string.Empty) { return \"empty\"; }")]
    [InlineData("var key = \"id\"; System.Console.WriteLine(\"paid\"); if (s.StartsWith(\"x\", System.StringComparison.Ordinal)) { return key + \"!\"; }")]
    [InlineData("if (s.Equals(Card) || Equals(o, s)) { return s; }")]
    public void Named_strings_pass(string body) => Assert.Empty(Lint(body));

    [Fact]
    public void Strings_that_decide_a_branch_are_reported()
    {
        var problems = Lint("""
                    if (s == "paid" || ("admin") != s) { return s; }
                    switch (s) { case "card": break; case "bank" when o is null: break; }
                    var queue = s switch { "cash" => 1, _ => 0 };
                    if (o is "x" or { } && s.Equals("y") && string.Equals(s, "z", System.StringComparison.Ordinal)) { return s; }
            """);
        Assert.Equal(
            ["SOL011 8:18", "SOL011 8:29", "SOL011 9:27", "SOL011 9:47", "SOL011 10:32", "SOL011 11:18", "SOL011 11:41", "SOL011 11:66"],
            problems.Brief());
        Assert.Equal(
            "Magic string \"paid\" decides a branch. Name it once (a constant or an enum) so a typo is a compile error and a new value is a change in one place.",
            problems[0].GetMessage());
    }

    [Fact]
    public void Ignored_strings_are_configurable()
    {
        const string Body = "if (s == \"production\" || s == \"staging\") { return s; }";
        var problems = Lint(Body, Analyze.Settings(("solid.rules.no-magic-strings.ignored_strings", "production")));
        Assert.Equal(["SOL011 8:31"], problems.Brief());
    }
}
