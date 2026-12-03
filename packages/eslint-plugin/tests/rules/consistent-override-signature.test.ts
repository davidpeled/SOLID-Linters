import { consistentOverrideSignature } from "../../src/rules/consistent-override-signature.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();

ruleTester.run("consistent-override-signature", consistentOverrideSignature, {
  valid: [
    `class Base { save(order: Order) {} }
     class Derived extends Base { save(order: Order, audit = true) {} }`,
    // Fewer parameters are fine in TypeScript: extra arguments are ignored.
    `class Base { save(order: Order, audit: boolean) {} }
     class Derived extends Base { save() {} }`,
    `class Base { save(order: Order) {} }
     class Derived extends Base { save(order?: Order, ...rest: unknown[]) {} }`,
    // Bases outside the file, accessors and static members are not compared.
    `class Derived extends Imported { save(a: string, b: string) {} }`,
    `class Base { get x() { return 1; } static make(a) {} }
     class Derived extends Base { x(a: number) {} static make(a, b) {} }`,
    // A cycle does not hang the rule.
    `class A extends B {} class B extends A { run(a, b) {} }`,
    `class Base {} class Derived extends Base { run(a: string) {} }`,
  ],
  invalid: [
    {
      code: `class Repository { find(id: string) {} }
        class CachedRepository extends Repository { find(id: string, cache: Cache) {} }`,
      errors: [
        {
          messageId: "requiresMore",
          data: {
            name: "CachedRepository",
            method: "find",
            derived: 2,
            base: "Repository",
            expected: 1,
          },
        },
      ],
    },
    {
      code: `class A { run(a?: number) {} }
        class B extends A {}
        class C extends B { run(a: number) {} }`,
      errors: [
        {
          messageId: "requiresMore",
          data: { name: "C", method: "run", derived: 1, base: "A", expected: 0 },
        },
      ],
    },
  ],
});
