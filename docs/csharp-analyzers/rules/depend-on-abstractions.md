# SOL009 depend-on-abstractions

`DIP` · error. High-level layers do not depend on concrete layers. Why: [docs/rules/depend-on-abstractions.md](../../rules/depend-on-abstractions.md).

ESLint counterpart: [`solid-principles/depend-on-abstractions`](../../eslint-plugin/rules/depend-on-abstractions.md). Python counterpart:
[SOL009](../../python-plugin/rules/depend-on-abstractions.md).

## Rule details

A file's layer is the innermost folder between the root (`solid.root`, by default the folder above the project)
and the file that names a layer; `Billing.Domain/` counts as `Domain`. In a file of an `abstract_layers` layer,
the rule reports:

- a `using` directive (plain, `static` or alias) whose namespace has a `concrete_layers` segment,
- a namespace-qualified name (`Billing.Infrastructure.Db`) whose namespace does,
- a name that binds to a type declared in a concrete-layer file of this project, whatever its namespace says.

Types from referenced projects are found through the first two: their namespace is all the analyzer can see.

Each namespace or type is reported once per file. Files outside every layer (`Bootstrap/`, `Program.cs`, the
composition root) and tests may use anything.

Examples of **incorrect** code:

```csharp
// Application/Services/InvoiceExporter.cs
using Billing.Infrastructure.Persistence;

public sealed class InvoiceExporter(PostgresInvoiceTable table) { }
```

Examples of **correct** code:

```csharp
// Application/Services/InvoiceExporter.cs
using Billing.Domain.Interfaces;

public sealed class InvoiceExporter(IInvoiceRepository invoices) { }
```

## Options

```ini
solid.rules.depend-on-abstractions.abstract_layers = domain, application
solid.rules.depend-on-abstractions.concrete_layers = infrastructure, presentation
```

Layer folders come from `solid.layers.<name>` or `layers` in `solid.config.json`.
