# flake8-solid-principles

[![PyPI](https://img.shields.io/pypi/v/flake8-solid-principles)](https://pypi.org/project/flake8-solid-principles/)
[![Python versions](https://img.shields.io/pypi/pyversions/flake8-solid-principles)](https://pypi.org/project/flake8-solid-principles/)
[![CI](https://github.com/davidpeled/SOLID-Linters/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/davidpeled/SOLID-Linters/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/davidpeled/SOLID-Linters/blob/main/LICENSE)

flake8 plugin and CLI that enforce the **SOLID** design principles in Python: classes with one
responsibility, behaviour that extends without edits, subclasses that keep their base's promises, small
protocols, and policy that depends on abstractions.

The Python counterpart of
[`eslint-plugin-solid-principles`](https://github.com/davidpeled/SOLID-Linters/tree/main/packages/eslint-plugin),
with the same rules, codes and options.

> **Pre-1.0.** Until 1.0, a minor version may change what a rule reports or rename a setting (the
> [changelog](https://github.com/davidpeled/SOLID-Linters/blob/main/packages/python-plugin/CHANGELOG.md) says so); a patch version only fixes bugs. Rule names and codes stay the same.

## Install

```sh
pip install "flake8-solid-principles[flake8]"   # flake8 plugin + solid-lint CLI
pip install flake8-solid-principles             # solid-lint CLI only
```

Requires Python 3.11 or newer. No runtime dependencies. With uv: `uv add --dev "flake8-solid-principles[flake8]"`.

## Usage

```sh
flake8 --select SOL src/    # through flake8 (rules switch on as soon as the plugin is installed)
solid-lint src/             # or standalone, e.g. in a Ruff-only project
```

Both print `path:line:col: SOL00N message`; `solid-lint` adds the severity and exits 1 when any problem is an
error (or warnings exceed `--max-warnings`). `# noqa: SOL004` suppresses a problem on that line in both.
Test modules (`test_*.py`, `*_test.py`, `conftest.py`, `tests/`) are never checked.

Step-by-step adoption guide:
[docs/python-plugin/getting-started.md](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/getting-started.md).
A service that passes every rule:
[examples/python/billing-service](https://github.com/davidpeled/SOLID-Linters/tree/main/examples/python/billing-service).

## Rules

| Code   | Principle | Rule                                                                                                                                             | Default | What it checks                                                              |
| ------ | --------- | ------------------------------------------------------------------------------------------------------------------------------------------------ | ------- | --------------------------------------------------------------------------- |
| SOL001 | SRP       | [class-size](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/class-size.md)                                       | warn    | Classes stay under a line and method budget                                 |
| SOL002 | SRP       | [class-cohesion](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/class-cohesion.md)                               | warn    | A class's methods share its state (LCOM4)                                   |
| SOL003 | SRP       | [constructor-dependencies](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/constructor-dependencies.md)           | warn    | `__init__` takes at most a handful of dependencies                          |
| SOL004 | OCP       | [no-type-switch](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/no-type-switch.md)                               | warn    | No `isinstance` / `type()` / `match` class-pattern ladders                  |
| SOL005 | LSP       | [no-unsupported-override](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/no-unsupported-override.md)             | warn    | Overrides do not just `raise NotImplementedError`                           |
| SOL006 | LSP       | [consistent-override-signature](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/consistent-override-signature.md) | warn    | Overrides do not require more arguments or drop parameters                  |
| SOL007 | ISP       | [max-interface-members](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/max-interface-members.md)                 | warn    | Protocols and ABCs stay small                                               |
| SOL008 | ISP       | [no-empty-implementation](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/no-empty-implementation.md)             | error   | Concrete subclasses do not implement methods with `pass` / `...`            |
| SOL009 | DIP       | [depend-on-abstractions](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/depend-on-abstractions.md)               | error   | `domain` and `application` do not import `infrastructure` or `presentation` |
| SOL010 | OCP       | [no-magic-numbers](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/no-magic-numbers.md)                           | warn    | Numbers that carry meaning are named constants                              |
| SOL011 | OCP       | [no-magic-strings](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/python-plugin/rules/no-magic-strings.md)                           | warn    | No `==`, `in` or `case` on string literals                                  |

`SOL000` is reported at the top of a file when `solid.config.json` or `[tool.solid]` holds a value the plugin
cannot use.

## Settings

Thresholds and severities can live in **`solid.config.json`**, shared with the ESLint and C# plugins, so a
polyglot repository configures them once. `[tool.solid]` in `pyproject.toml` overrides it key by key:

```json
{ "rules": { "class-size": { "severity": "error", "max_lines": 400 }, "class-cohesion": "off" } }
```

```toml
[tool.solid]
source_roots = ["src"]          # where packages live (default: src/, else the project root)
first_party = ["billing"]       # added to the packages detected under the source roots
shared_config = true            # false ignores solid.config.json
select = []                     # solid-lint only; flake8 uses its own --select / --extend-ignore
ignore = []

[tool.solid.layers]             # layer name -> folder (for SOL009)
infrastructure = "adapters"
presentation = false            # turn a layer off

[tool.solid.rules.class-size]
severity = "error"              # off, warn or error
max_lines = 400
```

Each rule's options are listed on its doc page.

## License

MIT. See [LICENSE](https://github.com/davidpeled/SOLID-Linters/blob/main/packages/python-plugin/LICENSE) and [NOTICE](https://github.com/davidpeled/SOLID-Linters/blob/main/packages/python-plugin/NOTICE).
