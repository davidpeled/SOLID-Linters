# SOL004 no-type-switch

`OCP` · warn. No `if`/`else` or `switch` ladders over the runtime type of a value. Why: [docs/rules/no-type-switch.md](../../rules/no-type-switch.md).

ESLint counterpart: [`solid-principles/no-type-switch`](../../eslint-plugin/rules/no-type-switch.md). Python counterpart:
[SOL004](../../python-plugin/rules/no-type-switch.md).

## Rule details

A ladder is an `if`/`else if` chain, a `switch` statement or a `switch` expression with at least `min_branches`
branches that test the type of the same expression (compared by source text):

- `x is T`, `x is T t`, `x is T { ... }`, `x is A or B` (also `x is A || x is B` as one branch),
- `x.GetType() == typeof(T)`,
- `case T t:`, `case T:`, `T =>`, `T t =>` and `A or B =>` in a switch,
- with `discriminants = Kind`, `x.Kind == ...` and `switch (x.Kind)` / `x.Kind switch { ... }` with constant cases.

A `switch` over constant values (an enum, a string) is not a type switch unless its subject is a listed
discriminant. The parser cannot tell `case Card:` from a constant, so the rule asks the binder.

Examples of **incorrect** code:

```csharp
public static decimal FeeFor(Payment payment) => payment switch
{
    Card card => card.Amount * 0.015m,
    BankTransfer => 0.50m,
    Cash => 0m,
    _ => throw new ArgumentOutOfRangeException(nameof(payment)),
};
```

Examples of **correct** code:

```csharp
public interface IPaymentMethod { decimal Fee(decimal amount); }

public static decimal FeeFor(IPaymentMethod method, decimal amount) => method.Fee(amount);
```

## Options

```ini
solid.rules.no-type-switch.min_branches = 3
solid.rules.no-type-switch.discriminants =
```
