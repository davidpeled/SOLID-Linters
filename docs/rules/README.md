# Rules

One language-neutral page per rule: the principle it protects, why, what it reports, and a "What counts" table
that says how each plugin reads it. The codes, names, default severities and options come from
[`catalog/rules.json`](../../catalog/rules.json); each plugin's own doc pages cover its syntax and native options
([ESLint](../eslint-plugin/rules), [Python](../python-plugin/rules), [C#](../csharp-analyzers/rules)).

| Code   | Rule                                                              | Principle             | Default |
| ------ | ----------------------------------------------------------------- | --------------------- | ------- |
| SOL001 | [class-size](class-size.md)                                       | Single Responsibility | warn    |
| SOL002 | [class-cohesion](class-cohesion.md)                               | Single Responsibility | warn    |
| SOL003 | [constructor-dependencies](constructor-dependencies.md)           | Single Responsibility | warn    |
| SOL004 | [no-type-switch](no-type-switch.md)                               | Open-Closed           | warn    |
| SOL005 | [no-unsupported-override](no-unsupported-override.md)             | Liskov Substitution   | warn    |
| SOL006 | [consistent-override-signature](consistent-override-signature.md) | Liskov Substitution   | warn    |
| SOL007 | [max-interface-members](max-interface-members.md)                 | Interface Segregation | warn    |
| SOL008 | [no-empty-implementation](no-empty-implementation.md)             | Interface Segregation | error   |
| SOL009 | [depend-on-abstractions](depend-on-abstractions.md)               | Dependency Inversion  | error   |
| SOL010 | [no-magic-numbers](no-magic-numbers.md)                           | Open-Closed           | warn    |
| SOL011 | [no-magic-strings](no-magic-strings.md)                           | Open-Closed           | warn    |

Codes are never reused: a removed rule's code stays retired. A new rule takes the next free code
(see [CONTRIBUTING.md](../../CONTRIBUTING.md#adding-a-rule)).
