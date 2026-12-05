# SOLID Linters

[![CI](https://github.com/davidpeled/SOLID-Linters/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/davidpeled/SOLID-Linters/actions/workflows/ci.yml)
[![Security](https://github.com/davidpeled/SOLID-Linters/actions/workflows/security.yml/badge.svg?branch=main)](https://github.com/davidpeled/SOLID-Linters/actions/workflows/security.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

A monorepo of linting packages that check the **SOLID** design principles: classes with one responsibility,
behaviour that extends without edits, subclasses that keep their base's promises, small interfaces, and policy
that depends on abstractions. One rule catalog, three ecosystems.

| Package                                                    | Language   | Version                                                                                                                             | Changelog                                           | Description                                    |
| ---------------------------------------------------------- | ---------- | ----------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------- | ---------------------------------------------- |
| [`eslint-plugin-solid-principles`](packages/eslint-plugin) | TypeScript | [![npm](https://img.shields.io/npm/v/eslint-plugin-solid-principles)](https://www.npmjs.com/package/eslint-plugin-solid-principles) | [CHANGELOG](packages/eslint-plugin/CHANGELOG.md)    | ESLint plugin with the SOLID rules             |
| [`flake8-solid-principles`](packages/python-plugin)        | Python     | [![PyPI](https://img.shields.io/pypi/v/flake8-solid-principles)](https://pypi.org/project/flake8-solid-principles/)                 | [CHANGELOG](packages/python-plugin/CHANGELOG.md)    | flake8 plugin and `solid-lint` CLI, same rules |
| [`SolidPrinciples.Analyzers`](packages/csharp-analyzers)   | C#         | [![NuGet](https://img.shields.io/nuget/v/SolidPrinciples.Analyzers)](https://www.nuget.org/packages/SolidPrinciples.Analyzers)      | [CHANGELOG](packages/csharp-analyzers/CHANGELOG.md) | Roslyn analyzers (NuGet), same rules           |

All three packages are **pre-1.0** (0.x). Until 1.0, a minor version may change what a rule reports or rename
an option, and the changelog says so; a patch version only fixes bugs. Rule names and codes (`SOL001` to
`SOL011`) do not change. See [CONTRIBUTING.md](CONTRIBUTING.md#versioning).

Adding the ESLint plugin to your project: [packages/eslint-plugin/README.md](packages/eslint-plugin/README.md).
The Python linter: [docs/python-plugin/getting-started.md](docs/python-plugin/getting-started.md).
The C# analyzers: [docs/csharp-analyzers/getting-started.md](docs/csharp-analyzers/getting-started.md).

## Rules

Every plugin implements every rule with the same code, name, options and defaults. The single source of truth is
[`catalog/rules.json`](catalog/rules.json); each package's tests fail when it drifts from it. The linked pages say
what each rule means and what counts in each language; each plugin's docs cover its own syntax.

| Code   | Rule                                                                           | Principle | Default | What it checks                                                                                                                                      |
| ------ | ------------------------------------------------------------------------------ | --------- | ------- | --------------------------------------------------------------------------------------------------------------------------------------------------- |
| SOL001 | [`class-size`](docs/rules/class-size.md)                                       | SRP       | warn    | A class stays under a line and method budget, so it keeps one reason to change.                                                                     |
| SOL002 | [`class-cohesion`](docs/rules/class-cohesion.md)                               | SRP       | warn    | A class's methods share its state; groups of methods that share nothing are separate responsibilities.                                              |
| SOL003 | [`constructor-dependencies`](docs/rules/constructor-dependencies.md)           | SRP       | warn    | A constructor takes at most a handful of dependencies; more means the class does too much.                                                          |
| SOL004 | [`no-type-switch`](docs/rules/no-type-switch.md)                               | OCP       | warn    | No if/else or switch ladders over the runtime type of a value; use polymorphism so new types need no edits here.                                    |
| SOL005 | [`no-unsupported-override`](docs/rules/no-unsupported-override.md)             | LSP       | warn    | An override does not just throw a not-implemented or not-supported error, which breaks callers of the base type.                                    |
| SOL006 | [`consistent-override-signature`](docs/rules/consistent-override-signature.md) | LSP       | warn    | An override accepts every call its base member accepts: it does not require more arguments, drop parameters, or hide the base member.               |
| SOL007 | [`max-interface-members`](docs/rules/max-interface-members.md)                 | ISP       | warn    | An interface stays small, so clients depend only on the members they use.                                                                           |
| SOL008 | [`no-empty-implementation`](docs/rules/no-empty-implementation.md)             | ISP       | error   | A class does not implement an interface member with an empty body or a not-implemented error; the interface is too wide for it.                     |
| SOL009 | [`depend-on-abstractions`](docs/rules/depend-on-abstractions.md)               | DIP       | error   | High-level layers (domain, application) do not depend on concrete low-level layers (infrastructure, presentation).                                  |
| SOL010 | [`no-magic-numbers`](docs/rules/no-magic-numbers.md)                           | OCP       | warn    | Numbers that carry meaning are named (a constant, an enum member, a setting) instead of written inline, so a change of policy edits one definition. |
| SOL011 | [`no-magic-strings`](docs/rules/no-magic-strings.md)                           | OCP       | warn    | Code does not branch on string literals (comparisons, case labels); the values it branches on are named once as constants or an enum.               |

## One config for every language

A `solid.config.json` at the repository root is read by all three plugins, so a polyglot repo sets its thresholds
and layer folders once ([schema](catalog/config.schema.json)):

```json
{
  "$schema": "https://raw.githubusercontent.com/davidpeled/SOLID-Linters/main/catalog/config.schema.json",
  "layers": { "infrastructure": "adapters" },
  "rules": {
    "class-size": { "max_methods": 15 },
    "no-type-switch": { "severity": "error", "discriminants": ["kind", "type"] }
  }
}
```

Each plugin's native config overrides it key by key: `settings.solid` and rule options in ESLint (camelCase
option names), `[tool.solid]` in `pyproject.toml`, `solid.*` keys in `.globalconfig` for C#.

## Agent plugin for Claude Code and GitHub Copilot

The repo is also a plugin marketplace for Claude Code and GitHub Copilot. Its
[`solid-linters`](plugins/solid-linters) plugin has skills that add these linters to your own projects, write
`solid.config.json`, and set each rule's level (every rule `error` is the recommended preset):

```text
/plugin install solid-linters --marketplace davidpeled/SOLID-Linters    # Claude Code
copilot plugin marketplace add davidpeled/SOLID-Linters                 # GitHub Copilot CLI
copilot plugin install solid-linters@solid-principles-linters
```

In VS Code, see [plugins/solid-linters](plugins/solid-linters#install). Then ask, for example, "set up the SOLID
linters in this repo" or "make every SOLID rule an error".

## Requirements

- Node.js 22.18+ (the current LTS is recommended; `.nvmrc` points nvm/fnm at it)
- npm 10+ (ships with Node)
- For the Python plugin: Python 3.11+ and [uv](https://docs.astral.sh/uv/) (see [CONTRIBUTING.md](CONTRIBUTING.md#setup))
- For the C# analyzers: the [.NET 10 SDK](https://dotnet.microsoft.com/download) (see [CONTRIBUTING.md](CONTRIBUTING.md#setup))

## Getting started

```sh
npm install
npm run check   # catalog, build, package size, changelogs, format, lint, typecheck, tests + coverage
```

The repo is an [Nx](https://nx.dev) workspace: each package is an Nx project (`project.json`) with the same
targets (`format-check`, `lint`, `typecheck`, `build`, `test`, `package`, `bench`), whatever its language.
`npx nx affected -t test` runs only the tests a change reaches, `npx nx run python-plugin:test` runs one
package's, and results are cached locally. See [CONTRIBUTING.md](CONTRIBUTING.md#nx).

## Scripts

| Command                     | What it does                                             |
| --------------------------- | -------------------------------------------------------- |
| `npm run build`             | Build the ESLint plugin to `dist/`                       |
| `npm run test`              | Run the ESLint plugin's tests with coverage (Vitest)     |
| `npm run typecheck`         | Type-check the ESLint plugin and the TS example service  |
| `npm run lint` / `lint:fix` | Lint the repo's TypeScript and scripts                   |
| `npm run affected`          | Run the checks of every package a change reaches (Nx)    |
| `npm run check:all`         | Run every package's checks (needs uv and the .NET SDK)   |
| `npm run graph`             | Show the Nx project graph                                |
| `npm run format`            | Format with Prettier                                     |
| `npm run new-rule <name>`   | Scaffold a new ESLint rule (source, test, doc, registry) |
| `npm run audit`             | Check dependencies for known vulnerabilities (CVEs)      |
| `npm run check:catalog`     | Check the rule catalog, its schema and `docs/rules/`     |
| `npm run check:licenses`    | Check dependency licenses against the allow-lists        |
| `npm run check:size`        | Check the npm package size budget (after a build)        |
| `npm run check:changelogs`  | Check every package's CHANGELOG.md against its version   |
| `npm run changeset`         | Record a release note for a package change               |
| `npm run release`           | Build and publish changed packages to npm                |

## Layout

```
catalog/             rules.json (every rule, its code, principle, severity and options), its schema,
                     and the solid.config.json schema
docs/
  rules/             One language-neutral page per rule: the principle, why, what counts in each language
  architecture/      Design docs (eslint-plugin.md, python-plugin.md, csharp-analyzers.md)
  eslint-plugin/     ESLint plugin docs (rules/: one page per rule)
  python-plugin/     Python plugin docs (getting-started.md, rules/: one page per rule)
  csharp-analyzers/  C# analyzers docs (getting-started.md, rules/: one page per rule)
examples/
  typescript/        Example billing service that passes every rule, plus one broken file per rule (test fixtures)
  python/            The same for the Python plugin
  csharp/            The same for the C# analyzers
plugins/
  solid-linters/     Agent plugin (Claude Code, GitHub Copilot): skills to install and configure the linters
packages/
  eslint-plugin/     ESLint plugin (npm workspace)
  python-plugin/     flake8 plugin and solid-lint CLI (Python, uv; not an npm workspace)
  csharp-analyzers/  Roslyn analyzers NuGet package (.NET; not an npm workspace)
.changeset/          Versioning and changelogs (Changesets)
.github/workflows/   CI (catalog, checks and benchmarks per package), Security (npm audit, pip-audit, NuGet audit, dependency review, CodeQL, licenses, OSV), Release (Changesets + npm publish), Release (Python plugin, PyPI) and Release (C# analyzers, nuget.org)
```

## Releasing

Each package is versioned and released on its own, with the same version scheme and changelog layout
([CONTRIBUTING.md](CONTRIBUTING.md#versioning)):

| Package                          | Version in                                        | Changelog entry                       | Released by                                    |
| -------------------------------- | ------------------------------------------------- | ------------------------------------- | ---------------------------------------------- |
| `eslint-plugin-solid-principles` | `packages/eslint-plugin/package.json`             | a changeset (`npm run changeset`)     | merging the "chore: version packages" PR (npm) |
| `flake8-solid-principles`        | `packages/python-plugin/pyproject.toml`           | `## Unreleased` in its `CHANGELOG.md` | a `python-v<version>` tag (PyPI)               |
| `SolidPrinciples.Analyzers`      | `<Version>` in `SolidPrinciples.Analyzers.csproj` | `## Unreleased` in its `CHANGELOG.md` | a `csharp-v<version>` tag (nuget.org)          |

See [CONTRIBUTING.md](CONTRIBUTING.md#release-process) for the steps.

## Architecture

The design and the decisions behind each rule are in
[docs/architecture/eslint-plugin.md](docs/architecture/eslint-plugin.md). What changes for Python is in
[docs/architecture/python-plugin.md](docs/architecture/python-plugin.md), and for C# in
[docs/architecture/csharp-analyzers.md](docs/architecture/csharp-analyzers.md).

## Next goals

What is planned, roughly in order. Pick an unchecked item, open an issue to say you are on it, and
tick it in the PR that finishes it.

### TODO: set up the repository and the first releases

- [x] Create `davidpeled/SOLID-Linters` on GitHub, push this tree to `main`, and check that CI passes.
- [x] Apply the branch ruleset:
      `gh api -X POST repos/davidpeled/SOLID-Linters/rulesets --input .github/rulesets/main.json`.
- [ ] npm: create the `npm` environment, add a trusted publisher for `eslint-plugin-solid-principles` (workflow
      `release.yml`, environment `npm`), and merge the first "chore: version packages" PR
      ([details](CONTRIBUTING.md#release-process)).
- [ ] PyPI: add a pending trusted publisher for `flake8-solid-principles` (workflow `release-python.yml`,
      environment `pypi`), create the `pypi` environment, then tag `python-v0.1.0`.
- [ ] nuget.org: add a trusted publishing policy for `SolidPrinciples.Analyzers` (workflow
      `release-csharp.yml`, environment `nuget`), create the `nuget` environment with a `NUGET_USER` secret
      (your nuget.org profile name), then tag `csharp-v0.1.0`.
- [ ] Check each package installs in a clean project and reports `SOL009` for a domain file that imports
      infrastructure.

### Rules

- [ ] Benchmark every plugin on real codebases, not only generated files, and tune the default thresholds
      (`class-size`, `class-cohesion`, `max-interface-members`) against what they report.
- [ ] Settle the open questions in each design doc, for example counting only public members in
      `max-interface-members`, and SARIF output for `solid-lint`.
- [ ] Code fixes where a fix is unambiguous (C#: replace `new` hiding with `override` when the base is virtual).
- [ ] Ship a pre-commit hook (`.pre-commit-hooks.yaml`) for the Python plugin.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) for setup, adding rules, CI and the release process.
Everyone taking part is expected to follow the [Code of Conduct](CODE_OF_CONDUCT.md).

## Author

Created and maintained by David ([@davidpeled](https://github.com/davidpeled)). See [AUTHORS.md](AUTHORS.md)
for contributors and [NOTICE](NOTICE) for third-party acknowledgements.

## License

[MIT](LICENSE) © 2026 David
