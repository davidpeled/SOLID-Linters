# SolidPrinciples.Analyzers

## Unreleased

## 0.1.0

### Minor Changes

- First release: the nine rules of `eslint-plugin-solid-principles` for C#, with the same names and the codes `SOL001` to `SOL009`: `class-size`, `class-cohesion`, `constructor-dependencies`, `no-type-switch`, `no-unsupported-override`, `consistent-override-signature`, `max-interface-members`, `no-empty-implementation` and `depend-on-abstractions`.
- Configured through `solid.*` keys in `.globalconfig` and the nearest `solid.config.json` (shared with the ESLint and Python plugins), which the package passes to the analyzer as an additional file. Severities from either apply to the reported diagnostics; `dotnet_diagnostic.SOL00N.severity` still wins.
