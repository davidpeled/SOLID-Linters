# SOL004 no-type-switch

**Principle:** Open-Closed (OCP). **Default severity:** warn.

No `if`/`else if` chains or `switch` statements that branch on the runtime type of the same value
`min_branches` times or more.

## Why

Software should be open for extension and closed for modification. A type ladder is the opposite: every new
type means finding and editing every ladder that lists the old ones.

```text
if payment is Card         -> fee = 1.5%
else if payment is Bank    -> fee = 0.50
else if payment is Cash    -> fee = 0
```

Move the behaviour into the types (`payment.fee()`), into a strategy chosen once, or into a lookup table
keyed by type. Adding a payment method then adds code instead of changing it.

## What counts as a type test

| Plugin     | Type tests                                                                                                                  |
| ---------- | --------------------------------------------------------------------------------------------------------------------------- |
| TypeScript | `x instanceof T`, `x.constructor === T`, `x.constructor.name === "T"`, `switch (true)` over those, `switch (x.constructor)` |
| Python     | `isinstance(x, T)`, `type(x) is T`, `type(x) == T`, `match x:` with class patterns (`case T():`)                            |
| C#         | `x is T`, `x is T t`, `x.GetType() == typeof(T)`, `switch` statements and expressions with type patterns                    |

With `discriminants`, comparing a tag property to a literal counts too: `discriminants = ["kind"]` makes
`switch (shape.kind) { case "circle": ... }` a type switch. It is off by default because tagged unions are
idiomatic in TypeScript (and reducers switch on `action.type` by design).

The tests must target the same value (compared by its source text). Two branches are a decision, not a
ladder; the default threshold is three.

## Options

| Option          | Default | Meaning                                                       |
| --------------- | ------- | ------------------------------------------------------------- |
| `min_branches`  | 3       | Fewest type-testing branches that make a ladder               |
| `discriminants` | `[]`    | Property names that act as type tags (`kind`, `type`, `Kind`) |

## When it is fine

At the edges, where untyped input is turned into types (parsers, deserializers, the composition root), a
ladder is often the clearest code. Suppress the warning there with a comment that says so.

## Plugins

[ESLint](../eslint-plugin/rules/no-type-switch.md) · [Python](../python-plugin/rules/no-type-switch.md) ·
[C#](../csharp-analyzers/rules/no-type-switch.md)
