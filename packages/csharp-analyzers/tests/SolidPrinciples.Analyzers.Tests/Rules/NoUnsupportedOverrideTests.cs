using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class NoUnsupportedOverrideTests
{
    private const string Bird = """
        namespace Billing.Domain;
        public class AccountClosedException : System.Exception { }
        public abstract class Bird
        {
            public virtual void Fly() { }
            public virtual int Speed => 1;
            public virtual int this[int i] { get => i; set { } }
            public abstract void Eat();
            public virtual event System.EventHandler? Landed;
            protected static System.Exception Failure() => new();
        }
        """;

    private static System.Collections.Generic.IReadOnlyList<Microsoft.CodeAnalysis.Diagnostic> Lint(string members, System.Collections.Generic.IReadOnlyDictionary<string, string>? settings = null) =>
        Analyze.Files(
            [
                ("Domain/Bird.cs", Bird),
                ("Domain/Penguin.cs", $$"""
                    namespace Billing.Domain;
                    public sealed class Penguin : Bird
                    {
                        public override void Eat() { }
                    {{members}}
                    }
                    """),
            ],
            settings);

    [Theory]
    [InlineData("public override void Fly() { System.Console.WriteLine(); }")]
    [InlineData("public override void Fly() => throw new AccountClosedException();")]
    [InlineData("public override void Fly() { if (Speed > 0) throw new System.NotSupportedException(); }")]
    [InlineData("public override void Fly() { throw new System.InvalidOperationException(\"closed\"); }")]
    [InlineData("public override void Fly() { throw new System.InvalidOperationException(); }")]
    [InlineData("public void Swim() { throw new System.NotImplementedException(); }")]
    [InlineData("public override int Speed => 2;")]
    [InlineData("public override int this[int i] { get => i; set => throw new System.NotSupportedException(); }")]
    [InlineData("public override event System.EventHandler? Landed;")]
    [InlineData("public override int Speed { get; }")]
    [InlineData("public override void Fly() => throw Failure();")]
    [InlineData("public override void Fly() => throw new System.InvalidOperationException { };")]
    [InlineData("public override void Fly() => throw new System.InvalidOperationException(null);")]
    [InlineData("public override void Fly() => throw new System.InvalidOperationException(nameof(Fly));")]
    public void Valid(string members) => Assert.Empty(Lint(members));

    [Theory]
    [InlineData("public override void Fly() => throw new System.NotImplementedException();", "Fly")]
    [InlineData("public override void Fly() { throw new NotSupportedException(); }", "Fly")]
    [InlineData("public override void Fly() { throw new System.InvalidOperationException(\"Penguins: flying is NOT   supported\"); }", "Fly")]
    [InlineData("public override void Fly() { throw new System.InvalidOperationException($\"{nameof(Fly)} is not implemented\"); }", "Fly")]
    [InlineData("public override int Speed => throw new System.NotSupportedException();", "Speed")]
    [InlineData("public override int Speed { get { throw new System.NotSupportedException(); } }", "Speed")]
    [InlineData("public override int this[int i] => throw new System.NotSupportedException();", "this[]")]
    [InlineData("public override event System.EventHandler? Landed { add => throw new System.NotSupportedException(); remove => throw new System.NotSupportedException(); }", "Landed")]
    public void Throwing_overrides_are_reported(string members, string member)
    {
        var problems = Lint(members.Replace("new NotSupportedException", "new System.NotSupportedException", System.StringComparison.Ordinal));
        Assert.Equal(["SOL005"], problems.Codes());
        Assert.Equal(
            $"Penguin.{member} overrides a member of Bird only to throw. Code written against Bird breaks when handed a Penguin: do not derive from Bird, or split it so Penguin only inherits what it supports.",
            problems[0].GetMessage());
    }

    [Fact]
    public void An_override_with_nothing_to_override_still_names_a_base()
    {
        const string Source = "namespace Billing.Domain; public class Orphan { public override string Name() => throw new System.NotSupportedException(); }";
        var problems = Analyze.Files([("Domain/Orphan.cs", Source)], allowErrors: true);
        Assert.Contains("Orphan.Name overrides a member of its base class only to throw.", problems.Messages()[0], System.StringComparison.Ordinal);
    }

    [Fact]
    public void Options_replace_the_defaults()
    {
        var settings = Analyze.Settings(("solid.rules.no-unsupported-override.exceptions", "AccountClosedException"), ("solid.rules.no-unsupported-override.messages", ""));
        Assert.Equal(["SOL005"], Lint("public override void Fly() => throw new AccountClosedException();", settings).Codes());
        Assert.Empty(Lint("public override void Fly() => throw new System.NotImplementedException(\"not implemented\");", settings));
    }

    [Fact]
    public void Any_exception_with_a_matching_message_counts()
    {
        Assert.Equal(["SOL005"], Lint("public override void Fly() => throw new System.Exception(\"unsupported\");").Codes());
    }
}
