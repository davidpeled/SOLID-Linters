# SolidPrinciples.Analyzers

[![NuGet](https://img.shields.io/nuget/v/SolidPrinciples.Analyzers)](https://www.nuget.org/packages/SolidPrinciples.Analyzers)
[![CI](https://github.com/davidpeled/SOLID-Linters/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/davidpeled/SOLID-Linters/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/davidpeled/SOLID-Linters/blob/main/LICENSE)

Roslyn analyzers that check the **SOLID** design principles in C#: classes with one responsibility, behaviour
that extends without edits, subclasses that keep their base's promises, small interfaces, and policy that depends
on abstractions.

The C# counterpart of
[`eslint-plugin-solid-principles`](https://github.com/davidpeled/SOLID-Linters/tree/main/packages/eslint-plugin)
and [`flake8-solid-principles`](https://github.com/davidpeled/SOLID-Linters/tree/main/packages/python-plugin),
with the same rules, codes and options.

> **Pre-1.0.** Until 1.0, a minor version may change what a rule reports or rename a setting (the
> [changelog](https://github.com/davidpeled/SOLID-Linters/blob/main/packages/csharp-analyzers/CHANGELOG.md) says so); a patch version only fixes bugs. Rule names and codes stay the same.

## Install

```sh
dotnet add package SolidPrinciples.Analyzers
```

The package is a development dependency: it runs inside the compiler and adds nothing to your output. It works in
`dotnet build`, Visual Studio, Rider and VS Code with C# Dev Kit, on the .NET 8 SDK (Roslyn 4.8) or newer.
Warnings are compiler warnings (`SOL00N`); `SOL008` and `SOL009` are errors by default and fail the build.

Step-by-step adoption guide:
[docs/csharp-analyzers/getting-started.md](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/getting-started.md).
A complete service that passes every rule:
[examples/csharp/billing-service](https://github.com/davidpeled/SOLID-Linters/tree/main/examples/csharp/billing-service).

## Rules

| Code   | Principle | Rule                                                                                                                                                | Default | What it checks                                                               |
| ------ | --------- | --------------------------------------------------------------------------------------------------------------------------------------------------- | ------- | ---------------------------------------------------------------------------- |
| SOL001 | SRP       | [class-size](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/class-size.md)                                       | warn    | Classes, records and structs stay under a line and method budget             |
| SOL002 | SRP       | [class-cohesion](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/class-cohesion.md)                               | warn    | A class's methods share its fields (LCOM4)                                   |
| SOL003 | SRP       | [constructor-dependencies](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/constructor-dependencies.md)           | warn    | Constructors and primary constructors take at most a handful of dependencies |
| SOL004 | OCP       | [no-type-switch](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/no-type-switch.md)                               | warn    | No `is` / `GetType()` / type-pattern `switch` ladders                        |
| SOL005 | LSP       | [no-unsupported-override](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/no-unsupported-override.md)             | warn    | Overrides do not just `throw new NotSupportedException()`                    |
| SOL006 | LSP       | [consistent-override-signature](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/consistent-override-signature.md) | warn    | Members do not hide inherited members with `new`                             |
| SOL007 | ISP       | [max-interface-members](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/max-interface-members.md)                 | warn    | Interfaces stay small                                                        |
| SOL008 | ISP       | [no-empty-implementation](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/no-empty-implementation.md)             | error   | Interface members are not implemented with `{ }` or a throw                  |
| SOL009 | DIP       | [depend-on-abstractions](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/depend-on-abstractions.md)               | error   | `Domain` and `Application` do not use `Infrastructure` or `Presentation`     |
| SOL010 | OCP       | [no-magic-numbers](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/no-magic-numbers.md)                           | warn    | Numbers that carry meaning are `const`s, enum members or settings            |
| SOL011 | OCP       | [no-magic-strings](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/csharp-analyzers/rules/no-magic-strings.md)                           | warn    | No `==`, `case` or `Equals` on string literals                               |

`SOL000` is reported at the top of each file when a `solid.*` setting or `solid.config.json` cannot be used.

Tests (`*Tests.cs`, `Tests/`, `*.Tests` projects), `bin/`, `obj/` and generated code are never checked.

## Settings

Thresholds and severities can live in **`solid.config.json`**, shared with the ESLint and Python plugins, so a
polyglot repository configures them once. The package passes the nearest one above the project to the analyzer
(set the `SolidConfigFile` MSBuild property to use another). `solid.*` keys in a `.globalconfig` override it
key by key:

```json
{ "rules": { "class-size": { "severity": "error", "max_lines": 400 }, "class-cohesion": "off" } }
```

```ini
is_global = true

solid.root = ..                                   # where layer folders are searched (default: the project's parent folder)
solid.shared_config = true                        # false ignores solid.config.json
solid.layers.infrastructure = Adapters            # layer name -> folder (for SOL009); false turns a layer off
solid.rules.class-size.severity = error           # off, warn or error
solid.rules.class-size.max_lines = 400
solid.rules.no-type-switch.discriminants = Kind   # lists are comma-separated

dotnet_diagnostic.SOL004.severity = none          # the usual Roslyn severity keys win over everything
```

Each rule's options are listed on its doc page. Suppress one problem with `#pragma warning disable SOL008` or
`[SuppressMessage("SolidPrinciples", "SOL008")]`.

## License

MIT. See [LICENSE](https://github.com/davidpeled/SOLID-Linters/blob/main/packages/csharp-analyzers/LICENSE) and [NOTICE](https://github.com/davidpeled/SOLID-Linters/blob/main/packages/csharp-analyzers/NOTICE).
