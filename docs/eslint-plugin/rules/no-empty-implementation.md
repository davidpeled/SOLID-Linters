# solid-principles/no-empty-implementation

`SOL008` · ISP · error in `recommended`. Disallow implementing an interface member with an empty body or a
"not implemented" error. Why: [docs/rules/no-empty-implementation.md](../../rules/no-empty-implementation.md).

## Rule details

In a class with an `implements` clause, each instance method, accessor and function-valued field is
reported when its body is `{}` with no comment, or (when the class has no `extends` clause) a single throw
matched by `exceptions` / `messages`. A class that also extends a base class leaves throwing members to
[no-unsupported-override](no-unsupported-override.md).

Examples of **incorrect** code:

```ts
export class CashPayment implements IRefundablePayment {
  charge(amount: number): number {
    return amount;
  }
  refund(): void {}
}
```

Examples of **correct** code:

```ts
export class CashPayment implements IPayment {
  charge(amount: number): number {
    return amount;
  }
}

export class NullLogger implements ILogger {
  log(): void {
    // A null object: dropping log lines is its whole job.
  }
}
```

## Options

```js
"solid-principles/no-empty-implementation": ["error", {
  exceptions: ["NotImplementedError", "NotSupportedError", "UnsupportedOperationError"],
  messages: ["not implemented", "not yet implemented", "not supported", "unsupported"],
}]
```
