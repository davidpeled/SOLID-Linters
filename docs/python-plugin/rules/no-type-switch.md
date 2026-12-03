# SOL004 no-type-switch

`OCP` · warn. No `if`/`elif` or `match` ladders over the runtime type of a value. Why:
[docs/rules/no-type-switch.md](../../rules/no-type-switch.md).

ESLint counterpart: [`solid-principles/no-type-switch`](../../eslint-plugin/rules/no-type-switch.md).

## Rule details

A ladder is an `if`/`elif` chain or a `match` with at least `min_branches` branches that test the type of
the same expression (compared by source text):

- `isinstance(x, T)` (also `isinstance(x, A) or isinstance(x, B)` as one branch),
- `type(x) is T`, `type(x) == T`, `x.__class__ is T` and `x.__class__.__name__ == "T"`,
- `case T():` class patterns in a `match`,
- with `discriminants = ["kind"]`, `x.kind == "circle"` and `match x.kind:` with value patterns.

Examples of **incorrect** code:

```python
def fee_for(payment: Payment) -> Decimal:
    if isinstance(payment, Card):
        return payment.amount * Decimal("0.015")
    elif isinstance(payment, BankTransfer):
        return Decimal("0.50")
    elif isinstance(payment, Cash):
        return Decimal(0)
    raise TypeError(payment)
```

Examples of **correct** code:

```python
class PaymentMethod(Protocol):
    def fee(self, amount: Decimal) -> Decimal: ...

def fee_for(method: PaymentMethod, amount: Decimal) -> Decimal:
    return method.fee(amount)
```

## Options

```toml
[tool.solid.rules.no-type-switch]
min_branches = 3
discriminants = []
```
