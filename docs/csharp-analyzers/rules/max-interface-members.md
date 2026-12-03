# SOL007 max-interface-members

`ISP` · warn. An interface stays small. Why: [docs/rules/max-interface-members.md](../../rules/max-interface-members.md).

ESLint counterpart: [`solid-principles/max-interface-members`](../../eslint-plugin/rules/max-interface-members.md). Python counterpart:
[SOL007](../../python-plugin/rules/max-interface-members.md).

## Rule details

Counts the instance members an `interface` declares itself: methods (overloads count once), properties, events
(each name in `event EventHandler A, B;`) and indexers. Static members and members inherited from base
interfaces do not count: composing small interfaces into a larger one is how segregation is meant to work.

Examples of **incorrect** code (with `max_members = 3`):

```csharp
public interface IPaymentGateway
{
    Task Charge(Money amount);
    Task Refund(string paymentId);
    Task<IReadOnlyList<Payout>> Payouts();
    Task<IReadOnlyList<Dispute>> Disputes();
}
```

Examples of **correct** code:

```csharp
public interface ICharges { Task Charge(Money amount); Task Refund(string paymentId); }
public interface IPayouts { Task<IReadOnlyList<Payout>> Payouts(); }
```

## Options

```ini
solid.rules.max-interface-members.max_members = 7
```
