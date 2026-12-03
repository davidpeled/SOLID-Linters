# SOL008 no-empty-implementation

`ISP` · error. A class does not implement an interface member with an empty body or a throw. Why: [docs/rules/no-empty-implementation.md](../../rules/no-empty-implementation.md).

ESLint counterpart: [`solid-principles/no-empty-implementation`](../../eslint-plugin/rules/no-empty-implementation.md). Python counterpart:
[SOL008](../../python-plugin/rules/no-empty-implementation.md).

## Rule details

The rule uses the compiler's own interface mapping: an instance method that implements an interface member
(implicitly, explicitly, or as an override of the base method that does) is reported when:

- its body is `{ }` with no comment inside it, or
- its whole body is one `throw` matched by `exceptions` / `messages` (as in
  [SOL005](no-unsupported-override.md)) and it is not an `override`: a throwing override is SOL005's, so one
  problem is never reported twice.

A comment inside an empty body marks it as deliberate (a null object, an optional hook) and is not reported.

Examples of **incorrect** code:

```csharp
public sealed class SimplePrinter : IMultiFunctionDevice
{
    public void Print(Document document) => _queue.Enqueue(document);
    public void Scan() { }
    public void Fax(Document document) => throw new NotSupportedException();
}
```

Examples of **correct** code:

```csharp
public sealed class SimplePrinter : IPrinter
{
    public void Print(Document document) => _queue.Enqueue(document);
}

public sealed class NullAuditLog : IAuditLog
{
    public void Record(AuditEntry entry) { /* auditing is off in this deployment */ }
}
```

## Options

```ini
solid.rules.no-empty-implementation.exceptions = NotImplementedException, NotSupportedException, PlatformNotSupportedException
solid.rules.no-empty-implementation.messages = not implemented, not yet implemented, not supported, unsupported
```
