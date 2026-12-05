# SOL011 no-magic-strings

`OCP` · warn. Do not branch on string literals. Why:
[docs/rules/no-magic-strings.md](../../rules/no-magic-strings.md).

ESLint counterpart: [`solid-principles/no-magic-strings`](../../eslint-plugin/rules/no-magic-strings.md).

## Rule details

Reports a string literal that is an operand of `==`, `!=`, `in` or `not in`, each string in a tuple, list or set
right of `in` or `not in`, and a string `case` pattern in a `match` (`case "card" | "bank":`). Not reported: the
empty string, strings in `ignored_strings` (by default `__main__`, for `if __name__ == "__main__":`), keys of
mapping patterns (`case {"type": kind}:`), and strings anywhere else (messages, keys, paths).

Examples of **incorrect** code:

```python
if invoice.status == "paid":
    archive(invoice)

match method:
    case "card":
        return card_fee(amount)
    case "bank":
        return bank_fee(amount)
```

Examples of **correct** code:

```python
class InvoiceStatus(StrEnum):
    OPEN = "open"
    PAID = "paid"

if invoice.status == InvoiceStatus.PAID:
    archive(invoice)

if __name__ == "__main__" and name != "":
    main()
```

## Options

```toml
[tool.solid.rules.no-magic-strings]
ignored_strings = ["__main__"]
```

Giving the option replaces the default list: keep `"__main__"` in it.
