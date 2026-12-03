# Adding the SOLID analyzers to a C# repository

This guide takes an existing .NET codebase from "no checks" to "SOLID checks in CI" with
[`SolidPrinciples.Analyzers`](../../packages/csharp-analyzers). Every step leaves the build green, so you can stop
at any point and keep what you have.

You need the .NET 8 SDK or newer (Visual Studio 2022 17.8+, Rider or VS Code with C# Dev Kit for the editor).

## 1. Install

Add the package to every project, most simply once in a `Directory.Build.props` at the repository root:

```xml
<!-- Directory.Build.props: every project gets the analyzers -->
<Project>
  <ItemGroup>
    <PackageReference Include="SolidPrinciples.Analyzers" Version="0.1.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

The package is a development dependency: it runs in the compiler and adds nothing to your build output.

## 2. See where you stand

`SOL008` (empty or throwing interface implementations) and `SOL009` (domain or application code using
infrastructure) are **errors** by default, so the first build may fail. To look before you commit to anything,
make every rule a warning for now:

```ini
# .globalconfig
is_global = true
solid.rules.no-empty-implementation.severity = warn
solid.rules.depend-on-abstractions.severity = warn
```

```sh
dotnet build
```

Problems are ordinary compiler diagnostics, `path(line,col): warning SOL00N: message`, and show inline in the
editor. Each rule has a page under [rules/](rules), linked from the diagnostic itself.

## 3. Tune the thresholds

The SRP and ISP rules count things (lines, methods, dependencies, members). In a mature codebase, raise the
numbers to just above what you have today and lower them over time. Put settings shared by every language in
`solid.config.json` at the repository root; the package finds the nearest one above each project:

```json
{
  "$schema": "https://github.com/davidpeled/solid-principles-linters/blob/main/catalog/config.schema.json",
  "rules": {
    "class-size": { "max_lines": 400, "max_methods": 25 },
    "class-cohesion": "off"
  }
}
```

C#-only settings go in `.globalconfig` and override the shared file key by key:

```ini
solid.rules.no-type-switch.discriminants = Kind
solid.shared_config = false                     # ignore solid.config.json entirely
```

## 4. Map your layers (for SOL009)

`depend-on-abstractions` needs to know which folders are layers. With no settings, a folder named `Domain`,
`Application`, `Infrastructure` or `Presentation` anywhere under the parent of the project folder is that layer,
so both common layouts work:

```
src/Billing/Domain/Model/Invoice.cs           one project, layer folders inside it
src/Billing.Domain/Model/Invoice.cs           one project per layer: the last part of the name counts
```

Code outside every layer (`Bootstrap/`, `Program.cs`) is the composition root and may use anything. Rename or
turn off layers:

```ini
solid.root = ..                                 # where layer folders are searched, relative to the project
solid.layers.infrastructure = Adapters
solid.layers.presentation = false
```

## 5. Adopt the rules in order

| Step | Codes                        | What you fix                                                                    |
| ---- | ---------------------------- | ------------------------------------------------------------------------------- |
| 1    | `SOL009`                     | Domain and application code using adapters. Introduce interfaces in the domain. |
| 2    | `SOL005`, `SOL008`           | Members that throw or do nothing. Split the base class or the interface.        |
| 3    | `SOL004`, `SOL006`           | Type switches and `new` hiding. Move behaviour into the types; override.        |
| 4    | `SOL001`, `SOL002`, `SOL003` | Classes that do too much. Split them by responsibility.                         |
| 5    | `SOL007`                     | Fat interfaces. Split them into role interfaces.                                |

Then remove the `severity = warn` lines from step 2. For problems you cannot fix yet, suppress them where they
are:

```csharp
#pragma warning disable SOL008 // Null object: auditing is off in this deployment, ISSUE-123
public void Record(AuditEntry entry) { }
#pragma warning restore SOL008
```

(For SOL008, a comment inside the empty body does the same without a pragma.)

## 6. Run it in CI

Nothing extra: `dotnet build` runs the analyzers. Add `-warnaserror` (or `<TreatWarningsAsErrors>`) to fail on
warnings too.

## Troubleshooting

| Symptom                           | Cause and fix                                                                                                   |
| --------------------------------- | --------------------------------------------------------------------------------------------------------------- |
| `SOL000` at the top of every file | A `solid.*` key or `solid.config.json` has an unknown key or a value of the wrong type; the message says which. |
| `SOL009` never reports            | The layer folders have other names or sit outside `solid.root`. Set `solid.layers.<name>` or `solid.root`.      |
| `solid.config.json` is ignored    | It is not above the project folder, `SolidConfigFile` points elsewhere, or `solid.shared_config = false`.       |
| A severity setting has no effect  | `dotnet_diagnostic.SOL00N.severity` in an `.editorconfig` or `.globalconfig` wins over `solid.*` severities.    |
| A test file is reported           | Only `*Tests.cs`, `*Test.cs` and files under a `Tests` / `*.Tests` folder below the root are treated as tests.  |
