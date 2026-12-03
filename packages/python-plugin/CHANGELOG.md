# flake8-solid-principles

## Unreleased

## 0.1.0

### Minor Changes

- First release: the nine rules of `eslint-plugin-solid-principles` for Python, with the same names and the codes `SOL001` to `SOL009`: `class-size`, `class-cohesion`, `constructor-dependencies`, `no-type-switch`, `no-unsupported-override`, `consistent-override-signature`, `max-interface-members`, `no-empty-implementation` and `depend-on-abstractions`.
- A flake8 plugin (`pip install "flake8-solid-principles[flake8]"`) and a standalone `solid-lint` CLI with severities and `--max-warnings`, both configured through `solid.config.json` (shared with the ESLint and C# plugins) and `[tool.solid]` in `pyproject.toml`.
