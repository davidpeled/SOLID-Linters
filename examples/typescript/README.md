# Examples

| Folder                                                      | What                                                                                                                      |
| ----------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------- |
| [`billing-service/`](billing-service)                       | A small layered billing service that passes every rule of `eslint-plugin-solid-principles`. Use it as a reference layout. |
| [`billing-service-violations/`](billing-service-violations) | One file per rule that breaks it on purpose. Each file starts with `// expect: solid-principles/<rule>`.                  |

Both are test fixtures: `packages/eslint-plugin/tests/examples.test.ts` lints the service and expects zero problems, and lints each violation file
and expects exactly the rules named in its `expect` comment.

## The billing service

Invoices with lines and a total, paid by card or bank transfer, stored in memory, with a notifier and a clock
behind ports. The same service exists in [TypeScript](../typescript), [Python](../python) and [C#](../csharp).

The service type-checks with `tsc` (`npm run typecheck` includes it). Ports are TypeScript interfaces in `domain/interfaces` and `application/interfaces`; `bootstrap/compositionRoot.ts` wires the concrete classes, outside every layer.

## The violations

| Rule                                   | File that breaks it                            | How                                                   |
| -------------------------------------- | ---------------------------------------------- | ----------------------------------------------------- |
| SOL001 `class-size`                    | `src/application/services/statementService.ts` | A statement service with too many methods             |
| SOL002 `class-cohesion`                | `src/application/services/accountManager.ts`   | Two groups of methods that share no field             |
| SOL003 `constructor-dependencies`      | `src/application/services/checkoutService.ts`  | A constructor with six collaborators (the limit is 5) |
| SOL004 `no-type-switch`                | `src/application/services/feeCalculator.ts`    | A fee computed by testing the payment's type          |
| SOL005 `no-unsupported-override`       | `src/domain/model/lockedInvoice.ts`            | A locked invoice that throws instead of adding a line |
| SOL006 `consistent-override-signature` | `src/domain/model/discount.ts`                 | A discount that changes or hides its base's member    |
| SOL007 `max-interface-members`         | `src/domain/interfaces/invoiceGateway.ts`      | A gateway interface with too many members             |
| SOL008 `no-empty-implementation`       | `src/infrastructure/payments/cashPayment.ts`   | Cash payment implementing refunds with an empty body  |
| SOL009 `depend-on-abstractions`        | `src/application/services/invoiceExporter.ts`  | An application service importing infrastructure       |
| SOL010 `no-magic-numbers`              | `src/application/services/lateFeePolicy.ts`    | A late fee computed from unnamed numbers              |
| SOL011 `no-magic-strings`              | `src/application/services/invoiceRouter.ts`    | A router that compares and switches on raw strings    |

`solid.config.json` in the violations folder lowers the `class-size` limits (40 lines, 5 methods) so that
violation stays short; it also shows the shared config at work.
