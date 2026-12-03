# solid-principles/constructor-dependencies

`SOL003` · SRP · warn in `recommended`. Limit the parameters of a constructor.
Why: [docs/rules/constructor-dependencies.md](../../rules/constructor-dependencies.md).

## Rule details

Counts every parameter of a class's `constructor`, parameter properties (`private readonly repo: Repo`)
included. The problem is reported on the `constructor` keyword.

Examples of **incorrect** code:

```ts
export class CheckoutService {
  constructor(
    carts: Carts,
    payments: Payments,
    shipping: Shipping,
    taxes: Taxes,
    email: Email,
    audit: Audit,
  ) {}
}
```

Examples of **correct** code:

```ts
export class CheckoutService {
  constructor(orders: OrderPlacement, fulfilment: Fulfilment, notifications: Notifications) {}
}
```

## Options

```js
"solid-principles/constructor-dependencies": ["warn", { maxDependencies: 5 }]
```
