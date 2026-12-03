# SOLID Linters

Monorepo of linting packages that check the SOLID design principles, one rule catalog for three ecosystems.

- `catalog/rules.json`: the single source of truth for every rule (code, name, principle, default severity, options
  and their defaults). Each package's tests fail when it drifts from this file. `catalog/config.schema.json` is the
  schema of `solid.config.json`, the runtime config all three plugins read.
- `packages/eslint-plugin`: `eslint-plugin-solid-principles`, ESLint flat-config plugin (TypeScript, ESM, npm
  workspace). Design and decisions: `docs/architecture/eslint-plugin.md`.
- `packages/python-plugin`: `flake8-solid-principles`, flake8 plugin and `solid-lint` CLI (Python 3.11+, uv, not
  an npm workspace). Design: `docs/architecture/python-plugin.md` (only what differs from the ESLint one).
- `packages/csharp-analyzers`: `SolidPrinciples.Analyzers`, Roslyn analyzers on NuGet (.NET 10 SDK, not an npm
  workspace). Design: `docs/architecture/csharp-analyzers.md`.

The repo is an Nx workspace: every package has a `project.json` with the same target names (`format-check`,
`lint`, `typecheck`, `build`, `test`, `package`, `bench`), and the root `project.json` (project `workspace`)
holds the repo-wide checks (`catalog`, `changelogs`, `format-check`). `npm run affected` runs every check a change
reaches; `npx nx run <project>:<target>` runs one. See CONTRIBUTING.md#nx.

Read `docs/rules/<rule>.md` (what the rule means, language-neutral) and the design doc before changing a rule's
behavior. All three plugins implement the same rules; a change to one rule's behavior belongs in all of them, or
the difference is recorded in the "What counts" table of `docs/rules/<rule>.md` and in the plugin's design doc.

## Layout

| Path                                                                  | What                                                                                     |
| --------------------------------------------------------------------- | ---------------------------------------------------------------------------------------- |
| `catalog/`                                                            | `rules.json` (the catalog), its schema, and the `solid.config.json` schema               |
| `docs/rules/`                                                         | One language-neutral page per rule: the principle, why, what counts in each language     |
| `packages/eslint-plugin/src/rules/`                                   | One file per rule, registered in `src/rules/index.ts`                                    |
| `packages/eslint-plugin/src/utils/`                                   | `create-rule.ts` (`resolveOptions`), `shared-config.ts`, `layers.ts`, `classes.ts`       |
| `packages/eslint-plugin/tests/rules/`                                 | One RuleTester suite per rule; `plugin.test.ts` checks the catalog                       |
| `docs/eslint-plugin/rules/`                                           | One doc page per rule                                                                    |
| `packages/eslint-plugin/bench/`                                       | Rule benchmark and its baseline                                                          |
| `docs/architecture/`                                                  | Design docs                                                                              |
| `examples/typescript/billing-service/`                                | Example service that must pass every rule (test fixture and reference layout)            |
| `examples/typescript/billing-service-violations/`                     | One file per rule that breaks it, headed `// expect: solid-principles/<rule>`            |
| `scripts/`                                                            | Repo-level gates: catalog, licenses, package size, changelogs, CI affected-job selection |
| `nx.json`, `project.json`, `packages/*/project.json`                  | Nx workspace: targets, their inputs (what `nx affected` diffs) and caching               |
| `packages/python-plugin/src/flake8_solid/rules/`                      | One module per rule (`SOL00N`), registered in `rules/__init__.py`                        |
| `packages/python-plugin/src/flake8_solid/settings.py`                 | Defaults, `solid.config.json` and `[tool.solid]` loading; `layers.py` classifies files   |
| `packages/python-plugin/tests/`                                       | pytest: one suite per rule in `rules/`, plus catalog, settings, CLI, checker, examples   |
| `docs/python-plugin/`                                                 | `getting-started.md` and one doc page per rule                                           |
| `examples/python/`                                                    | Same billing service and violations for Python (`# expect: SOL00N`)                      |
| `packages/csharp-analyzers/src/SolidPrinciples.Analyzers/Rules/`      | One class per rule (`SOL00N`), listed in `RuleRegistry.cs`                               |
| `packages/csharp-analyzers/src/SolidPrinciples.Analyzers/Settings.cs` | Defaults, `solid.config.json` and `solid.*` loading; `Layers.cs` classifies files        |
| `packages/csharp-analyzers/tests/`                                    | xunit: one suite per rule in `Rules/`, plus catalog, settings, JSON, examples            |
| `docs/csharp-analyzers/`                                              | `getting-started.md` and one doc page per rule                                           |
| `examples/csharp/`                                                    | Same billing service and violations for C# (`// expect: SOL00N`)                         |
| `plugins/solid-linters/`                                              | Agent plugin: skills that install the linters and set rule levels (one source)           |
| `.claude-plugin/marketplace.json`, `.github/plugin/marketplace.json`  | The plugin marketplace for Claude Code and for GitHub Copilot (same plugin list)         |

