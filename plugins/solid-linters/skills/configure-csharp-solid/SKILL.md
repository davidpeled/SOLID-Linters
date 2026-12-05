---
name: configure-csharp-solid
description: Install and configure the SolidPrinciples.Analyzers NuGet package (SOLID rules SOL001-SOL011, Roslyn analyzers) in a .NET solution, with rule levels from solid.config.json (error recommended). Use when adding SOLID checks to a C# project or changing their configuration.
---

# Configure the SOLID C# analyzers

## Requirements

The .NET 8 SDK or newer (Visual Studio 2022 17.8+, Rider, or VS Code with C# Dev Kit). The package is a
development dependency: it runs in the compiler and adds nothing to the build output.

## Steps

1. Add the package to every project, once, in `Directory.Build.props` at the repository root (create it if
   missing; keep what is in it):

   ```xml
   <Project>
     <ItemGroup>
       <PackageReference Include="SolidPrinciples.Analyzers" Version="0.1.0" PrivateAssets="all" />
     </ItemGroup>
   </Project>
   ```

   If the repository uses central package management (`Directory.Packages.props` with
   `ManagePackageVersionsCentrally`), put `<PackageVersion Include="SolidPrinciples.Analyzers" Version="0.1.0" />`
   there and drop `Version` from the reference. Check nuget.org for a newer version first. If the solution uses
   lock files (`packages.lock.json`), run `dotnet restore --force-evaluate`.

2. Make sure `solid.config.json` exists at the repository root with the chosen levels (the
   `set-solid-rule-levels` skill; strict, every rule `error`, is recommended). The package passes the nearest one
   above each project to the analyzer, so no extra wiring is needed.

3. Look for overrides in `.editorconfig` and `.globalconfig`: `dotnet_diagnostic.SOL00N.severity` always wins
   over `solid.config.json`. Tell the person about any you find. C#-only settings go in `.globalconfig`
   (`is_global = true`) and override the shared file key by key:

   ```ini
   solid.root = ..                           # where layer folders are searched, relative to each project
   solid.layers.infrastructure = Adapters    # or false to turn a layer off
   solid.rules.no-type-switch.discriminants = Kind
   ```

   With one project per layer (`Billing.Domain`, `Billing.Infrastructure`), the last part of the project folder
   name is the layer, so no mapping is needed.

4. Run `dotnet build` and report the SOLID diagnostics per rule. With strict levels every problem fails the
   build. Test projects (`*Tests.cs`, `*Test.cs`, folders named `Tests` or ending `.Tests`) are never checked. A
   deliberate exception is suppressed with `#pragma warning disable SOL00N // reason` around the code; for
   SOL008, a comment inside the empty body is enough.
