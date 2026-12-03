# SOL002 class-cohesion

`SRP` · warn. A class's methods share its state. Why: [docs/rules/class-cohesion.md](../../rules/class-cohesion.md).

ESLint counterpart: [`solid-principles/class-cohesion`](../../eslint-plugin/rules/class-cohesion.md). Python counterpart:
[SOL002](../../python-plugin/rules/class-cohesion.md).

## Rule details

The rule computes LCOM4 per class, record or struct. The nodes are its instance methods and its properties and
indexers that have a body (`=> ...` or accessor bodies). A use is any name inside a node that binds to an
instance member of the same type: a field, an auto-property or an event is state; a method, or a property or
indexer with a body, is another node and links the two. `this.x`, `x` and `this[i]` all count. Static members,
constructors and nodes that use no instance state are left out.

A class with at least `min_methods` stateful nodes and more than `max_components` groups is reported, naming the
groups. The rule binds only names that match one of the type's own member names, so it stays cheap.

Examples of **incorrect** code:

```csharp
public sealed class CustomerAccount
{
    private readonly List<Invoice> _invoices = [];
    private readonly IMailer _mailer;

    public decimal Outstanding() => _invoices.Sum(invoice => invoice.Total);
    public IEnumerable<Invoice> Overdue() => _invoices.Where(invoice => invoice.IsOverdue);
    public void SendReminder(string text) => _mailer.Send(text);
    public void SendReceipt(string text) => _mailer.Send(text);
}
```

Examples of **correct** code: split it into `CustomerLedger` (invoices) and `CustomerNotifier` (mailer).

## Options

```ini
solid.rules.class-cohesion.max_components = 1
solid.rules.class-cohesion.min_methods = 4
```
