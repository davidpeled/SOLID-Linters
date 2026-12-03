using System.Linq;
using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class ClassSizeTests
{
    private static readonly System.Collections.Generic.IReadOnlyDictionary<string, string> Small =
        Analyze.Settings(("solid.rules.class-size.max_lines", "8"), ("solid.rules.class-size.max_methods", "2"));

    [Fact]
    public void A_class_within_the_budget_passes()
    {
        const string Source = """
            namespace Billing.Application;

            /// <summary>Comments, attributes, constructors, properties and overloads do not add methods.</summary>
            [System.Obsolete]
            public class Report
            {
                public Report() { }
                public int Total { get; set; }
                public void Add(int x) { }
                public void Add(int x, int y) { }
                public void Clear() { }
            }

            public interface IHuge { void A(); void B(); void C(); void D(); }
            """;
        Assert.Empty(Analyze.Code(Source, Small));
    }

    [Fact]
    public void Too_many_lines_and_methods_are_reported_on_the_name()
    {
        const string Source = """
            namespace Billing.Application;

            public sealed record Report
            {
                public void A() { }
                public void B() { }
                public void C() { }
            }
            """;
        var problems = Analyze.Code(Source, Analyze.Settings(("solid.rules.class-size.max_lines", "5"), ("solid.rules.class-size.max_methods", "2")));
        Assert.Equal(["SOL001 3:22", "SOL001 3:22"], problems.Brief());
        Assert.Equal(
            [
                "Report is 6 lines long (max 5). A class this size usually has more than one reason to change: split it by responsibility.",
                "Report has 3 methods (max 2). Group them by the state they use and move each group to its own class.",
            ],
            problems.Messages());
    }

    [Fact]
    public void Defaults_allow_twenty_methods()
    {
        var methods = string.Concat(Enumerable.Range(0, 21).Select(index => $"public void M{index}() {{ }}\n"));
        var problems = Analyze.Code($"namespace Billing.Application;\npublic struct Big\n{{\n{methods}}}\n");
        Assert.Equal(["SOL001 2:15"], problems.Brief());
    }
}
