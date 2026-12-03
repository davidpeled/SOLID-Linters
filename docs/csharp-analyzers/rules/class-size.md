# SOL001 class-size

`SRP` · warn. Keep a class under a line and method budget. Why: [docs/rules/class-size.md](../../rules/class-size.md).

ESLint counterpart: [`solid-principles/class-size`](../../eslint-plugin/rules/class-size.md). Python counterpart:
[SOL001](../../python-plugin/rules/class-size.md).

## Rule details

Checks classes, records and structs (interfaces are [SOL007](max-interface-members.md)'s). Lines run from the
`class` / `record` / `struct` keyword to the closing brace; attributes and doc comments above it do not count.
Methods are the type's own method declarations; constructors, properties, indexers, operators and events do not
count, and overloads of one name count once. Each `partial` declaration is measured on its own.

Examples of **incorrect** code (with `max_methods = 3`):

```csharp
public sealed class InvoiceManager
{
    public Invoice Create(Customer customer) { ... }
    public void AddLine(Invoice invoice, Line line) { ... }
    public byte[] RenderPdf(Invoice invoice) { ... }
    public void Email(Invoice invoice) { ... }
}
```

Examples of **correct** code:

```csharp
public sealed class InvoiceService { public Invoice Create(Customer customer) { ... } public void AddLine(Invoice invoice, Line line) { ... } }
public sealed class InvoiceRenderer { public byte[] RenderPdf(Invoice invoice) { ... } }
```

## Options

```ini
solid.rules.class-size.max_lines = 300
solid.rules.class-size.max_methods = 20
```
