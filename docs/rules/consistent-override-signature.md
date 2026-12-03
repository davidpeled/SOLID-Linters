# SOL006 consistent-override-signature

**Principle:** Liskov Substitution (LSP). **Default severity:** warn.

An override accepts every call its base member accepts.

## Why

Preconditions may not be strengthened in a subtype. The most mechanical form of a stronger precondition is
a stricter signature: an override that requires an extra argument, or that drops a parameter callers pass
by name, cannot be called the way the base member is.

```text
class Repository        { find(id) }
class CachedRepository  { find(id, cache) }    <- callers of Repository.find(id) pass too few
```

## What counts

The rule compares an override with the nearest base member of the same name **when the plugin can see
both**. What it can see, and what each language already guarantees, differs:

| Plugin     | Checks                                                                                                                                                                                      |
| ---------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| TypeScript | Base classes declared in the same file. Reports an override that **requires more arguments** than the base method. Fewer parameters are allowed: JavaScript ignores extra arguments.        |
| Python     | Base classes declared in the same module. Reports an override that requires more positional arguments, or **drops a parameter** the base accepts (unless it takes `*args` / `**kwargs`).    |
| C#         | Any base type (the compiler enforces override signatures). Reports members declared **`new`** that hide an inherited member: callers through the base type silently get the base behaviour. |

Type narrowing of parameters is left to the type checkers (TypeScript's `strictFunctionTypes`, mypy and
Pyright's override checks, the C# compiler).

## Options

None.

## Plugins

[ESLint](../eslint-plugin/rules/consistent-override-signature.md) ·
[Python](../python-plugin/rules/consistent-override-signature.md) ·
[C#](../csharp-analyzers/rules/consistent-override-signature.md)
