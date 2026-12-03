# solid-principles/no-type-switch

`SOL004` · OCP · warn in `recommended`. Disallow `if`/`else` and `switch` ladders over the runtime type of
a value. Why: [docs/rules/no-type-switch.md](../../rules/no-type-switch.md).

## Rule details

A ladder is an `if`/`else if` chain or a `switch` with at least `minBranches` branches that test the type of
the same expression (compared by source text):

- `x instanceof T` (also `x instanceof A || x instanceof B` as one branch),
- `x.constructor === T` and `x.constructor.name === "T"`,
- `switch (true) { case x instanceof T: ... }` and `switch (x.constructor) { case T: ... }`,
- with `discriminants: ["kind"]`, `x.kind === "circle"` and `switch (x.kind)`.

`typeof` checks are not type switches: they normalize primitive input, which has no polymorphism to move to.

Examples of **incorrect** code:

```ts
export function feeFor(payment: Payment): number {
  if (payment instanceof Card) return payment.amount * 0.015;
  else if (payment instanceof BankTransfer) return 0.5;
  else if (payment instanceof Cash) return 0;
  throw new RangeError("unknown payment");
}
```

Examples of **correct** code:

```ts
export interface IPaymentMethod {
  fee(amount: number): number;
}

export function feeFor(method: IPaymentMethod, amount: number): number {
  return method.fee(amount);
}
```

## Options

```js
"solid-principles/no-type-switch": ["warn", { minBranches: 3, discriminants: [] }]
```
