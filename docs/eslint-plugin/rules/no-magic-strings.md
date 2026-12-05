# solid-principles/no-magic-strings

`SOL011` · OCP · warn in `recommended`. Do not branch on string literals.
Why: [docs/rules/no-magic-strings.md](../../rules/no-magic-strings.md).

## Rule details

Reports a string literal (or a template literal with no `${}`) that is an operand of `===`, `!==`, `==` or `!=`,
or the label of a `case`. Not reported: the empty string, strings in `ignoredStrings`, and comparisons with
`typeof x` (including `switch (typeof x)`), which test a language type, not a value of yours. Strings anywhere else
(messages, keys, paths) are not checked.

The rule reads syntax only. A comparison with a member of a string-literal union (`action.type === "add"`) is
checked by the compiler, but the rule cannot see the type and reports it. Name the values once
(`const PaymentKind = { Card: "card", Bank: "bank" } as const`) and compare with `PaymentKind.Card`, or turn the
rule off for reducers and parsers.

Examples of **incorrect** code:

```ts
if (invoice.status === "paid") {
  archive(invoice);
}

switch (method) {
  case "card":
    return cardFee(amount);
  case "bank":
    return bankFee(amount);
}
```

Examples of **correct** code:

```ts
export enum InvoiceStatus {
  Open = "open",
  Paid = "paid",
}

if (invoice.status === InvoiceStatus.Paid) {
  archive(invoice);
}

if (typeof amount === "number" && name !== "") {
  // typeof checks and emptiness checks are fine
}
```

## Options

```js
"solid-principles/no-magic-strings": ["warn", { ignoredStrings: [] }]
```
