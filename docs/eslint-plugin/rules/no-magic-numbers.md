# solid-principles/no-magic-numbers

`SOL010` · OCP · warn in `recommended`. Name the numbers that carry meaning.
Why: [docs/rules/no-magic-numbers.md](../../rules/no-magic-numbers.md).

## Rule details

Reports numeric literals (bigints included; `-5` is one value) except:

- numbers in `ignoredNumbers` (by default -1, 0 and 1);
- the whole initializer of a variable (`let`, `const`, `var`) or class property: `const vatRate = 0.17`;
- default values of parameters and destructured bindings: `function retry(times = 3)`;
- anything inside a constant definition: a module-level `const`, a `const` named in `UPPER_CASE`, a `readonly`
  class property, an `enum` member. Functions defined there are not constant definitions: their bodies are
  checked;
- literal types (`type Port = 80 | 443`) and numeric object keys.

`as const`, `satisfies`, `!` and type assertions around a number do not change what it is.

Examples of **incorrect** code:

```ts
export function cardFee(amount: number): number {
  return amount * 0.015 + 0.25;
}

if (attempts > 3) {
  setTimeout(retry, 5000);
}
```

Examples of **correct** code:

```ts
const CARD_FEE = { rate: 0.015, fixed: 0.25 };
const MAX_ATTEMPTS = 3;
export const RETRY_DELAY_MS = 5 * 1000;

export function cardFee(amount: number): number {
  return amount * CARD_FEE.rate + CARD_FEE.fixed;
}

if (attempts > MAX_ATTEMPTS) {
  setTimeout(retry, RETRY_DELAY_MS);
}
```

## Options

```js
"solid-principles/no-magic-numbers": ["warn", { ignoredNumbers: ["-1", "0", "1"] }]
```

The numbers are strings, as in `solid.config.json` (`"ignored_numbers": ["0", "1", "100"]`), and are compared by
value: `"0.5"` also ignores `.5` and `0.50`. Giving the option replaces the default list.
