# solid-principles/depend-on-abstractions

`SOL009` · DIP · error in `recommended`. Disallow high-level layers from importing concrete layers.
Why, and how layers are found: [docs/rules/depend-on-abstractions.md](../../rules/depend-on-abstractions.md).

## Rule details

The file's layer is the innermost folder in its path (relative to ESLint's working directory) that names a
layer. In a file of an `abstractLayers` layer, every `import`, `export ... from`, `import()`, `require()` and
`import x = require()` whose specifier is relative, or starts with an alias from `settings.solid.aliases`, is
resolved against the file and reported when it lands in a `concreteLayers` layer. Package imports are not
resolved. Type-only imports count: naming a concrete class in a type still couples the policy to it.
Test files (`*.test.ts`, `*.spec.ts`, `__tests__/`) are skipped.

Examples of **incorrect** code:

```ts
// src/billing/application/services/invoiceExporter.ts
import { PostgresInvoiceTable } from "../../infrastructure/persistence/postgresInvoiceTable.ts";
```

Examples of **correct** code:

```ts
// src/billing/application/services/invoiceExporter.ts
import type { IInvoiceRepository } from "../../domain/interfaces/invoiceRepository.ts";
```

## Options

```js
"solid-principles/depend-on-abstractions": ["error", {
  abstractLayers: ["domain", "application"],
  concreteLayers: ["infrastructure", "presentation"],
}]
```

Layer folders come from `settings.solid.layers` (or `layers` in `solid.config.json`):

```js
settings: { solid: { layers: { infrastructure: "adapters", presentation: false }, aliases: { "@/": "src/" } } }
```
