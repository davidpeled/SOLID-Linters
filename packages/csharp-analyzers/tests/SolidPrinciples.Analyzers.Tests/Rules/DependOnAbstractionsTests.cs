using Xunit;

namespace SolidPrinciples.Analyzers.Tests.Rules;

public class DependOnAbstractionsTests
{
    private const string Infrastructure = """
        namespace Billing.Infrastructure.Persistence
        {
            public sealed class SqlInvoices { }
            public sealed class Db<T> { }
        }
        """;

    private const string Domain = """
        namespace Billing.Domain.Interfaces
        {
            public interface IInvoices { }
        }
        """;

    private static System.Collections.Generic.IReadOnlyList<Microsoft.CodeAnalysis.Diagnostic> Lint(
        string path,
        string source,
        System.Collections.Generic.IReadOnlyDictionary<string, string>? settings = null) =>
        Analyze.Files(
            [
                ("Infrastructure/Persistence/SqlInvoices.cs", Infrastructure),
                ("Domain/Interfaces/IInvoices.cs", Domain),
                (path, source),
            ],
            settings).WithoutMagicValues();

    [Theory]
    [InlineData("Application/Services/InvoiceService.cs", "using Billing.Domain.Interfaces;\nnamespace Billing.Application.Services;\npublic class InvoiceService(IInvoices invoices) { public IInvoices Invoices { get; } = invoices; }")]
    [InlineData("Infrastructure/Other.cs", "using Billing.Infrastructure.Persistence;\nnamespace Billing.Infrastructure;\npublic class Other(SqlInvoices invoices) { public SqlInvoices Invoices { get; } = invoices; }")]
    [InlineData("Bootstrap/Main.cs", "using Billing.Infrastructure.Persistence;\nnamespace Billing.Bootstrap;\npublic static class Main { public static object Make() => new SqlInvoices(); }")]
    [InlineData("Application/Services/InvoiceServiceTests.cs", "using Billing.Infrastructure.Persistence;\nnamespace Billing.Application.Services;\npublic static class InvoiceServiceTests { public static object Make() => new SqlInvoices(); }")]
    [InlineData("Billing.Tests/Application/Fake.cs", "using Billing.Infrastructure.Persistence;\nnamespace Billing.Application;\npublic static class Fake { public static object Make() => new SqlInvoices(); }")]
    [InlineData("Application/Services/Clock.cs", "using System;\nnamespace Billing.Application.Services;\npublic static class Clock { public static DateTime Now() => DateTime.UtcNow; }")]
    [InlineData("Application/Services/Pair.cs", "using Pair = (int, int);\nnamespace Billing.Application.Services;\npublic static class Pairs { public static Pair Make() => (1, 2); }")]
    [InlineData("Application/Services/Dice.cs", "namespace Billing.Application.Services;\npublic class Random { }\npublic static class Dice { public static int Roll() => new System.Random().Next(); }")]
    public void Valid(string path, string source) => Assert.Empty(Lint(path, source));

    [Fact]
    public void A_using_of_a_concrete_namespace_is_reported_once()
    {
        const string Source = "using Billing.Infrastructure.Persistence;\nnamespace Billing.Application.Services;\npublic class InvoiceService(SqlInvoices invoices) { public SqlInvoices Invoices { get; } = invoices; }";
        var problems = Lint("Application/Services/InvoiceService.cs", Source);
        Assert.Equal(["SOL009 1:1"], problems.Brief());
        Assert.Equal(
            "application code imports infrastructure code (`Billing.Infrastructure.Persistence`). High-level policy must not depend on details: declare the abstraction it needs in the application layer and let infrastructure implement it.",
            problems[0].GetMessage());
        Assert.Equal(Microsoft.CodeAnalysis.DiagnosticSeverity.Error, problems[0].Severity);
    }

