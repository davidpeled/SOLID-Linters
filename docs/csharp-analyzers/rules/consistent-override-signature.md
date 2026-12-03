# SOL006 consistent-override-signature

`LSP` · warn. Members do not hide inherited members. Why: [docs/rules/consistent-override-signature.md](../../rules/consistent-override-signature.md).

ESLint counterpart: [`solid-principles/consistent-override-signature`](../../eslint-plugin/rules/consistent-override-signature.md). Python counterpart:
[SOL006](../../python-plugin/rules/consistent-override-signature.md).

## Rule details

The C# compiler already rejects an `override` with a different signature, so what is left is hiding: a method,
property, indexer, event or field declared `new` that hides a member of a base class (or, in an interface, of a
base interface). Callers that hold the base type still call the base member, so the derived type does not
substitute for it. The message names the hidden member. `new` on a nested type, and `new` with nothing to hide
(the compiler's CS0109), are not reported.

Examples of **incorrect** code:

```csharp
public class Discount { public decimal Apply(decimal amount) => amount; }

public sealed class LoyaltyDiscount : Discount
{
    public new decimal Apply(decimal amount) => amount * 0.9m;
}
```

Examples of **correct** code:

```csharp
public class Discount { public virtual decimal Apply(decimal amount) => amount; }

public sealed class LoyaltyDiscount : Discount
{
    public override decimal Apply(decimal amount) => amount * 0.9m;
}
```

## Options

None.
