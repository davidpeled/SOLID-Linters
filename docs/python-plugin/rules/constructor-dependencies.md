# SOL003 constructor-dependencies

`SRP` · warn. A constructor takes at most a handful of dependencies. Why:
[docs/rules/constructor-dependencies.md](../../rules/constructor-dependencies.md).

ESLint counterpart: [`solid-principles/constructor-dependencies`](../../eslint-plugin/rules/constructor-dependencies.md).

## Rule details

Every parameter of `__init__` except `self` counts, keyword-only ones included; `*args` and `**kwargs` do
not. A constructor with more than `max_dependencies` is reported.

Examples of **incorrect** code:

```python
class CheckoutService:
    def __init__(self, carts, prices, taxes, payments, invoices, mailer): ...
```

Examples of **correct** code:

```python
class CheckoutService:
    def __init__(self, carts, pricing, payments, invoicing): ...
```

## Options

```toml
[tool.solid.rules.constructor-dependencies]
max_dependencies = 5
```