    [Fact]
    public void Aliases_and_global_qualified_names_are_reported()
    {
        const string Alias = """
            namespace Billing.Domain.Model
            {
                using Db = Billing.Infrastructure.Persistence.Db<int>;
                public class Invoice
                {
                    public Db? Store { get; set; }
                    public Billing.Infrastructure.Persistence.SqlInvoices? Other { get; set; }
                }
            }
            """;
        var problems = Lint("Domain/Model/Invoice.cs", Alias);
        Assert.Equal(["SOL009 3:5"], problems.Brief());
        Assert.Contains("domain code imports infrastructure code (`Billing.Infrastructure.Persistence.Db<int>`)", problems[0].GetMessage(), System.StringComparison.Ordinal);

        const string Global = "namespace Billing.Domain.Model { public class Invoice { public global::Billing.Infrastructure.Persistence.SqlInvoices? Store { get; set; } } }";
        problems = Lint("Domain/Model/Invoice.cs", Global);
        Assert.Equal(["SOL009 1:64"], problems.Brief());
        Assert.Contains("domain code uses infrastructure code (`Billing.Infrastructure.Persistence.SqlInvoices`)", problems[0].GetMessage(), System.StringComparison.Ordinal);
    }

    [Fact]
    public void Type_references_in_the_same_namespace_and_qualified_names_are_reported()
    {
        const string Source = """
            namespace Billing.Application
            {
                public class Exporter
                {
                    public Billing.Infrastructure.Persistence.SqlInvoices? Table { get; set; }
                }
            }
            namespace Billing.Infrastructure.Persistence
            {
                public class Local { }
            }
            namespace Billing.Application
            {
                public class Uses { public Billing.Infrastructure.Persistence.Local? L { get; set; } public object M() => new Billing.Infrastructure.Persistence.Db<int>(); }
            }
            """;
        var problems = Lint("Application/Exporter.cs", Source);
        Assert.Equal(["SOL009 5:16"], problems.Brief());
        Assert.Contains("application code uses infrastructure code (`Billing.Infrastructure.Persistence.SqlInvoices`)", problems[0].GetMessage(), System.StringComparison.Ordinal);
    }

    [Fact]
    public void Types_found_by_name_are_classified_by_their_file()
    {
        // `Adapter` lives in Infrastructure/ but its namespace does not say so: the file decides.
        const string Adapter = "namespace Billing.Adapters { public sealed class Adapter { } }";
        const string Source = "namespace Billing.Domain.Model { public class Invoice { public Billing.Adapters.Adapter? A { get; set; } public object Make() => new Billing.Adapters.Adapter(); } }";
        var problems = Analyze.Files([("Infrastructure/Adapter.cs", Adapter), ("Domain/Model/Invoice.cs", Source)]).WithoutMagicValues();
        Assert.Equal(["SOL009 1:81"], problems.Brief());
        Assert.Contains("(`Billing.Adapters.Adapter`)", problems[0].GetMessage(), System.StringComparison.Ordinal);
    }

    [Fact]
    public void Layers_and_options_are_configurable()
    {
        var settings = Analyze.Settings(
            ("solid.layers.infrastructure", "Adapters"),
            ("solid.layers.presentation", "false"),
            ("solid.rules.depend-on-abstractions.abstract_layers", "domain"));
        const string Source = "using Billing.Adapters.Db;\nusing Billing.Presentation;\nusing Billing.Infrastructure;\nnamespace Billing.Domain;\npublic class X { }";
        Assert.Equal(["SOL009 1:1"], Analyze.Files([("Domain/X.cs", Source), ("Other.cs", "namespace Billing.Adapters.Db { } namespace Billing.Presentation { } namespace Billing.Infrastructure { }")], settings).WithoutMagicValues().Brief());
        Assert.Empty(Analyze.Files([("Application/X.cs", Source.Replace("Billing.Domain", "Billing.Application", System.StringComparison.Ordinal)), ("Other.cs", "namespace Billing.Adapters.Db { } namespace Billing.Presentation { } namespace Billing.Infrastructure { }")], settings).WithoutMagicValues());
    }
}
