# Adding the SOLID linter to a Python repository

This guide takes an existing Python codebase from "no checks" to "SOLID checks in CI" with
[`flake8-solid-principles`](../../packages/python-plugin). Every step leaves the build green, so you can
stop at any point and keep what you have.

You need Python 3.11+. The plugin reads its settings from the nearest `pyproject.toml` and the nearest
`solid.config.json` (shared with the ESLint plugin and the C# analyzers).

## 1. Install

Pick the front end that matches your tooling. Both run the same rules.

| Your project uses      | Install                                               | Run                       |
| ---------------------- | ----------------------------------------------------- | ------------------------- |
| flake8                 | `flake8-solid-principles[flake8]` as a dev dependency | `flake8 --select SOL src` |
| Ruff, or no linter yet | `flake8-solid-principles` as a dev dependency         | `solid-lint src`          |

```sh
uv add --dev "flake8-solid-principles[flake8]"              # uv
poetry add --group dev "flake8-solid-principles[flake8]"    # Poetry
pip install "flake8-solid-principles[flake8]"               # pip (add it to requirements-dev.txt)
```

Ruff has no plugin system, so in a Ruff project run `solid-lint` next to `ruff check`; they do not overlap.

flake8 has no severities: it reports every problem and fails on any of them. `solid-lint` knows each rule's
severity: it fails on errors (`SOL008`, `SOL009` by default) and only prints warnings, unless you pass
`--max-warnings N`.

## 2. See where you stand

```sh
solid-lint src
solid-lint --list-rules
```

The output is `path:line:col: SOL00N message [warn|error]`. Each rule has a page under [rules/](rules), and
the language-neutral reasoning is under [docs/rules](../rules).

## 3. Tune the thresholds

The SRP and ISP rules count things (lines, methods, dependencies, members). Start from the defaults, and
if a mature codebase reports hundreds of problems, raise the numbers to just above what you have today and
lower them over time.

Put settings shared by every language in `solid.config.json` at the repository root:

```json
{
  "$schema": "https://github.com/davidpeled/solid-principles-linters/blob/main/catalog/config.schema.json",
  "rules": {
    "class-size": { "max_lines": 400, "max_methods": 25 },
    "class-cohesion": "off"
  }
}
```

and Python-only settings in `pyproject.toml`, which override the shared file key by key:

```toml
[tool.solid.rules.no-type-switch]
severity = "error"
discriminants = ["kind"]
```

Set `shared_config = false` in `[tool.solid]` to ignore `solid.config.json`.

## 4. Map your layers (for SOL009)

`depend-on-abstractions` needs to know which folders are layers. With no settings, a folder named
`domain`, `application`, `infrastructure` or `presentation` anywhere under the source roots is that layer;
the innermost one wins, so bounded contexts can nest. Code outside every layer (`bootstrap/`, `main.py`) is
the composition root and may import anything.

```toml
[tool.solid]
source_roots = ["src"]            # default: src/ if it exists, else the project root
first_party = ["billing"]         # only if your packages are not detected under the source roots

[tool.solid.layers]
infrastructure = "adapters"       # your infrastructure layer is called adapters/
presentation = false              # no presentation layer
```

## 5. Adopt the rules in order

| Step | Codes                        | What you fix                                                             |
| ---- | ---------------------------- | ------------------------------------------------------------------------ |
| 1    | `SOL009`                     | High-level code importing adapters. Introduce Protocols in the domain.   |
| 2    | `SOL005`, `SOL008`           | Members that raise or do nothing. Split the base class or the interface. |
| 3    | `SOL004`, `SOL006`           | Type ladders and narrowed overrides. Move behaviour into the types.      |
| 4    | `SOL001`, `SOL002`, `SOL003` | Classes that do too much. Split them by responsibility.                  |
| 5    | `SOL007`                     | Fat interfaces. Split them into role interfaces.                         |

```toml
[tool.solid]
select = ["SOL009", "SOL005", "SOL008"]   # solid-lint; remove the line once all rules pass
```

For problems you cannot fix yet, suppress them where they are:

```python
class NullMailer(Mailer):
    def send(self, message: str) -> None:  # noqa: SOL008 - null object, sending nothing is correct
        pass
```

`# noqa: SOL008` works with both flake8 and `solid-lint`. A bare `# noqa` suppresses every code on the line.

## 6. Run it everywhere

**pre-commit** (`.pre-commit-config.yaml`):

```yaml
repos:
  - repo: local
    hooks:
      - id: solid-lint
        name: solid-lint
        entry: solid-lint
        language: system
        types: [python]
        pass_filenames: false
        args: [src]
```

**GitHub Actions**:

```yaml
- uses: astral-sh/setup-uv@<pinned sha>
- run: uv sync --locked
- run: uv run solid-lint src --max-warnings 0
```

`solid-lint` exits 1 on an error (or too many warnings) and 2 on a usage error.

## Troubleshooting

| Symptom                              | Cause and fix                                                                                      |
| ------------------------------------ | -------------------------------------------------------------------------------------------------- |
| `SOL009` never reports               | The layer folders have other names, or your package is not first-party. Set `[tool.solid.layers]`. |
| `SOL000 ...` at line 1 of every file | A setting in `[tool.solid]` or `solid.config.json` has the wrong type or an unknown key.           |
| A test file is reported              | Only `test_*.py`, `*_test.py`, `conftest.py` and files under `tests/` are treated as tests.        |
| flake8 does not show `SOL` codes     | The plugin is not installed in flake8's environment, or your flake8 `select` excludes `SOL`.       |
