# SOL003 constructor-dependencies

**Principle:** Single Responsibility (SRP). **Default severity:** warn.

A constructor takes at most `max_dependencies` parameters.

## Why

With constructor injection, the constructor is the list of things a class needs to do its job. A class that
needs a repository, a clock, a payment gateway, a tax calculator, a mailer and an audit log coordinates too
much: each collaborator is a reason for it to change. Splitting it, or introducing a facade for a group of
collaborators that always travel together, shortens the list.

## What counts

Every parameter of the constructor (in Python, of `__init__`, without `self`, `*args` and `**kwargs`; in C#,
also the parameter list of a primary constructor on a class or struct). Records, dataclasses and other data
shapes are not checked: their parameters are fields, not dependencies.

## Options

| Option             | Default | Meaning                             |
| ------------------ | ------- | ----------------------------------- |
| `max_dependencies` | 5       | Most parameters a constructor takes |

## Plugins

[ESLint](../eslint-plugin/rules/constructor-dependencies.md) ·
[Python](../python-plugin/rules/constructor-dependencies.md) ·
[C#](../csharp-analyzers/rules/constructor-dependencies.md)
