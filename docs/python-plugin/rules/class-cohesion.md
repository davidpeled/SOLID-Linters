# SOL002 class-cohesion

`SRP` · warn. A class's methods share its state. Why: [docs/rules/class-cohesion.md](../../rules/class-cohesion.md).

ESLint counterpart: [`solid-principles/class-cohesion`](../../eslint-plugin/rules/class-cohesion.md).

## Rule details

The rule computes LCOM4: two methods are linked when they read or write the same `self.<name>`, or when one
calls the other through `self`. Each group of linked methods is a component. A class with at least
`min_methods` stateful methods and more than `max_components` components is reported, naming the groups.

Dunder methods (`__init__` included), static methods, class methods and `@overload` stubs are left out.
Methods that use no `self` state at all are left out too: they are helpers, not responsibilities.

Examples of **incorrect** code:

```python
class CustomerAccount:
    def __init__(self, invoices, mailer):
        self.invoices = invoices
        self.mailer = mailer

    def outstanding(self): return sum(i.total for i in self.invoices)
    def overdue(self): return [i for i in self.invoices if i.overdue]
    def send_reminder(self, text): self.mailer.send(text)
    def send_receipt(self, text): self.mailer.send(text)
```

Examples of **correct** code: split the class into `CustomerLedger` (invoices) and `CustomerNotifier`
(mailer), or link the groups through behaviour that really uses both.

## Options

```toml
[tool.solid.rules.class-cohesion]
max_components = 1
min_methods = 4
```
