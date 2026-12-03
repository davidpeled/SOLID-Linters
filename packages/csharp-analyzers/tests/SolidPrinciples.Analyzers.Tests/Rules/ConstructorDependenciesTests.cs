using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class ConstructorDependenciesTests
{
    [Fact]
    public void Few_dependencies_records_and_static_constructors_pass()
    {
        const string Source = """
            namespace Billing.Application;

            public class Checkout
            {
                static Checkout() { }
                public Checkout(object a, object b, object c, object d, object e) { }
            }

            public record Line(int A, int B, int C, int D, int E, int F);
            public record struct Point(int A, int B, int C, int D, int E, int F);
            """;
        Assert.Empty(Analyze.Code(Source));
    }

    [Fact]
    public void Constructors_and_primary_constructors_are_counted()
    {
        const string Source = """
            namespace Billing.Application;

            public class Checkout
            {
                public Checkout(object a, object b, object c, object d, object e, object f) { }
            }

            public class Primary(object a, object b, object c);

            public struct Value(int a, int b, int c);
            """;
        var problems = Analyze.Code(Source, Analyze.Settings(("solid.rules.constructor-dependencies.max_dependencies", "2")));
        Assert.Equal(["SOL003 5:12", "SOL003 8:14", "SOL003 10:15"], problems.Brief());
        Assert.Equal(
            "Checkout takes 6 constructor dependencies (max 2). A class that needs this many collaborators usually has more than one responsibility.",
            problems[0].GetMessage());
    }
}
