# SOL001 class-size

**Principle:** Single Responsibility (SRP). **Default severity:** warn.

A class stays under a line budget and a method budget.

## Why

A class should have one reason to change. Size is not responsibility, but it is the cheapest signal of it:
a 600-line class with 40 methods almost always serves several actors (billing, reporting, persistence...),
and each of them forces edits to the same file. The budget makes the conversation happen in review, when
splitting is still cheap.

## What counts

- **Lines:** from the line that opens the class to the line that closes it, comments and blank lines included.
- **Methods:** methods the class declares itself. Constructors, property accessors (getters, setters,
  properties), operators and overload signatures do not count. A field holding a function counts as a method.
  Each plugin page lists the exact rules for its language.

Both limits are checked separately; a class can get two problems.

## Options

| Option        | Default | Meaning                  |
| ------------- | ------- | ------------------------ |
| `max_lines`   | 300     | Most lines a class spans |
| `max_methods` | 20      | Most methods it declares |

## When to turn it off

Generated code, and data-mapping classes that mirror a large external schema one method per field.

## Plugins

[ESLint](../eslint-plugin/rules/class-size.md) · [Python](../python-plugin/rules/class-size.md) ·
[C#](../csharp-analyzers/rules/class-size.md)
