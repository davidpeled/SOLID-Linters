import { noUnsupportedOverride } from "../../src/rules/no-unsupported-override.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();

ruleTester.run("no-unsupported-override", noUnsupportedOverride, {
  valid: [
    // A real override.
    `class Penguin extends Bird { move() { return this.swim(); } }`,
    // Without a base class there is nothing to substitute (see no-empty-implementation).
    `class Draft { publish() { throw new Error("not implemented"); } }`,
    // Throwing a domain error is behaviour, not a refusal.
    `class Closed extends Account { withdraw() { throw new AccountClosedError(this.id); } }`,
    // Guards before the throw, rethrows and static members are fine.
    `class Safe extends Base { run(x: number) { if (x < 0) throw new Error("not supported"); return x; } }`,
    `class Rethrow extends Base { run() { throw error; } }`,
    `class Static extends Base { static create() { throw new Error("Not implemented"); } }`,
    {
      code: `class Custom extends Base { run() { throw new TodoError(); } }`,
      options: [{ exceptions: ["Other"] }],
    },
  ],
  invalid: [
    {
      code: `class Penguin extends Bird { fly(): void { throw new Error("Penguins cannot fly: not supported"); } }`,
      errors: [
        {
          messageId: "unsupportedOverride",
          data: { name: "Penguin", method: "fly", base: "Bird" },
        },
      ],
    },
    {
      code: `class ReadOnlyList extends base.List {
        add() { throw new NotSupportedError(); }
        remove = () => { throw new errors.NotImplementedError("later"); };
        get size() { throw new Error(\`Not   Implemented\`); }
      }`,
      errors: [
        { messageId: "unsupportedOverride", line: 2 },
        { messageId: "unsupportedOverride", line: 3 },
        { messageId: "unsupportedOverride", line: 4 },
      ],
    },
    {
      code: `const Mock = class extends Service { call() { throw TodoError("x"); } };`,
      options: [{ exceptions: ["TodoError"] }],
      errors: [
        {
          messageId: "unsupportedOverride",
          data: { name: "Mock", method: "call", base: "Service" },
        },
      ],
    },
  ],
});
