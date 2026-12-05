---
name: configure-python-solid
description: Install and configure flake8-solid-principles (SOLID rules SOL001-SOL011) in a Python project, as a flake8 plugin or the solid-lint CLI for Ruff projects, with rule levels from solid.config.json (error recommended). Use when adding SOLID checks to a Python project or changing their configuration.
---

# Configure the SOLID Python linter

## Requirements

Python 3.11+. The package has no runtime dependencies; flake8 is an optional extra.

## Steps

1. Pick the front end:

   | The project uses       | Install                                               | Run                       |
   | ---------------------- | ----------------------------------------------------- | ------------------------- |
   | flake8                 | `flake8-solid-principles[flake8]` as a dev dependency | `flake8 --select SOL src` |
   | Ruff, or no linter yet | `flake8-solid-principles` as a dev dependency         | `solid-lint src`          |

   Ruff has no plugin system, so in a Ruff project run `solid-lint` next to `ruff check`.

2. Install with the project's tool:

   ```sh
   uv add --dev "flake8-solid-principles[flake8]"             # uv.lock
   poetry add --group dev "flake8-solid-principles[flake8]"   # poetry.lock
   pip install "flake8-solid-principles[flake8]"              # then add it to requirements-dev.txt
   ```

   Drop `[flake8]` when using `solid-lint` only.

3. Make sure `solid.config.json` exists with the chosen levels (the `set-solid-rule-levels` skill; strict, every
   rule `error`, is recommended). `solid-lint` fails on any `error` and only prints warnings (unless
   `--max-warnings N`). flake8 has no severities: it reports and fails on every SOL problem whatever its level.

4. Python-only settings go in `pyproject.toml` and override the shared file key by key. Add them only when needed:

   ```toml
   [tool.solid]
   source_roots = ["src"]        # default: src/ if it exists, else the project root
   first_party = ["billing"]     # only if the project's packages are not detected

   [tool.solid.layers]
   infrastructure = "adapters"   # or false to turn a layer off
   ```

   With flake8, make sure its `select` / `extend-select` includes `SOL` if the project restricts codes.

5. Wire it into the existing checks: the project's lint script or Makefile target, its pre-commit config
   (a `local` hook with `entry: solid-lint`, `language: system`, `types: [python]`, `pass_filenames: false`,
   `args: [src]`), and its CI lint step (`uv run solid-lint src`). Follow what is already there; do not add a
   tool the project does not use.

6. Run it once and report the SOLID problems per rule. Test files (`test_*.py`, `*_test.py`, `conftest.py`,
   `tests/`) are never checked. A deliberate exception is suppressed with `# noqa: SOL00N` plus a reason, on the
   line the problem is reported.
