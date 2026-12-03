# SOL006 consistent-override-signature

`LSP` · warn. An override accepts every call its base method accepts. Why:
[docs/rules/consistent-override-signature.md](../../rules/consistent-override-signature.md).

ESLint counterpart: [`solid-principles/consistent-override-signature`](../../eslint-plugin/rules/consistent-override-signature.md).

## Rule details

For each instance method that overrides a method of a base class defined in the same module (through any
number of levels), the rule reports an override that:

- requires more arguments than the base method (parameters without a default, keyword-only ones included),
- drops a parameter the base method accepts by name, unless the override takes both `*args` and `**kwargs`.

Static methods, class methods, properties and dunders are not compared. Bases imported from other modules
are not resolved; mypy's own override check covers them when the code is typed.

Examples of **incorrect** code:

```python
class Repository:
    def find(self, id): ...

class CachedRepository(Repository):
    def find(self, id, cache): ...
```

Examples of **correct** code:

```python
class CachedRepository(Repository):
    def find(self, id, cache=None): ...
```

## Options

None.
