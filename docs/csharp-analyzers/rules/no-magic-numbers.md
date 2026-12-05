# SOL010 no-magic-numbers

`OCP` · warn. Name the numbers that carry meaning. Why: [docs/rules/no-magic-numbers.md](../../rules/no-magic-numbers.md).

ESLint counterpart: [`solid-principles/no-magic-numbers`](../../eslint-plugin/rules/no-magic-numbers.md). Python counterpart:
[SOL010](../../python-plugin/rules/no-magic-numbers.md).

## Rule details

Reports numeric literals (any suffix: `0.015m`, `10L`; `-5` is one value) except:

- numbers in `ignored_numbers` (by default -1, 0 and 1);
- the whole initializer of a variable, field or property, and an expression-bodied property: `var retries = 3`,
  `public decimal Vat { get; } = 0.17m`, `public int Max => 5`;
- default parameter values and attribute arguments;
- anything inside a constant definition: a `const` field or local, a `readonly` field, an `enum` member.

Parentheses, casts and `checked(...)` around a number do not change what it is. Lambdas are never constant
definitions: their bodies are checked.

Examples of **incorrect** code:

```csharp
public decimal CardFee(decimal amount) => amount * 0.015m + 0.25m;

if (attempts > 3)
{
    await Task.Delay(5000);
}
```

Examples of **correct** code:

```csharp
private const decimal CardFeeRate = 0.015m;
private const decimal CardFeeFixed = 0.25m;
private const int MaxAttempts = 3;
private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

public decimal CardFee(decimal amount) => amount * CardFeeRate + CardFeeFixed;

if (attempts > MaxAttempts)
{
    await Task.Delay(RetryDelay);
}
```

## Options

```ini
solid.rules.no-magic-numbers.ignored_numbers = -1, 0, 1
```

Numbers are compared by value: `0.5` also ignores `0.50m` and `.5f`. Giving the option replaces the default list.
An item that is not a number is reported as `SOL000`.
