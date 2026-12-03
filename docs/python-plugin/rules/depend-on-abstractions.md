# SOL009 depend-on-abstractions

`DIP` · error. High-level layers do not import concrete layers. Why:
[docs/rules/depend-on-abstractions.md](../../rules/depend-on-abstractions.md).

ESLint counterpart: [`solid-principles/depend-on-abstractions`](../../eslint-plugin/rules/depend-on-abstractions.md).

## Rule details

A module's layer is the innermost folder of its path (relative to the project root) that names a layer;
an import's layer is the innermost segment of the imported module that does. Only first-party imports
count: packages found in the source roots plus `first_party`. Relative imports are resolved, and
`from app import infrastructure` counts as importing `app.infrastructure`. Imports inside functions and
`if TYPE_CHECKING:` blocks count too: the dependency exists either way.

A module in one of `abstract_layers` that imports from one of `concrete_layers` is reported at the import.
Modules outside every layer (a composition root in `bootstrap/` or `main.py`) and tests may import anything.

Examples of **incorrect** code:

```python
# src/billing/application/services/invoice_service.py
from billing.infrastructure.db.sql_invoices import SqlInvoices
```

Examples of **correct** code:

```python
# src/billing/application/services/invoice_service.py
from billing.domain.interfaces.invoices import Invoices
```

## Options

```toml
[tool.solid.rules.depend-on-abstractions]
abstract_layers = ["domain", "application"]
concrete_layers = ["infrastructure", "presentation"]
```

Layer folders come from `[tool.solid.layers]` or `layers` in `solid.config.json`.
