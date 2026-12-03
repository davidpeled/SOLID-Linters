# SOL008 no-empty-implementation

`ISP` · error. A class does not implement a base member with an empty body. Why:
[docs/rules/no-empty-implementation.md](../../rules/no-empty-implementation.md).

ESLint counterpart: [`solid-principles/no-empty-implementation`](../../eslint-plugin/rules/no-empty-implementation.md).

## Rule details

In a class that subclasses something other than `object`, `Generic`, `Protocol` or `ABC`, a method whose
body is only `pass`, `...` or a docstring is reported. Dunders, static methods, and `@abstractmethod` or
`@overload` members are not.

Python cannot tell an interface from a base class at a glance, so a method that only raises
`NotImplementedError` is left to [SOL005](no-unsupported-override.md). `exceptions` and `messages` are
accepted for parity with the other plugins and do not change what this rule reports.

When doing nothing is the correct behaviour (a null object), suppress the line with `# noqa: SOL008` and
say why.

Examples of **incorrect** code:

```python
class SimplePrinter(MultiFunctionDevice):
    def print(self, document): self.queue.append(document)
    def scan(self) -> None:
        pass
```

Examples of **correct** code:

```python
class SimplePrinter(Printer):
    def print(self, document): self.queue.append(document)
```

## Options

```toml
[tool.solid.rules.no-empty-implementation]
exceptions = ["NotImplementedError"]
messages = ["not implemented", "not yet implemented", "not supported", "unsupported"]
```
