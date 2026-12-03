using System.Linq;
using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class MaxInterfaceMembersTests
{
    private static string Members(int count) => string.Concat(Enumerable.Range(0, count).Select(index => $"    void M{index}();\n"));

    [Fact]
    public void Small_interfaces_classes_and_static_members_pass()
    {
        var source = $$"""
            namespace Billing.Domain;
            public interface IGateway
            {
            {{Members(6)}}
                void M0(int overload);
                static int Count => 0;
                static void Helper() { }
            }
            public interface IBig : IGateway { void Extra(); }
            public class Concrete
            {
            {{Members(10).Replace("();", "() { }", System.StringComparison.Ordinal)}}
            }
            """;
        Assert.Empty(Analyze.File("Domain/Gateway.cs", source));
    }

    [Fact]
    public void Wide_interfaces_are_reported()
    {
        const string Source = """
            namespace Billing.Domain;
            public interface IGateway
            {
                string Name { get; }
                int this[int index] { get; }
                event System.EventHandler Changed;
                event System.EventHandler Closed, Opened;
                void A();
                void B();
                void C();
            }
            """;
        var problems = Analyze.File("Domain/Gateway.cs", Source);
        Assert.Equal(["SOL007 2:18"], problems.Brief());
        Assert.Equal(
            "IGateway declares 8 members (max 7). Clients that use a few of them still depend on all of them: split it into role interfaces.",
            problems[0].GetMessage());
        Assert.Empty(Analyze.File("Domain/Gateway.cs", Source, Analyze.Settings(("solid.rules.max-interface-members.max_members", "8"))));
    }
}
