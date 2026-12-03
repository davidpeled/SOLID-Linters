# solid-principles/class-cohesion

`SOL002` · SRP · warn in `recommended`. Require a class's methods to share its state.
Why, and how cohesion is measured (LCOM4): [docs/rules/class-cohesion.md](../../rules/class-cohesion.md).

## Rule details

Each instance method, accessor and function-valued field is a node. A `this.x` or `this.#x` read or write
inside it (nested arrow functions included, nested `function`s and classes excluded, since they have their
own `this`) is a use of `x`. Two methods are linked when they use the same field, or when one uses the
other (`this.total()`, or a getter read as `this.subtotal`). Constructors, static members and methods that
use no state are left out.

Examples of **incorrect** code:

```ts
export class AccountManager {
  #accounts = new Map<string, string>();
  #smtpHost = "localhost";

  open(id: string, owner: string) {
    this.#accounts.set(id, owner);
  }
  ownerOf(id: string) {
    return this.#accounts.get(id);
  }
  sendEmail(to: string) {
    return `${this.#smtpHost}: ${to}`;
  }
  useSmtpHost(host: string) {
    this.#smtpHost = host;
  }
}
// AccountManager has 2 groups of methods that share no fields: [open, ownerOf], [sendEmail, useSmtpHost].
```

Examples of **correct** code:

```ts
export class Accounts {
  #accounts = new Map<string, string>();
  open(id: string, owner: string) {
    this.#accounts.set(id, owner);
  }
  ownerOf(id: string) {
    return this.#accounts.get(id);
  }
}

export class Mailer {
  #smtpHost = "localhost";
  send(to: string) {
    return `${this.#smtpHost}: ${to}`;
  }
  useHost(host: string) {
    this.#smtpHost = host;
  }
}
```

## Options

```js
"solid-principles/class-cohesion": ["warn", { maxComponents: 1, minMethods: 4 }]
```
