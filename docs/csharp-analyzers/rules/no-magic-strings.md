# SOL011 no-magic-strings

`OCP` · warn. Do not branch on string literals. Why: [docs/rules/no-magic-strings.md](../../rules/no-magic-strings.md).

ESLint counterpart: [`solid-principles/no-magic-strings`](../../eslint-plugin/rules/no-magic-strings.md). Python counterpart:
[SOL011](../../python-plugin/rules/no-magic-strings.md).

## Rule details

Reports a string literal that is an operand of `==` or `!=`, a `case` label, a constant pattern (`is "x"`,
`"x" =>` in a switch expression, `{ Status: "paid" }`, `"a" or "b"`), or an argument of a call to `Equals`
(`s.Equals("x")`, `string.Equals(s, "x", StringComparison.Ordinal)`). Not reported: the empty string, strings in
`ignored_strings`, and strings anywhere else (messages, keys, paths). Interpolated strings are built, not
compared constants, and are not checked.

Examples of **incorrect** code:

```csharp
if (invoice.Status == "paid")
{
    Archive(invoice);
}

var fee = method switch
{
    "card" => CardFee(amount),
    "bank" => BankFee(amount),
    _ => 0m,
};
```

Examples of **correct** code:

```csharp
public enum InvoiceStatus { Open, Paid }
public enum PaymentKind { Card, Bank }

if (invoice.Status == InvoiceStatus.Paid)
{
    Archive(invoice);
}

var fee = method switch
{
    PaymentKind.Card => CardFee(amount),
    PaymentKind.Bank => BankFee(amount),
    _ => 0m,
};
```

## Options

```ini
solid.rules.no-magic-strings.ignored_strings = production, staging
```

The list is comma-separated, so a string with a comma can only be ignored through `solid.config.json`.
