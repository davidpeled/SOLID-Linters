# SOL003 constructor-dependencies

`SRP` · warn. A constructor takes at most a handful of dependencies. Why: [docs/rules/constructor-dependencies.md](../../rules/constructor-dependencies.md).

ESLint counterpart: [`solid-principles/constructor-dependencies`](../../eslint-plugin/rules/constructor-dependencies.md). Python counterpart:
[SOL003](../../python-plugin/rules/constructor-dependencies.md).

## Rule details

Every instance constructor of a class or struct, and the parameter list of a primary constructor
(`class CheckoutService(ICarts carts, ...)`), is counted. Records are data shapes, not services: their
parameters are fields, so records are not checked. The problem is reported on the constructor's name, or on the
type's name for a primary constructor.

Examples of **incorrect** code:

```csharp
public sealed class CheckoutService(ICarts carts, IPrices prices, ITaxes taxes, IPayments payments, IInvoices invoices, IMailer mailer);
```

Examples of **correct** code:

```csharp
public sealed class CheckoutService(ICarts carts, IPricing pricing, IPayments payments, IInvoicing invoicing);
```

## Options

```ini
solid.rules.constructor-dependencies.max_dependencies = 5
```
