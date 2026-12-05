# SolidPrinciples.Analyzers

## Unreleased

### Minor Changes

- Two new rules, on by default as warnings: `SOL010 no-magic-numbers` reports numbers that are not named (a `const`, a `readonly` field, an enum member, a default value or the whole initializer of a variable, field or property), with an `ignored_numbers` option (default `-1, 0, 1`); `SOL011 no-magic-strings` reports string literals compared with `==` or `!=`, used as a `case` label or constant pattern, or passed to `Equals`, with an `ignored_strings` option.

## 0.1.0

### Minor Changes

- First release: the nine rules of `eslint-plugin-solid-principles` for C#, with the same names and the codes `SOL001` to `SOL009`: `class-size`, `class-cohesion`, `constructor-dependencies`, `no-type-switch`, `no-unsupported-override`, `consistent-override-signature`, `max-interface-members`, `no-empty-implementation` and `depend-on-abstractions`.
- Configured through `solid.*` keys in `.globalconfig` and the nearest `solid.config.json` (shared with the ESLint and Python plugins), which the package passes to the analyzer as an additional file. Severities from either apply to the reported diagnostics; `dotnet_diagnostic.SOL00N.severity` still wins.
