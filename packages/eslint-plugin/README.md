# eslint-plugin-solid-principles

[![npm](https://img.shields.io/npm/v/eslint-plugin-solid-principles)](https://www.npmjs.com/package/eslint-plugin-solid-principles)
[![CI](https://github.com/davidpeled/SOLID-Linters/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/davidpeled/SOLID-Linters/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/davidpeled/SOLID-Linters/blob/main/LICENSE)

ESLint rules that enforce the **SOLID** design principles in TypeScript and JavaScript: classes with one
responsibility, behaviour that extends without edits, subclasses that keep their base's promises, small
interfaces, and policy that depends on abstractions.

The same rules, with the same codes and options, exist for Python
([`flake8-solid-principles`](https://github.com/davidpeled/SOLID-Linters/tree/main/packages/python-plugin))
and C# ([`SolidPrinciples.Analyzers`](https://github.com/davidpeled/SOLID-Linters/tree/main/packages/csharp-analyzers)).

> **Pre-1.0.** Until 1.0, a minor version may change what a rule reports or rename an option (the
> [changelog](https://github.com/davidpeled/SOLID-Linters/blob/main/packages/eslint-plugin/CHANGELOG.md) says so); a patch version only fixes bugs. Rule names and codes stay the same.

## Install

```sh
npm install --save-dev eslint eslint-plugin-solid-principles @typescript-eslint/parser
```

Requires ESLint 9 or 10 (flat config) and Node 20.19+, 22.13+ or 24+. No type information is needed.

## Usage

```js
// eslint.config.js
import tsParser from "@typescript-eslint/parser";
import solid from "eslint-plugin-solid-principles";

export default [
  { files: ["**/*.ts"], languageOptions: { parser: tsParser } },
  solid.configs.recommended,
];
```

`recommended` turns on every rule: the heuristic ones (size, cohesion, signatures) as warnings, the ones
with no false positives by design (`no-empty-implementation`, `depend-on-abstractions`) as errors.

## Rules

| Code   | Principle | Rule                                                                                                                                             | Default | What it checks                                                                  |
| ------ | --------- | ------------------------------------------------------------------------------------------------------------------------------------------------ | ------- | ------------------------------------------------------------------------------- |
| SOL001 | SRP       | [class-size](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/class-size.md)                                       | warn    | Classes stay under a line and method budget                                     |
| SOL002 | SRP       | [class-cohesion](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/class-cohesion.md)                               | warn    | A class's methods share its state (LCOM4)                                       |
| SOL003 | SRP       | [constructor-dependencies](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/constructor-dependencies.md)           | warn    | Constructors take at most a handful of dependencies                             |
| SOL004 | OCP       | [no-type-switch](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/no-type-switch.md)                               | warn    | No `instanceof` / constructor ladders                                           |
| SOL005 | LSP       | [no-unsupported-override](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/no-unsupported-override.md)             | warn    | Overrides do not just throw "not implemented"                                   |
| SOL006 | LSP       | [consistent-override-signature](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/consistent-override-signature.md) | warn    | Overrides do not require more arguments than the base method                    |
| SOL007 | ISP       | [max-interface-members](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/max-interface-members.md)                 | warn    | Interfaces stay small                                                           |
| SOL008 | ISP       | [no-empty-implementation](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/no-empty-implementation.md)             | error   | Interface members are not implemented with `{}` or a "not implemented" throw    |
| SOL009 | DIP       | [depend-on-abstractions](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/depend-on-abstractions.md)               | error   | `domain/` and `application/` do not import `infrastructure/` or `presentation/` |
| SOL010 | OCP       | [no-magic-numbers](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/no-magic-numbers.md)                           | warn    | Numbers that carry meaning are named constants                                  |
| SOL011 | OCP       | [no-magic-strings](https://github.com/davidpeled/SOLID-Linters/blob/main/docs/eslint-plugin/rules/no-magic-strings.md)                           | warn    | No `===` or `case` on string literals                                           |

Why each rule exists, independent of the language:
[docs/rules](https://github.com/davidpeled/SOLID-Linters/tree/main/docs/rules).

## Settings

Thresholds and severities can live in **`solid.config.json`**, which the Python and C# plugins read too, so
a polyglot repository configures them once. The plugin uses the nearest one above each linted file (for
options) and above the working directory (for the severities in `recommended`):

```json
{
  "$schema": "https://raw.githubusercontent.com/davidpeled/SOLID-Linters/main/catalog/config.schema.json",
  "layers": { "infrastructure": "adapters" },
  "rules": {
    "class-size": { "severity": "error", "max_lines": 400 },
    "class-cohesion": "off"
  }
}
```

ESLint-specific settings, and overrides of the file, go in the ESLint config. Options given to a rule there
win over `solid.config.json`, which wins over the defaults:

```js
export default [
  solid.configs.recommended,
  {
    settings: {
      solid: {
        layers: { presentation: "api" }, // rename, add (`reporting: "reports"`) or turn off (`false`) a layer
        aliases: { "@/": "src/" }, // import aliases that point into the source tree
        ignoreSharedConfig: false, // true skips solid.config.json
      },
    },
    rules: { "solid-principles/class-size": ["warn", { maxMethods: 15 }] },
  },
];
```

## License

MIT. See [LICENSE](https://github.com/davidpeled/SOLID-Linters/blob/main/LICENSE) and [NOTICE](https://github.com/davidpeled/SOLID-Linters/blob/main/NOTICE).