## Rules when editing this repo

- `npm run check` must pass before you finish: catalog, build, package size, changelogs, format, lint (zero
  warnings), typecheck, tests with coverage thresholds.
- A new rule starts in `catalog/rules.json` (next free `SOL` code, never reuse one) and `docs/rules/<name>.md`.
  Then, in the ESLint plugin, `npm run new-rule <kebab-name>`: fill in the rule, its tests (valid and invalid
  cases) and its doc, and add it to the rules table in `packages/eslint-plugin/README.md`. The Python and C#
  plugins get the same rule (see their sections below).
- Each rule needs a violation fixture in every `examples/*/billing-service-violations/` (the examples tests check
  every rule is covered), and the clean examples must keep passing.
- ESLint rules use `createRule` and read their options with `resolveOptions(context, name, defaults)` from
  `src/utils/create-rule.ts`, which merges the catalog defaults, `solid.config.json` and the ESLint options, and
  skips test files. Layer-aware rules classify files with `getContextLayers(context)` from `src/utils/layers.ts`.
  Never parse paths in a rule directly.
- Option names are snake_case in the catalog, `solid.config.json`, Python and C#, camelCase in ESLint options.
- Every default (thresholds, layer folders, exception names) must stay overridable through `solid.config.json`
  and the plugin's native config (`settings.solid` / rule options, `[tool.solid]`, `solid.*`).
- Re-run `npm run bench` after adding or changing a rule and compare with `packages/eslint-plugin/bench/BASELINE.md`.
- Add a changeset (`npm run changeset`) for any user-facing package change; CI fails a PR that changes a package's
  `published` files (project.json) without one, or without a CHANGELOG.md bullet for Python and C#. All packages
  are pre-1.0; the version policy is in CONTRIBUTING.md#versioning.
- Do not lower coverage thresholds, the package size budget or the benchmark budget to get a change through;
  raise them only with a stated reason.
- The agent plugin's skills (`plugins/solid-linters/skills/`, used by Claude Code and GitHub Copilot) describe how
  users install and configure the linters. Keep them agent-neutral (no tool-specific commands). When a rule, an
  option, a setting or an install step changes, update them in the same PR, and bump `version` in
  `plugins/solid-linters/.claude-plugin/plugin.json` (read by both tools), `.claude-plugin/marketplace.json` and
  `.github/plugin/marketplace.json`. `npm run check:catalog` checks the rules table and the strict preset against
  the catalog, and that the two marketplaces and plugin.json agree;
  run `claude plugin validate . && claude plugin validate plugins/solid-linters` when the plugin changes.
