# solid-principles/no-unsupported-override

`SOL005` · LSP · warn in `recommended`. Disallow overrides that only throw "not implemented" or "not
supported". Why: [docs/rules/no-unsupported-override.md](../../rules/no-unsupported-override.md).

## Rule details

In a class with an `extends` clause, a method, accessor or function-valued field whose body is a single
`throw` of `new X(...)` or `X(...)` where `X` is in `exceptions`, or whose first argument is a string or
template literal containing one of `messages` (case-insensitive), is reported. TypeScript cannot tell
without type information whether the base class declares the member, so every member of a derived class
is treated as an override.

Examples of **incorrect** code:

```ts
export class LockedInvoice extends Invoice {
  override addLine(_line: string): void {
    throw new Error("Adding lines is not supported on a locked invoice");
  }
}
```

Examples of **correct** code:

```ts
export class Invoice {
  addLine(line: string): void {
    if (this.locked) throw new InvoiceLockedError(this.id); // a domain rule, not a missing implementation
    this.lines.push(line);
  }
}
```

## Options

```js
"solid-principles/no-unsupported-override": ["warn", {
  exceptions: ["NotImplementedError", "NotSupportedError", "UnsupportedOperationError"],
  messages: ["not implemented", "not yet implemented", "not supported", "unsupported"],
}]
```
