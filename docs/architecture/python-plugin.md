# Python plugin: design

`flake8-solid-principles` implements the same eleven rules as the ESLint plugin, with the same codes, names, option
names and defaults (all from `catalog/rules.json`). This page only records what differs; the shared design is in
[eslint-plugin.md](eslint-plugin.md).

## Front ends

- **flake8 plugin** (`plugin.py`, entry point `SOL`): flake8 hands it the parsed tree. flake8 has no severities,
  so it reports every problem; `# noqa: SOL00N` works as usual.
- **`solid-lint` CLI** (`cli.py`): for Ruff projects and projects with no linter. It knows each rule's severity,
  fails on errors only (or above `--max-warnings N`), supports `--select`, `--ignore`, `--list-rules` and
  `# noqa`, and reads the same settings.

Both call `checker.check_tree`, so they report the same problems. The package has no runtime dependencies;
flake8 is an optional extra.

## Settings

`settings.py` builds a `Settings` per project: the catalog defaults, then the nearest `solid.config.json` above
the file, then `[tool.solid]` in the nearest `pyproject.toml`, key by key. `[tool.solid] shared_config = false`
ignores the JSON file. An invalid setting is reported as `SOL000` on line 1 of every file, with the key and what
was expected, instead of crashing flake8.

```toml
[tool.solid]
source_roots = ["src"]           # where first-party packages live (default: src, else the project root)

[tool.solid.layers]
infrastructure = "adapters"      # a folder name, or false to turn a layer off

[tool.solid.rules.class-size]
severity = "error"
max_methods = 15
```

## Differences

| Topic                | Python                                                                                                                                                                                                                                                                                                     |
| -------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Test files           | `test_*.py`, `*_test.py`, `conftest.py`, and anything under `tests/`, `test/` or `__tests__/` below the project root                                                                                                                                                                                       |
| Interfaces           | `Protocol` and `ABC` subclasses (or `metaclass=ABCMeta`). `class-size` skips them; `max-interface-members` counts their members                                                                                                                                                                            |
| Methods              | `def` and `async def` directly in the class body                                                                                                                                                                                                                                                           |
| Constructor          | `__init__` parameters minus `self`, keyword-only ones included                                                                                                                                                                                                                                             |
| Unsupported errors   | `raise NotImplementedError` (or a configured exception or message) as the whole body, docstrings ignored                                                                                                                                                                                                   |
| Empty implementation | `pass`, `...` or a docstring alone, in a concrete subclass, for members that are not dunders, static or abstract. Python cannot tell an interface from a base class, and the parser drops comments, so a deliberate no-op is marked with `# noqa: SOL008` and a reason; raising members are left to SOL005 |
| Type switch          | `isinstance(x, T)`, `type(x) is T` / `==` and `x.__class__` comparisons in an `if`/`elif` chain, and class patterns in `match`                                                                                                                                                                             |
| Imports              | `import` and `from ... import`, relative imports resolved against the file's package; a module's layer is its innermost layer segment                                                                                                                                                                      |

## Performance

Rules never run `ast.walk` over the module. `Context.nodes(kind)` collects every statement once per file with a
statement-only walk (classes, `if` chains, `match` and imports are all statements) and indexes them by type. That
took the benchmark from 22 ms to about 4.4 ms per 1,000 lines; the CI budget is 10 ms (see `bench/BASELINE.md`).

## Open questions

- SARIF output for `solid-lint`, for GitHub code scanning.
- Whether `max-interface-members` should count `@property` members of a Protocol as members.
