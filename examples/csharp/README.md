# Examples

| Folder                                                      | What                                                                                                                 |
| ----------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------- |
| [`billing-service/`](billing-service)                       | A small layered billing service that passes every rule of `SolidPrinciples.Analyzers`. Use it as a reference layout. |
| [`billing-service-violations/`](billing-service-violations) | One file per rule that breaks it on purpose. Each file starts with `// expect: SOL00N`.                              |

Both are test fixtures: `packages/csharp-analyzers/tests/SolidPrinciples.Analyzers.Tests/ExamplesTests.cs` lints the service and expects zero problems, and lints each violation file
and expects exactly the rules named in its `expect` comment.

## The billing service

Invoices with lines and a total, paid by card or bank transfer, stored in memory, with a notifier and a clock
behind ports. The same service exists in [TypeScript](../typescript), [Python](../python) and [C#](../csharp).

`Billing.csproj` references the analyzer project and its `.globalconfig` makes every SOL rule an error, so `dotnet build` (part of the C# checks) fails if the clean service breaks a rule. `dotnet run` prints a small billing run. Ports are interfaces in `Domain/Interfaces` and `Application/Interfaces`; `Bootstrap/CompositionRoot.cs` wires the concrete classes, outside every layer.

## The violations

| Rule                                   | File that breaks it                        | How                                                   |
| -------------------------------------- | ------------------------------------------ | ----------------------------------------------------- |
| SOL001 `class-size`                    | `Application/Services/StatementService.cs` | A statement service with too many methods             |
| SOL002 `class-cohesion`                | `Application/Services/AccountManager.cs`   | Two groups of methods that share no field             |
| SOL003 `constructor-dependencies`      | `Application/Services/CheckoutService.cs`  | A constructor with six collaborators (the limit is 5) |
| SOL004 `no-type-switch`                | `Application/Services/FeeCalculator.cs`    | A fee computed by testing the payment's type          |
| SOL005 `no-unsupported-override`       | `Domain/Model/LockedInvoice.cs`            | A locked invoice that throws instead of adding a line |
| SOL006 `consistent-override-signature` | `Domain/Model/Discount.cs`                 | A discount that changes or hides its base's member    |
| SOL007 `max-interface-members`         | `Domain/Interfaces/IInvoiceGateway.cs`     | A gateway interface with too many members             |
| SOL008 `no-empty-implementation`       | `Infrastructure/Payments/CashPayment.cs`   | Cash payment implementing refunds with an empty body  |
| SOL009 `depend-on-abstractions`        | `Application/Services/InvoiceExporter.cs`  | An application service importing infrastructure       |
| SOL010 `no-magic-numbers`              | `Application/Services/LateFeePolicy.cs`    | A late fee computed from unnamed numbers              |
| SOL011 `no-magic-strings`              | `Application/Services/InvoiceRouter.cs`    | A router that compares and switches on raw strings    |

`solid.config.json` in the violations folder lowers the `class-size` limits (40 lines, 5 methods) so that
violation stays short; it also shows the shared config at work.
