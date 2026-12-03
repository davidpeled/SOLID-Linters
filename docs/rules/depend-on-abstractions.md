# SOL009 depend-on-abstractions

**Principle:** Dependency Inversion (DIP). **Default severity:** error.

Code in a high-level layer (domain, application) does not depend on code in a concrete low-level layer
(infrastructure, presentation).

## Why

High-level policy should not depend on low-level details; both should depend on abstractions, and the
abstraction belongs to the policy. In layer terms: the application declares `IInvoiceRepository`, and
infrastructure implements it with Postgres. The arrow from `PostgresInvoiceRepository` to
`IInvoiceRepository` points _up_, against the flow of control, which is the inversion.

```text
application/services/billingService  ->  domain/interfaces/invoiceRepository   (ok: an abstraction it owns)
application/services/billingService  ->  infrastructure/postgresInvoices        (reported)
```

The composition root (`bootstrap/`, `main`, `Program.cs`) sits outside the layers and is the one place
that wires concrete classes to abstractions.

## Layers

A file belongs to the **innermost folder in its path that names a layer**, so nested bounded contexts
(`src/billing/domain/`, `src/shipping/domain/`) work without configuration. Folder names compare without
case, `-`, `_` or `.`. The defaults come from the shared settings and can be renamed, turned off or
extended:

| Layer          | Default folder   | Role in this rule (defaults) |
| -------------- | ---------------- | ---------------------------- |
| domain         | `domain`         | abstract                     |
| application    | `application`    | abstract                     |
| infrastructure | `infrastructure` | concrete                     |
| presentation   | `presentation`   | concrete                     |

This is the layer idea of [domain-driven-design-linters](https://github.com/davidpeled/domain-driven-design-linters),
reduced to the one question DIP asks. For the full DDD layer rules (dependency direction between every
layer, ports, file kinds), use those plugins alongside these.

## What counts as a dependency

| Plugin     | Dependencies                                                                                                 |
| ---------- | ------------------------------------------------------------------------------------------------------------ |
| TypeScript | `import`, `export ... from`, `import()`, `require()`, `import x = require()` with a relative or aliased path |
| Python     | `import` and `from ... import` of first-party modules, relative imports, imports under `TYPE_CHECKING` too   |
| C#         | `using` directives and every type the file names, classified by the type's source file or its namespace      |

Test files are outside the layers.

## Options

| Option            | Default                          | Meaning                                       |
| ----------------- | -------------------------------- | --------------------------------------------- |
| `abstract_layers` | `domain`, `application`          | Layers that may only depend on abstractions   |
| `concrete_layers` | `infrastructure`, `presentation` | Layers the abstract layers must not depend on |

## Plugins

[ESLint](../eslint-plugin/rules/depend-on-abstractions.md) ·
[Python](../python-plugin/rules/depend-on-abstractions.md) ·
[C#](../csharp-analyzers/rules/depend-on-abstractions.md)
