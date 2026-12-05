# ESLint plugin: design

`eslint-plugin-solid-principles` reports code that works against the SOLID principles: classes with more than one
reason to change, branching that has to be edited for every new type, subclasses that break their base's
contract, wide interfaces and high-level code that depends on concrete low-level code. This page holds the design
every plugin shares; [python-plugin.md](python-plugin.md) and [csharp-analyzers.md](csharp-analyzers.md) only
record what differs.

## One catalog, three plugins

`catalog/rules.json` is the single source of truth: each rule's code (`SOL001` to `SOL011`), name, principle,
default severity, description and option defaults. Each package's tests load it and fail when the package drifts
(a code, a name, an option or a default that does not match). `scripts/check-catalog.mjs` checks the catalog
itself and `docs/rules/`. A rule's meaning is written once, language-neutral, in `docs/rules/<name>.md`; each
plugin's doc page covers only its syntax and options.

| Code   | Rule                            | Principle | Default | Kind                                           |
| ------ | ------------------------------- | --------- | ------- | ---------------------------------------------- |
| SOL001 | `class-size`                    | SRP       | warn    | Threshold: lines and methods per class         |
| SOL002 | `class-cohesion`                | SRP       | warn    | Metric: groups of methods that share no state  |
| SOL003 | `constructor-dependencies`      | SRP       | warn    | Threshold: constructor parameters              |
| SOL004 | `no-type-switch`                | OCP       | warn    | Pattern: if/switch ladders over a value's type |
| SOL005 | `no-unsupported-override`       | LSP       | warn    | Pattern: an override that only throws          |
| SOL006 | `consistent-override-signature` | LSP       | warn    | Pattern: an override that narrows or hides     |
| SOL007 | `max-interface-members`         | ISP       | warn    | Threshold: members per interface               |
| SOL008 | `no-empty-implementation`       | ISP       | error   | Pattern: an interface member implemented empty |
| SOL009 | `depend-on-abstractions`        | DIP       | error   | Layers: domain/application importing concretes |
| SOL010 | `no-magic-numbers`              | OCP       | warn    | Pattern: a number that is not named            |
| SOL011 | `no-magic-strings`              | OCP       | warn    | Pattern: a branch on a string literal          |

## Decisions

- **Magic values belong to Open-Closed.** `no-magic-numbers` and `no-magic-strings` are not one of the five
  principles' textbook checks, but they protect what OCP is about: a change of policy (a rate, a limit, a new
  status) should edit one definition, not every place that spells the value. They report only what is clearly
  unnamed: a number outside any named binding or constant definition, a string that decides a branch. Other
  strings (messages, keys, paths) are never reported.
- **Only what a linter can know without running the code.** SOLID is about design; the rules check the parts that
  show in the syntax (and, in C#, the compiler's symbols). Thresholds are heuristics and default to `warn`. Only
  the two rules with no false positives by design (`no-empty-implementation`, `depend-on-abstractions`) default
  to `error`.
- **No type information.** The ESLint rules work on the syntax tree alone, so the plugin runs without
  `parserOptions.projectService` and stays fast. A rule that needs to know a base class's members
  (`consistent-override-signature`, `no-empty-implementation`) looks at classes and interfaces declared in the
  same file, and says nothing about the others.
- **Test files are never checked.** `*.test.ts`, `*.spec.ts` and anything under `__tests__`, `__mocks__`, `test`
  or `tests` (relative to the ESLint working directory). Test doubles implement interfaces partially and fakes
  override to throw by design; reporting them would only teach people to disable the rules.
- **One config for every language.** `solid.config.json`, the nearest one above the linted file, sets layers and
  rule options for all three plugins ([schema](../../catalog/config.schema.json)). Each plugin's native config
  overrides it key by key. In ESLint: `settings.solid.layers` and each rule's options. `settings.solid.sharedConfig:
false` ignores the file. A rule set to `"off"` in `solid.config.json` is off even when the ESLint config turns
  it on, so a polyglot repo can switch a rule off in one place.
- **Option names** are snake_case in the catalog and `solid.config.json`, camelCase in ESLint rule options
  (`max_methods` is `maxMethods`). `resolveOptions` converts.
- **Layers are folders.** `depend-on-abstractions` is the only layer-aware rule. A file's layer is the innermost
  folder in its path that names a layer (default folders `domain`, `application`, `infrastructure`,
  `presentation`, compared without case, `-` or `_`), so nested bounded contexts work. Every folder is
  overridable, a layer can be turned off with `false`, and extra layers can be added. Which layers are abstract
  and which concrete is the rule's own option, not a layout setting.
- **Messages say what to do.** Every message names the class or member, the principle's consequence, and the
  usual fix (split the class, move behaviour into the types, split the interface, depend on a port).

## Rules

The language-neutral page of each rule (`docs/rules/<name>.md`) says what counts; what is ESLint-specific:

- `class-size` counts the lines from `class` to its closing brace and the methods declared in the body
  (methods and function-valued fields; accessors, constructors and overload signatures are not counted).
- `class-cohesion` builds a graph (LCOM4): methods are linked when they use the same `this.` member or one calls
  the other. Methods that use no instance state (pure helpers) are left out, and classes with fewer than
  `minMethods` stateful methods are skipped.
- `constructor-dependencies` counts constructor parameters, parameter properties included.
- `no-type-switch` counts `instanceof` tests, `typeof` tests and comparisons of a configured discriminant property
  (`discriminants`, empty by default because a tagged union switch is idiomatic TypeScript) on the same subject in
  one `if`/`else if` chain or `switch`.
- `no-unsupported-override` and `no-empty-implementation` share `isUnsupportedError` (`classes.ts`): an error
  class from `exceptions`, or any error whose message literal contains one of `messages`.
- `depend-on-abstractions` checks static `import`s, `export ... from` and `require`/`import()` calls with a
  literal path, resolving relative paths and `settings.solid.aliases` (for example `@/`).

## Code layout

| File                         | What                                                                           |
| ---------------------------- | ------------------------------------------------------------------------------ |
| `src/rules/<name>.ts`        | One rule per file, registered in `src/rules/index.ts`                          |
| `src/utils/create-rule.ts`   | `createRule` (docs URL, code, principle) and `resolveOptions`                  |
| `src/utils/shared-config.ts` | Finds, validates and caches `solid.config.json`                                |
| `src/utils/settings.ts`      | Reads and validates `settings.solid`                                           |
| `src/utils/layers.ts`        | Layer resolution and file classification (`getContextLayers`), `isTestFile`    |
| `src/utils/classes.ts`       | Class helpers: methods, constructors, empty bodies, unsupported errors         |
| `tests/plugin.test.ts`       | The plugin against the catalog: codes, names, severities, option defaults      |
| `tests/examples.test.ts`     | The clean billing service passes; every violation file reports what it expects |
| `bench/`                     | Rule benchmark (`npm run bench`) and its baseline                              |

## Open questions

- Should `max-interface-members` count only methods, as some ISP checkers do, or keep counting properties?
- Should `class-size` count only public methods, so private helpers extracted for readability cost nothing?
- A type-aware mode (opt-in `projectService`) would let the override rules see base classes in other files.
