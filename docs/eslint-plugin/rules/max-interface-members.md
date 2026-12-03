# solid-principles/max-interface-members

`SOL007` · ISP · warn in `recommended`. Keep interfaces small.
Why: [docs/rules/max-interface-members.md](../../rules/max-interface-members.md).

## Rule details

Counts the members an `interface` declares itself: property and method signatures (overloads of one name
count once), call, construct and index signatures. Members inherited through `extends` do not count. Type
aliases of object types are not checked.

Examples of **incorrect** code:

```ts
export interface IInvoiceGateway {
  find(id: string): Promise<Invoice>;
  findAll(): Promise<Invoice[]>;
  save(invoice: Invoice): Promise<void>;
  delete(id: string): Promise<void>;
  exportCsv(): Promise<string>;
  importCsv(csv: string): Promise<void>;
  emailReminder(id: string): Promise<void>;
  archive(before: Date): Promise<number>;
}
```

Examples of **correct** code:

```ts
export interface IInvoiceReader {
  find(id: string): Promise<Invoice>;
  findAll(): Promise<Invoice[]>;
}
export interface IInvoiceWriter {
  save(invoice: Invoice): Promise<void>;
  delete(id: string): Promise<void>;
}
export interface IInvoiceGateway extends IInvoiceReader, IInvoiceWriter {}
```

## Options

```js
"solid-principles/max-interface-members": ["warn", { maxMembers: 7 }]
```
