import { noEmptyImplementation } from "../../src/rules/no-empty-implementation.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();

ruleTester.run("no-empty-implementation", noEmptyImplementation, {
  valid: [
    `class Printer implements IPrinter { print(doc: Doc) { this.queue.push(doc); } }`,
    // A comment says the empty body is deliberate.
    `class NullLogger implements ILogger { log() { /* a null object: dropping logs is its job */ } }`,
    // Without an interface there is nothing to segregate; constructors and static members are skipped.
    `class Plain { run() {} }`,
    `class WithCtor implements IThing { constructor() {} static none() {} }`,
    // With a base class, throwing is an override: no-unsupported-override reports it.
    `class Both extends Base implements IThing { run() { throw new Error("not implemented"); } }`,
    `class Domain implements IAccount { close() { throw new AccountLockedError(); } }`,
    // No rule checks tests: a stub that does nothing is what a test wants.
    ...["src/printer.test.ts", "src/__tests__/printer.ts", "tests/fakes/printer.ts"].map(
      (filename) => ({ code: `class FakePrinter implements IPrinter { print() {} }`, filename }),
    ),
  ],
  invalid: [
    {
      code: `class SimplePrinter implements IMultiFunctionDevice {
        print(doc: Doc) { this.spool(doc); }
        scan() {}
        fax(): void { throw new Error("Fax not supported"); }
      }`,
      errors: [
        {
          messageId: "emptyImplementation",
          data: { name: "SimplePrinter", method: "scan", interfaces: "IMultiFunctionDevice" },
        },
        {
          messageId: "throwingImplementation",
          data: { name: "SimplePrinter", method: "fax", interfaces: "IMultiFunctionDevice" },
        },
      ],
    },
    {
      code: `class Both extends Base implements IThing, IOther<string> { run() {} }`,
      errors: [
        {
          messageId: "emptyImplementation",
          data: { name: "Both", method: "run", interfaces: "IThing, IOther<string>" },
        },
      ],
    },
    {
      code: `const Stub = class implements IService { call = () => { throw new TodoError(); }; };`,
      options: [{ exceptions: ["TodoError"] }],
      errors: [
        {
          messageId: "throwingImplementation",
          data: { name: "Stub", method: "call", interfaces: "IService" },
        },
      ],
    },
  ],
});
