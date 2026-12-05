---
name: set-solid-rule-levels
description: Set the level (off, warn or error) and thresholds of SOLID linter rules (SOL001-SOL011) for ESLint, flake8/solid-lint and the C# analyzers in one solid.config.json. Use when asked to make the SOLID rules errors, change a rule's severity, relax or tighten a threshold, or turn a rule off.
---

# Set the SOLID rule levels

All three SOLID linters (`eslint-plugin-solid-principles`, `flake8-solid-principles`,
`SolidPrinciples.Analyzers`) read the nearest `solid.config.json` above each file. Setting levels there sets them
for every language at once, so always change that file first and touch a native config only for a
language-specific exception.

## Levels

| Preset                   | What it sets                                                     | When                                     |
| ------------------------ | ---------------------------------------------------------------- | ---------------------------------------- |
| **strict (recommended)** | Every rule `error`                                               | New code, or once a codebase is clean    |
| defaults                 | The package defaults: `SOL008` and `SOL009` error, the rest warn | The person explicitly wants the defaults |
| advisory                 | Every rule `warn`                                                | A first look at a large legacy codebase  |

Recommend **strict**. Use another preset only when the person asks for it. If strict would fail a build that
has to stay green today, prefer raising a threshold to the current maximum (and lowering it over time) or
suppressing the few existing cases over downgrading a rule to `warn`; say which you did.

## The rules

| Code   | Rule                            | Principle | Package default | Options (defaults)                                                                                         |
| ------ | ------------------------------- | --------- | --------------- | ---------------------------------------------------------------------------------------------------------- |
| SOL001 | `class-size`                    | SRP       | warn            | `max_lines` (300), `max_methods` (20)                                                                      |
| SOL002 | `class-cohesion`                | SRP       | warn            | `max_components` (1), `min_methods` (4)                                                                    |
| SOL003 | `constructor-dependencies`      | SRP       | warn            | `max_dependencies` (5)                                                                                     |
| SOL004 | `no-type-switch`                | OCP       | warn            | `min_branches` (3), `discriminants` (empty)                                                                |
| SOL005 | `no-unsupported-override`       | LSP       | warn            | `exceptions` (per language), `messages` (not implemented, not yet implemented, not supported, unsupported) |
| SOL006 | `consistent-override-signature` | LSP       | warn            | none                                                                                                       |
| SOL007 | `max-interface-members`         | ISP       | warn            | `max_members` (7)                                                                                          |
| SOL008 | `no-empty-implementation`       | ISP       | error           | `exceptions` (per language), `messages` (not implemented, not yet implemented, not supported, unsupported) |
| SOL009 | `depend-on-abstractions`        | DIP       | error           | `abstract_layers` (domain, application), `concrete_layers` (infrastructure, presentation)                  |
| SOL010 | `no-magic-numbers`              | OCP       | warn            | `ignored_numbers` (-1, 0, 1)                                                                               |
| SOL011 | `no-magic-strings`              | OCP       | warn            | `ignored_strings` (per language: `__main__` in Python, none elsewhere)                                     |

## Steps

1. Find the repository root (the folder with `.git`) and read `solid.config.json` there if it exists. Keep every
   key that is already set; only change what the person asked for.
2. Write the levels. The strict preset:

   ```json
   {
     "$schema": "https://raw.githubusercontent.com/davidpeled/SOLID-Linters/main/catalog/config.schema.json",
     "rules": {
       "class-size": "error",
       "class-cohesion": "error",
       "constructor-dependencies": "error",
       "no-type-switch": "error",
       "no-unsupported-override": "error",
       "consistent-override-signature": "error",
       "max-interface-members": "error",
       "no-empty-implementation": "error",
       "depend-on-abstractions": "error",
       "no-magic-numbers": "error",
       "no-magic-strings": "error"
     }
   }
   ```

   A rule with options takes an object instead of a string:
   `"class-size": { "severity": "error", "max_methods": 15 }`. Option names are snake_case in this file.
   `"off"` turns a rule off for every language. Only the keys `$schema`, `layers` and `rules` are allowed.

3. Look for native settings that would override the file and tell the person about each one you find (change it
   only if they asked for the level to apply everywhere):
   - ESLint: a `solid-principles/<rule>` entry in `rules` of `eslint.config.*` sets that rule's level for ESLint;
     `settings.solid.ignoreSharedConfig: true` ignores the file.
   - Python: `[tool.solid.rules.<rule>] severity` in `pyproject.toml`; `[tool.solid] shared_config = false`.
   - C#: `solid.rules.<rule>.severity` in `.globalconfig`, `solid.shared_config = false`, and above all
     `dotnet_diagnostic.SOL00N.severity` in `.editorconfig` or `.globalconfig`, which always wins.
4. Check the result with each linter the project uses and report the counts per rule:
   - `npx eslint .` (an `error` makes it exit 1);
   - `solid-lint <source folder>` (exits 1 on any error). flake8 has no severities: it reports every rule whatever
     its level, so the level matters for `solid-lint` only;
   - `dotnet build` (an `error` fails the build).
     A `SOL000` problem means the file has an unknown key or a wrong type; the message names it.
