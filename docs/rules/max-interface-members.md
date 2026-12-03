# SOL007 max-interface-members

**Principle:** Interface Segregation (ISP). **Default severity:** warn.

An interface declares at most `max_members` members.

## Why

Clients should not be forced to depend on methods they do not use. A wide interface couples every client to
every member: a report that only reads invoices still recompiles, re-mocks and re-reviews when someone adds
`archive()` to `IInvoiceGateway`. Role interfaces (`IInvoiceReader`, `IInvoiceWriter`, `IInvoiceArchive`) keep
each client's dependency as small as its use.

## What counts

| Plugin     | Interfaces                                                   | Members                                                            |
| ---------- | ------------------------------------------------------------ | ------------------------------------------------------------------ |
| TypeScript | `interface` declarations                                     | Properties, methods (overloads count once), call/index signatures  |
| Python     | Classes that subclass `Protocol` or `ABC` (or use `ABCMeta`) | Public methods and annotated attributes (dunders excluded)         |
| C#         | `interface` declarations                                     | Methods, properties, events and indexers (static members excluded) |

Only members the interface declares itself count. Inherited members do not: composing small interfaces
into a larger one is how segregation is meant to work.

## Options

| Option        | Default | Meaning                            |
| ------------- | ------- | ---------------------------------- |
| `max_members` | 7       | Most members an interface declares |

## Plugins

[ESLint](../eslint-plugin/rules/max-interface-members.md) ·
[Python](../python-plugin/rules/max-interface-members.md) ·
[C#](../csharp-analyzers/rules/max-interface-members.md)
