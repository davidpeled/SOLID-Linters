# SOL010 no-magic-numbers

**Principle:** Open-Closed (OCP). **Default severity:** warn.

A number that carries meaning is named (a constant, an enum member, a setting) instead of written inline.
Numbers in `ignored_numbers` (by default -1, 0 and 1) are never reported.

## Why

A magic number hides two things: what it means and where else it is used. `amount * 0.17` says nothing about
VAT, and when the rate changes every copy has to be found and edited, and a `0.17` that meant something else
must not be. Code that is closed for modification keeps its policies (rates, limits, timeouts, retry counts) in
one named definition, or outside the code in settings, so a change of policy is a change in one place.

```text
fee = amount * 0.015           -> fee = amount * CARD_FEE_RATE
if attempts > 3                -> if attempts > MAX_PAYMENT_ATTEMPTS
```

## What counts

A numeric literal is fine when it **is the whole value of a named binding** (the name says what it means), or when
it is **anywhere inside a constant definition** (where a value like `60 * 60 * 24` is spelled out once). Type
positions and default parameter values are never reported. Everything else is reported.

| Plugin     | Whole value of a named binding                                                                    | Constant definitions (anything inside)                                                 |
| ---------- | ------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------- |
| TypeScript | `let`/`const`/`var` initializers, class property initializers, default values                     | Module-level `const`, `UPPER_CASE` consts, `readonly` class properties, `enum` members |
| Python     | Assignments to a name or attribute (`x = 5`, `self.retries = 3`), default values                  | Assignments to `UPPER_CASE` or dunder names, `Final` annotations                       |
| C#         | Variable, field and property initializers, expression-bodied properties, default parameter values | `const` fields and locals, `readonly` fields, `enum` members, attribute arguments      |

A negative number (`-5`) is read as one value. Literal types (`type Port = 80`, `Literal[3]`) are types, not
values, and are not checked. Booleans are not numbers.

## Options

| Option            | Default          | Meaning                                                                                       |
| ----------------- | ---------------- | --------------------------------------------------------------------------------------------- |
| `ignored_numbers` | `["-1","0","1"]` | Numbers that are never magic, written as strings (`"2"`, `"0.5"`, `"100"`), compared by value |

The numbers are strings so that every config format (JSON, TOML, `.globalconfig`) holds them the same way.

## When it is fine

Tests are not checked. In code where a number is its own name (`hours * 60`, a well-known protocol constant at a
single call site), add it to `ignored_numbers` or suppress the line with a comment that says why.

## Plugins

[ESLint](../eslint-plugin/rules/no-magic-numbers.md) · [Python](../python-plugin/rules/no-magic-numbers.md) ·
[C#](../csharp-analyzers/rules/no-magic-numbers.md)
