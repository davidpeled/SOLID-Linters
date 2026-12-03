# SOL007 max-interface-members

`ISP` · warn. A Protocol or ABC stays small. Why: [docs/rules/max-interface-members.md](../../rules/max-interface-members.md).

ESLint counterpart: [`solid-principles/max-interface-members`](../../eslint-plugin/rules/max-interface-members.md).

## Rule details

An interface is a class that subclasses `Protocol` or `ABC`, or uses `metaclass=ABCMeta`. Its members are its
methods (dunders left out, overloads counted once) and its annotated attributes. An interface with more
than `max_members` members is reported.

Examples of **incorrect** code (with `max_members = 3`):

```python
class Gateway(Protocol):
    def charge(self, amount): ...
    def refund(self, payment): ...
    def payouts(self): ...
    def disputes(self): ...
```

Examples of **correct** code:

```python
class Charges(Protocol):
    def charge(self, amount): ...
    def refund(self, payment): ...

class Payouts(Protocol):
    def payouts(self): ...
```

## Options

```toml
[tool.solid.rules.max-interface-members]
max_members = 7
```
