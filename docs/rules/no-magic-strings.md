# SOL011 no-magic-strings

**Principle:** Open-Closed (OCP). **Default severity:** warn.

Code does not branch on string literals. A string compared with `==` or matched by a `case` is a value the code
gives meaning to; name it once (a constant, an enum, a union type) instead of spelling it at every branch.

## Why

`if (status === "paid")` in one file and `case "payed":` in another compile and run, and the typo is found in
production. When the set of values changes (a new status, a renamed role), every comparison has to be found by
text search. Named values are checked by the compiler, found by the IDE, and changed in one definition; an enum
or a union type also lets the compiler list every place that must handle a new value.

```text
if status == "paid"            -> if status == InvoiceStatus.PAID
case "card":                   -> case PaymentKind.Card:
```

Other strings (log messages, error texts, keys, paths) are not reported: only strings the control flow depends on.

## What counts

| Plugin     | Reported string literals                                                                                          |
| ---------- | ----------------------------------------------------------------------------------------------------------------- |
| TypeScript | An operand of `===`, `!==`, `==` or `!=`; a `case` label. Comparisons with `typeof x` are not reported            |
| Python     | An operand of `==`, `!=`, `in` or `not in` (and each string in a tuple, list or set after `in`); a `case` pattern |
| C#         | An operand of `==` or `!=`; a `case` label or constant pattern (`is "x"`, switch arms); an `Equals("x")` argument |

The empty string is never reported: comparing with it is a check for emptiness, not a magic value.

## Options

| Option            | Default                                        | Meaning                         |
| ----------------- | ---------------------------------------------- | ------------------------------- |
| `ignored_strings` | Per language: Python `["__main__"]`, else `[]` | Strings that are never reported |

Python ignores `"__main__"` so that `if __name__ == "__main__":` passes. In C#, the list is comma-separated in
`.globalconfig`, so a string with a comma can only be ignored through `solid.config.json`.

## When it is fine

At the edges, where untyped input (an HTTP header, a CLI argument, a JSON field) is turned into a typed value,
comparing with the expected text is the job. Do it once there, in a parser, and suppress the warning with a
comment; the rest of the code then works with the typed value.

## Plugins

[ESLint](../eslint-plugin/rules/no-magic-strings.md) · [Python](../python-plugin/rules/no-magic-strings.md) ·
[C#](../csharp-analyzers/rules/no-magic-strings.md)
