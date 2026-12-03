# SOL005 no-unsupported-override

`LSP` · warn. An override does not just raise "not implemented". Why:
[docs/rules/no-unsupported-override.md](../../rules/no-unsupported-override.md).

ESLint counterpart: [`solid-principles/no-unsupported-override`](../../eslint-plugin/rules/no-unsupported-override.md).

## Rule details

In a class that subclasses something other than `object`, `Generic`, `Protocol` or `ABC`, a method whose
body (after an optional docstring) is a single `raise` is reported when the raised class is in `exceptions`
or its first argument is a string containing one of `messages` (case-insensitive).

Python has no `override` keyword and the rule does not resolve imported bases, so every method of such a
class counts. Protocols, ABCs, and `@abstractmethod` or `@overload` members are not reported: they define
the contract. This rule also covers the "throwing implementation" case that SOL008 reports in the other
plugins.

Examples of **incorrect** code:

```python
class Penguin(Bird):
    def fly(self) -> None:
        raise NotImplementedError("penguins cannot fly")
```

Examples of **correct** code:

```python
class Penguin(Bird):
    def move(self) -> None:
        self.swim()
```

## Options

```toml
[tool.solid.rules.no-unsupported-override]
exceptions = ["NotImplementedError"]
messages = ["not implemented", "not yet implemented", "not supported", "unsupported"]
```
