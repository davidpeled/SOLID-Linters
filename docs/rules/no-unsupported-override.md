# SOL005 no-unsupported-override

**Principle:** Liskov Substitution (LSP). **Default severity:** warn.

An override does not consist of nothing but throwing a "not implemented" or "not supported" error.

## Why

Subtypes must be usable wherever their base type is expected. The classic violation is the subclass that
inherits a method it cannot honour and refuses at run time:

```text
class Bird      { fly() }
class Penguin extends Bird { fly() { throw "not supported" } }
```

Every caller of `Bird.fly()` now needs to know about penguins. The fix is in the hierarchy: `Penguin` should
not extend a type that promises flight (split `Bird` into `Bird` and `FlyingBird`), or the operation should
move out of the base type.

## What counts

A member that overrides an inherited member (a method of a class with a base class; in C#, a member marked
`override`) whose whole body is one `throw` / `raise` of:

- an exception type listed in `exceptions`, or
- any error whose message (a string literal) contains one of the `messages` phrases, ignoring case.

A guard that throws before doing real work is not reported, and neither is a throw of a domain error
(`throw new AccountClosedError()`): refusing an operation the domain forbids is behaviour, not a missing
implementation.

## Options

| Option       | Default                                                                                                                                                                                             | Meaning                                        |
| ------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------- |
| `exceptions` | TS: `NotImplementedError`, `NotSupportedError`, `UnsupportedOperationError`; Python: `NotImplementedError`; C#: `NotImplementedException`, `NotSupportedException`, `PlatformNotSupportedException` | Error types that mean "not supported"          |
| `messages`   | `not implemented`, `not yet implemented`, `not supported`, `unsupported`                                                                                                                            | Phrases in an error message that mean the same |

Abstract members, protocol and ABC definitions are not overrides and are never reported.

## Plugins

[ESLint](../eslint-plugin/rules/no-unsupported-override.md) ·
[Python](../python-plugin/rules/no-unsupported-override.md) ·
[C#](../csharp-analyzers/rules/no-unsupported-override.md)
