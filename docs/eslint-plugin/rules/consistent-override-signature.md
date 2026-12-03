# solid-principles/consistent-override-signature

`SOL006` · LSP · warn in `recommended`. Require an override to accept every call its base method accepts.
Why: [docs/rules/consistent-override-signature.md](../../rules/consistent-override-signature.md).

## Rule details

For each class that extends a class **declared in the same file**, every instance method is compared with
the nearest method of the same name up the chain. The override is reported when it requires more
arguments (parameters before the first optional, defaulted or rest parameter) than the base method.

TypeScript already rejects overrides with incompatible parameter types (`strictFunctionTypes` for function
properties, bivariance aside), and an override with fewer parameters is safe: JavaScript ignores the extra
arguments. Base classes imported from other files are not compared, because the rule needs no type
information; use `typescript-eslint` type-aware rules for those.

Examples of **incorrect** code:

```ts
export class Discount {
  apply(amount: number): number {
    return amount;
  }
}

export class LoyaltyDiscount extends Discount {
  override apply(amount: number, years: number): number {
    return amount * (1 - years / 100);
  }
}
```

Examples of **correct** code:

```ts
export class LoyaltyDiscount extends Discount {
  readonly #years: number;
  constructor(years: number) {
    super();
    this.#years = years;
  }
  override apply(amount: number): number {
    return amount * (1 - this.#years / 100);
  }
}
```

## Options

This rule has no options.
