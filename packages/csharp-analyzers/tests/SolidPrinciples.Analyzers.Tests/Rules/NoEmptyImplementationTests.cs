using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class NoEmptyImplementationTests
{
    private const string Ports = """
        namespace Billing.Domain;
        public interface IPrinter { void Print(string document); }
        public interface IScanner { void Scan(); }
        public interface IDevice : IPrinter, IScanner { void Fax(); }
        public abstract class Device : IDevice
        {
            public abstract void Print(string document);
            public virtual void Scan() { System.Console.WriteLine(); }
            public virtual void Fax() { System.Console.WriteLine(); }
        }
        """;

    private static System.Collections.Generic.IReadOnlyList<Microsoft.CodeAnalysis.Diagnostic> Lint(string type) =>
        Analyze.Files([("Domain/Ports.cs", Ports), ("Infrastructure/Printers.cs", "namespace Billing.Infrastructure;\nusing Billing.Domain;\n" + type)]);

    [Theory]
    [InlineData("public class Printer : IPrinter { public void Print(string document) { System.Console.WriteLine(document); } }")]
    [InlineData("public class NullPrinter : IPrinter { public void Print(string document) { /* a null object: printing nothing is its job */ } }")]
    [InlineData("public class NullPrinter : IPrinter { public void Print(string document)\n{\n// deliberately empty\n} }")]
    [InlineData("public class Plain { public void Run() { } }")]
    [InlineData("public class Helper : IPrinter { public void Print(string document) => System.Console.WriteLine(); public void Other() { } public static void Make() { } }")]
    [InlineData("public class Copier : Device { public override void Print(string document) => System.Console.WriteLine(); public override void Fax() => throw new System.NotSupportedException(); }")]
    [InlineData("public class Domain : IPrinter { public void Print(string document) => throw new System.InvalidOperationException(\"locked\"); }")]
    [InlineData("public class Printer : IPrinter { public void Print(string document) => System.Console.WriteLine(); public void Print() { } }")]
    public void Valid(string type) => Assert.DoesNotContain(Lint(type), problem => problem.Id == "SOL008");

    [Fact]
    public void Empty_and_throwing_implementations_are_reported()
    {
        const string Type = """
            public class SimplePrinter : IDevice
            {
                public void Print(string document) => System.Console.WriteLine(document);
                public void Scan() { }
                void IDevice.Fax() => throw new System.NotSupportedException("Fax not supported");
            }
            """;
        var problems = Lint(Type);
        Assert.Equal(["SOL008 6:17", "SOL008 7:18"], problems.Brief());
        Assert.Equal(
            [
                "SimplePrinter.Scan implements IScanner with an empty body. If SimplePrinter has nothing to do here, the interface is too wide for it: split it so SimplePrinter implements only what it uses. If doing nothing is correct, say why in a comment inside the body.",
                "SimplePrinter.Billing.Domain.IDevice.Fax implements IDevice only to throw. Split the interface so SimplePrinter implements only what it supports.",
            ],
            problems.Messages());
        Assert.Equal(Microsoft.CodeAnalysis.DiagnosticSeverity.Error, problems[0].Severity);
    }

    [Fact]
    public void An_override_that_implements_an_interface_member_and_is_empty_is_reported()
    {
        var problems = Lint("public class Copier : Device { public override void Print(string document) { } }");
        Assert.Equal(["SOL008"], problems.Codes());
        Assert.Contains("implements IPrinter with an empty body", problems[0].GetMessage(), System.StringComparison.Ordinal);
    }
}
