# C# analyzers: design

`SolidPrinciples.Analyzers` implements the same eleven rules as the ESLint and Python plugins, with the same codes,
names, option names and defaults (all from `catalog/rules.json`), as one Roslyn `DiagnosticAnalyzer`. This page
records what differs; the shared design is in [eslint-plugin.md](eslint-plugin.md).

## Packaging

- **One analyzer, eleven diagnostics, plus `SOL000`.** `SolidAnalyzer` registers a syntax-tree action per file,
  builds a `FileContext` and runs every rule that is not off. `SOL000` (error) reports an invalid setting on every
  file, with the key and what was expected, instead of throwing inside the compiler.
- **netstandard2.0 against Microsoft.CodeAnalysis.CSharp 4.8** (the .NET 8 SDK), so it loads in every supported
  compiler host: the .NET 8, 9 and 10 SDKs, Visual Studio 2022 17.8+ and Rider. The repo builds with the .NET 10
  SDK.
- **No dependencies.** `solid.config.json` is read with a small JSON reader (`Json.cs`) rather than
  System.Text.Json, which the compiler host does not guarantee to netstandard2.0 analyzers.
- **`build/SolidPrinciples.Analyzers.props`** makes `ProjectDir` visible to the analyzer and passes the nearest
  `solid.config.json` above the project (`GetPathOfFileAbove`) as an `AdditionalFile`. `SolidConfigFile` points
  it elsewhere.

## Settings

The catalog defaults, then `solid.config.json`, then `solid.*` keys in `.globalconfig` (or `.editorconfig`), key
by key:

```ini
is_global = true
solid.root = ..                                     # layer root, relative to the project (default: its parent)
solid.layers.infrastructure = Adapters              # a folder name, or false
solid.rules.class-size.max_methods = 15
solid.rules.no-type-switch.discriminants = Kind, Type
solid.rules.depend-on-abstractions.severity = warn  # off, warn or error
solid.shared_config = false                         # ignore solid.config.json
```

`Settings` are built once per compilation options (`ConditionalWeakTable` keyed on `AnalyzerOptions`) and cache
every file and namespace classification. The configured severity is applied when the diagnostic is created
(`Diagnostic.Create` with an effective severity), so `.globalconfig` severities and `dotnet_diagnostic.SOL00N.severity`
both work, the latter winning as usual.

## Differences

| Topic                | C#                                                                                                                                                                                                                      |
| -------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Test files           | `*Tests.cs`, `*Test.cs`, and any folder below the root named `test`, `tests`, `unittests`, `integrationtests`, `functionaltests` or `specs` (also as the last dotted part, as in `Billing.Tests`), plus `bin` and `obj` |
| Layers               | The innermost folder below the root that names a layer, also matching the last dotted part (`Billing.Domain`). Types from references are classified by namespace                                                        |
| Types                | Classes, records and structs for `class-size` and `class-cohesion` (static classes have no state, so cohesion skips them); interfaces for `max-interface-members`                                                       |
| Constructor          | Each instance constructor's parameters, primary constructors included. Records are skipped: their parameters are their data                                                                                             |
| Unsupported errors   | A body or `=>` that only throws a configured exception, or any exception whose message literal contains a configured phrase                                                                                             |
| Override signature   | `new` hiding a member of a base class or base interface. Narrowed parameter lists are compile errors in C#, so only hiding is reported                                                                                  |
| Empty implementation | The compiler's interface mapping (`FindImplementationForInterfaceMember`), following overrides, so explicit implementations and base-class mappings count; a comment inside the body marks it deliberate                |
| Type switch          | `is` and `is` patterns, `GetType() == typeof(T)`, type patterns in `switch` statements and expressions; `case Card:` is told apart from a constant by the binder                                                        |
| Dependencies         | `using` directives of a concrete-layer namespace, qualified names, and simple names that bind to a type declared in a concrete layer                                                                                    |

## Performance

Each file is walked once by `SyntaxIndex` (a `CSharpSyntaxWalker`), which collects types, `if`s, `switch`es, names,
qualified names and `using`s for every rule. Binding is the expensive part, so `depend-on-abstractions` binds only
names that some type in the compilation has (`Assembly.TypeNames`), and `class-cohesion` binds an identifier only
when its text is a member name of the class. The 1,000-file benchmark runs at about 3.2 ms per 1,000 lines; the CI
budget is 10 ms (see `bench/BASELINE.md`).

## Open questions

- Code fixes where the fix is unambiguous, for example `new` to `override` when the base member is virtual.
- Whether `max-interface-members` should skip members with a default implementation.
