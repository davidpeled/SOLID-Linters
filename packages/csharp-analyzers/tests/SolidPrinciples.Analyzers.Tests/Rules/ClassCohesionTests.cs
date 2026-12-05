using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class ClassCohesionTests
{
    [Fact]
    public void Only_instance_members_of_the_class_link_methods()
    {
        const string Source = """
            namespace Billing.Application;

            public class Meter
            {
                private int total;
                private static int shared;
                private System.Action? handlers;

                public event System.Action Changed { add => handlers += value; remove => handlers -= value; }
                public int A() { total++; handlers?.Invoke(); return Pure(); }
                public int B(int total) => total + shared;
                public int C() { var handlers = 1; return handlers + total; }
                public int Pure() => 1;
            }
            """;
        Assert.Empty(Analyze.Code(Source, Analyze.Settings(("solid.rules.class-cohesion.min_methods", "2"))).WithoutMagicValues());
    }

    [Fact]
    public void Methods_linked_by_fields_or_calls_are_one_group()
    {
        const string Source = """
            namespace Billing.Application;

            public class Cart
            {
                private readonly System.Collections.Generic.List<int> _items = new();
                private int _discount;

                public Cart(int discount) { _discount = discount; }
                public void Add(int item) => _items.Add(item);
                public int Count() { return _items.Count; }
                public int Total() => Subtotal - _discount;
                public void SetDiscount(int value) { this._discount = value; }
                private int Subtotal { get { var sum = 0; foreach (var item in _items) { sum += item; } return sum; } }
                public static int Helper() => 1;
                public int Pure(int x) => x * 2;
            }
            """;
        Assert.Empty(Analyze.Code(Source).WithoutMagicValues());
    }

    [Fact]
    public void Too_few_stateful_methods_are_not_judged()
    {
        const string Source = """
            namespace Billing.Application;

            public class Small
            {
                private int _a;
                private int _b;
                public int A() => _a;
                public int B() => _b;
                public int C() => _a + 1;
                public int D(int x) => x;
                public int E(int x) => x;
            }

            public static class Static { public static int X() => 1; }
            public interface IPort { int Run(); }
            """;
        Assert.Empty(Analyze.Code(Source).WithoutMagicValues());
    }

    [Fact]
    public void Separate_groups_are_reported()
    {
        const string Source = """
            namespace Billing.Application;

            public class AccountManager
            {
                private readonly System.Collections.Generic.Dictionary<string, string> _accounts = new();
                private string _smtpHost = "localhost";

                public void Open(string id, string owner) { _accounts[id] = owner; }
                public string Owner(string id) => _accounts[id];
                public string SendWelcome(string to) => $"{_smtpHost}: welcome {to}";
                public string SendGoodbye(string to) => $"{_smtpHost}: goodbye {to}";
            }
            """;
        var problems = Analyze.Code(Source).WithoutMagicValues();
        Assert.Equal(["SOL002 3:14"], problems.Brief());
        Assert.Equal(
            "AccountManager has 2 groups of methods that share no fields: [Open, Owner], [SendWelcome, SendGoodbye]. Each group is a separate responsibility; move it to its own class.",
            problems[0].GetMessage());
    }

    [Fact]
    public void Indexers_and_properties_link_methods_and_options_apply()
    {
        const string Source = """
            namespace Billing.Application;

            public class Grid
            {
                private int[] _cells = new int[4];
                private int _x;
                public int this[int index] => _cells[index];
                public int First() => this[0];
                public int X { get => _x; set => _x = value; }
                public int Twice() => X * 2;
            }
            """;
        Assert.Empty(Analyze.Code(Source, Analyze.Settings(("solid.rules.class-cohesion.min_methods", "2"), ("solid.rules.class-cohesion.max_components", "2"))).WithoutMagicValues());
        Assert.Equal(["SOL002"], Analyze.Code(Source, Analyze.Settings(("solid.rules.class-cohesion.min_methods", "2"))).WithoutMagicValues().Codes());
    }
}
