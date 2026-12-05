# Examples

| Folder                                                      | What                                                                                                               |
| ----------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ |
| [`billing-service/`](billing-service)                       | A small layered billing service that passes every rule of `flake8-solid-principles`. Use it as a reference layout. |
| [`billing-service-violations/`](billing-service-violations) | One file per rule that breaks it on purpose. Each file starts with `# expect: SOL00N`.                             |

Both are test fixtures: `packages/python-plugin/tests/test_examples.py` lints the service and expects zero problems, and lints each violation file
and expects exactly the rules named in its `expect` comment.

## The billing service

Invoices with lines and a total, paid by card or bank transfer, stored in memory, with a notifier and a clock
behind ports. The same service exists in [TypeScript](../typescript), [Python](../python) and [C#](../csharp).

Idiomatic Python with no third-party dependencies; it passes `mypy --strict` and runs with `python -m billing` from `src/`. Ports are `typing.Protocol` classes; `bootstrap/composition_root.py` wires the concrete classes, outside every layer.

## The violations

| Rule                                   | File that breaks it                                     | How                                                   |
| -------------------------------------- | ------------------------------------------------------- | ----------------------------------------------------- |
| SOL001 `class-size`                    | `src/billing/application/services/statement_service.py` | A statement service with too many methods             |
| SOL002 `class-cohesion`                | `src/billing/application/services/account_manager.py`   | Two groups of methods that share no field             |
| SOL003 `constructor-dependencies`      | `src/billing/application/services/checkout_service.py`  | A constructor with six collaborators (the limit is 5) |
| SOL004 `no-type-switch`                | `src/billing/application/services/fee_calculator.py`    | A fee computed by testing the payment's type          |
| SOL005 `no-unsupported-override`       | `src/billing/domain/model/locked_invoice.py`            | A locked invoice that throws instead of adding a line |
| SOL006 `consistent-override-signature` | `src/billing/domain/model/discount.py`                  | A discount that changes or hides its base's member    |
| SOL007 `max-interface-members`         | `src/billing/domain/interfaces/invoice_gateway.py`      | A gateway interface with too many members             |
| SOL008 `no-empty-implementation`       | `src/billing/infrastructure/payments/cash_payment.py`   | Cash payment implementing refunds with an empty body  |
| SOL009 `depend-on-abstractions`        | `src/billing/application/services/invoice_exporter.py`  | An application service importing infrastructure       |
| SOL010 `no-magic-numbers`              | `src/billing/application/services/late_fee_policy.py`   | A late fee computed from unnamed numbers              |
| SOL011 `no-magic-strings`              | `src/billing/application/services/invoice_router.py`    | A router that compares and matches raw strings        |

`solid.config.json` in the violations folder lowers the `class-size` limits (40 lines, 5 methods) so that
violation stays short; it also shows the shared config at work.
