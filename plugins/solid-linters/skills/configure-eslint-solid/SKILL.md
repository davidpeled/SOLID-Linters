---
name: configure-eslint-solid
description: Install and configure eslint-plugin-solid-principles (SOLID rules SOL001-SOL009) in a TypeScript or JavaScript project with ESLint flat config, with rule levels from solid.config.json (error recommended). Use when adding SOLID checks to ESLint or changing how the SOLID ESLint rules are configured.
---

# Configure the SOLID ESLint plugin

## Requirements

ESLint 9 or 10 with flat config (`eslint.config.js`, `.mjs`, `.cjs` or `.ts`), Node 20.19+, 22.13+ or 24+. No
type information is needed. If the project still uses `.eslintrc`, tell the person the plugin needs flat config
and ask before migrating.

## Steps

1. Install with the package manager the lock file shows:

   ```sh
   npm install --save-dev eslint eslint-plugin-solid-principles @typescript-eslint/parser   # package-lock.json
   pnpm add -D eslint eslint-plugin-solid-principles @typescript-eslint/parser             # pnpm-lock.yaml
   yarn add -D eslint eslint-plugin-solid-principles @typescript-eslint/parser             # yarn.lock
   ```

   Skip `@typescript-eslint/parser` if the project already has `typescript-eslint` (it includes the parser) or
   has no TypeScript.

2. Add the `recommended` config to the existing flat config, after the parser setup. Do not replace the file:

   ```js
   import solid from "eslint-plugin-solid-principles";

   export default [
     // ...the project's existing entries...
     solid.configs.recommended,
   ];
   ```

   With `typescript-eslint`'s `tseslint.config(...)`, add `solid.configs.recommended` as another argument.
   `recommended` turns on every rule and takes each rule's level from `solid.config.json` (the nearest one above
   the working directory), so the levels set there apply here too.

3. Make sure `solid.config.json` exists with the chosen levels (the `set-solid-rule-levels` skill; strict, every
   rule `error`, is recommended).

4. Only for ESLint-specific needs, add a settings block after `recommended`:

   ```js
   {
     settings: {
       solid: {
         layers: { presentation: "api" }, // rename, add or turn off (false) a layer
         aliases: { "@/": "src/" },       // import aliases that point into the source tree, for SOL009
       },
     },
     rules: { "solid-principles/class-size": ["error", { maxMethods: 15 }] }, // camelCase options here
   },
   ```

   Add `aliases` when `tsconfig.json` has `paths` that point into the source tree, or SOL009 cannot see imports
   that use them.

5. Run `npx eslint .` (or the project's lint script) and report the SOLID problems per rule. Test files
   (`*.test.*`, `*.spec.*`, `__tests__/`, `test/`, `tests/`) are never checked.
