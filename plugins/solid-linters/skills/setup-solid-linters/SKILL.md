---
name: setup-solid-linters
description: Add the SOLID linters to a project (ESLint for TypeScript/JavaScript, flake8 or solid-lint for Python, Roslyn analyzers for C#), write a shared solid.config.json with every rule at error (recommended), and run them. Use when asked to set up, install or enable SOLID linting or checks in a repository.
---

# Set up the SOLID linters

Adds the right SOLID linter for each language in the repository, configures every rule's level in one
`solid.config.json` (error is recommended), and leaves the project with a working lint command.

## 1. Detect the languages

From the repository root (the folder with `.git`), look for:

| Signs                                                                   | Language   | Then use                 |
| ----------------------------------------------------------------------- | ---------- | ------------------------ |
| `package.json` with TypeScript or JavaScript sources, `eslint.config.*` | TypeScript | `configure-eslint-solid` |
| `pyproject.toml`, `setup.cfg`, `requirements*.txt`, `*.py` sources      | Python     | `configure-python-solid` |
| `*.sln`, `*.slnx`, `*.csproj`                                           | C#         | `configure-csharp-solid` |

Ignore vendored folders (`node_modules`, `.venv`, `bin`, `obj`, `dist`). If nothing matches, say so and stop.

## 2. Choose the level

Ask once which level to use, recommending **strict: every rule `error`**. The other presets are the package
defaults (`SOL008` and `SOL009` error, the rest warn) and advisory (every rule warn). If the person already
said, or said to just do it, use strict.

## 3. Write solid.config.json

Create or update `solid.config.json` at the repository root as the `set-solid-rule-levels` skill describes. It
is shared by all three linters, so write it once even for a polyglot repository.

If the source does not use the folders `domain`, `application`, `infrastructure` and `presentation` (any
casing), find the folders that play those roles and map them, or `depend-on-abstractions` (SOL009) will report
nothing:

```json
{ "layers": { "infrastructure": "adapters", "presentation": false } }
```

Ask before guessing a mapping that is not obvious from the folder names.

## 4. Install and configure each linter

Follow the skill for each language found in step 1. Each installs the package with the project's own package
manager, wires the linter into the existing lint setup, and keeps what is already configured.

## 5. Run and report

Run each linter once and report, per rule, how many problems it found. With strict levels, a legacy codebase
may now fail its build. Do not downgrade levels on your own: offer the options (fix, raise a threshold to the
current maximum, suppress the existing cases with a reason, or use advisory for now) and let the person choose.
Do not commit unless asked.