- TypeScript is pinned to 6.0.x because typescript-eslint does not support TypeScript 7 yet.
- Keep the author fields, LICENSE and NOTICE in sync. Author: David (https://github.com/davidpeled).
- Keep secrets out of this repo.
- A target that reads files outside its package (catalog, examples, docs) lists them in its `inputs` in
  `project.json`, or `nx affected` skips it when only those files change.

## Rules when editing the Python plugin

- In `packages/python-plugin`, these must pass: `uv run ruff format --check .`, `uv run ruff check .`,
  `uv run mypy` (strict), `uv run coverage run -m pytest && uv run coverage report` (95% branch coverage).
- A new rule keeps its catalog code, gets a rules module, `tests/rules/test_<name>.py`,
  `docs/python-plugin/rules/<name>.md` headed `# SOL00N <name>`, a README row and a violation file in
  `examples/python/billing-service-violations/src/`. `tests/test_plugin.py` checks all of them against the catalog.
- Rules iterate `context.nodes(ast.ClassDef)` (statements collected once per file) and read `context.layer` and
  `context.imports`. Never run `ast.walk` over the whole module in a rule, and never parse paths in a rule.
- Every default stays overridable through `solid.config.json` and `[tool.solid]`.
- Re-run `uv run python bench/run.py --files 1000` after changing a rule and compare with `bench/BASELINE.md`.
- The package has no runtime dependencies; keep it that way (flake8 is an optional extra).
- Releases are tag-driven (`python-v<version>`), not Changesets. A user-facing change gets a bullet under
  `## Unreleased` in `packages/python-plugin/CHANGELOG.md` (format: CONTRIBUTING.md#changelogs). A PR that
  only touches Python still needs an empty changeset for the CI check.

## Rules when editing the C# analyzers

- In `packages/csharp-analyzers`, these must pass: `dotnet restore SolidPrinciples.Analyzers.sln --locked-mode`,
  `dotnet format SolidPrinciples.Analyzers.sln --verify-no-changes`, `dotnet build -c Release` (warnings are
  errors), `dotnet test -c Release -p:CollectCoverage=true` (95% line and branch coverage).
- A new rule keeps its catalog code, gets a class in `Rules/` listed in `RuleRegistry`, a `Rules/<Name>Tests.cs`,
  `docs/csharp-analyzers/rules/<name>.md` headed `# SOL00N <name>`, a README row and a violation file in
  `examples/csharp/billing-service-violations/`. `PackageTests` checks all of them against the catalog.
- Rules read `context.Index` (types, ifs, switches and names collected once per file), `context.Layer` and
  `context.LayerOf(type)`, and report through `context.Report`, which applies the configured severity. Never parse
  paths in a rule.
- Every default stays overridable through `solid.config.json` and `solid.*` keys in `.globalconfig`.
- The analyzer targets netstandard2.0 and builds against Microsoft.CodeAnalysis.CSharp 4.8 (the .NET 8 SDK) so it
  loads in every supported host. Do not raise it without a stated reason.
- The package has no dependencies (it reads `solid.config.json` with its own small JSON reader); keep it that way.
- Re-run the benchmark (`dotnet run -c Release --project bench/SolidPrinciples.Analyzers.Bench -- --files 1000`)
  after changing a rule and compare with `bench/BASELINE.md`.
- Releases are tag-driven (`csharp-v<version>`), not Changesets. A user-facing change gets a bullet under
  `## Unreleased` in `packages/csharp-analyzers/CHANGELOG.md`. A PR that only touches C# still needs an empty
  changeset.

## CI

- `ci.yml`: the `Workspace` job (catalog, format, changelogs, changeset present, a changelog entry for every
  package whose `published` files change unless the PR has the `no-changelog` label) runs
  `scripts/ci-affected.mjs`, which asks `nx affected` which package jobs the change reaches; those jobs run only
  their affected Nx tasks through `.github/actions/nx`: the ESLint plugin on Node 22 and 24, the Python plugin on
  3.11 and 3.14, the C# analyzers on .NET 10, and each package's rule benchmark. A change to `nx.json`, `ci.yml`
  or `catalog/` runs everything. The `PR checks` job aggregates them for branch protection
  (`.github/rulesets/main.json`); a skipped job passes.
- `security.yml`: npm audit, signatures, license check, pip-audit, NuGet audit, dependency review, CodeQL, OSV (same scans as the author's other repos). See SECURITY.md.
- `release.yml`: Changesets version PR, then npm publish of `eslint-plugin-solid-principles` with provenance (trusted publishing, `npm` environment). See CONTRIBUTING.md.
- `release-python.yml`: on a `python-v*` tag, runs the Nx checks, builds and publishes `flake8-solid-principles` to PyPI (trusted publishing, `pypi` environment).
- `tag-csharp.yml`: on a push to main that bumps the C# `<Version>`, creates the `csharp-v<version>` tag and dispatches `release-csharp.yml` on it.
- `release-csharp.yml`: on a `csharp-v*` tag (pushed or dispatched), runs the Nx checks, packs and publishes `SolidPrinciples.Analyzers` to nuget.org (trusted publishing, `nuget` environment, `NUGET_USER` secret).
