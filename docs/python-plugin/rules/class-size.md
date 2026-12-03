# SOL001 class-size

`SRP` · warn. Keep a class under a line and method budget. Why: [docs/rules/class-size.md](../../rules/class-size.md).

ESLint counterpart: [`solid-principles/class-size`](../../eslint-plugin/rules/class-size.md).

## Rule details

A class is reported when it spans more than `max_lines` lines (from `class` to its last line, comments and
blank lines included) or declares more than `max_methods` methods. Dunder methods, properties and their
setters, and `@overload` stubs are not counted; a name is counted once. Protocols and ABCs are
interfaces, which [SOL007](max-interface-members.md) sizes instead.

Examples of **incorrect** code (with `max_methods = 3`):

```python
class InvoiceManager:
    def create(self, customer): ...
    def add_line(self, invoice, line): ...
    def render_pdf(self, invoice): ...
    def email(self, invoice): ...
```

Examples of **correct** code:

```python
class InvoiceService:
    def create(self, customer): ...
    def add_line(self, invoice, line): ...

class InvoiceRenderer:
    def render_pdf(self, invoice): ...
```

## Options

```toml
[tool.solid.rules.class-size]
max_lines = 300
max_methods = 20
```
