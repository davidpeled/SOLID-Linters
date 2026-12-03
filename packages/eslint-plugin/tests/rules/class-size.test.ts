import { classSize } from "../../src/rules/class-size.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();
const methods = (count: number, prefix = "m"): string =>
  Array.from({ length: count }, (_, index) => `${prefix}${index}() {}`).join("\n");

ruleTester.run("class-size", classSize, {
  valid: [
    `class Small { ${methods(20)} }`,
    // Constructors, accessors and overload signatures do not count.
    `class Accessors { constructor() {} get a() { return 1; } set a(v) {} ${methods(20)} }`,
    `class Overloads { run(a: string): void; run(a: number): void; run(a: unknown) {} ${methods(19)} }`,
    // Lines are counted from \`class\` to the closing brace.
    { code: `class Short {\n  a() {}\n}`, options: [{ maxLines: 3 }] },
    { code: `const Anonymous = class { ${methods(3)} };`, options: [{ maxMethods: 3 }] },
  ],
  invalid: [
    {
      code: `class Large { ${methods(21)} }`,
      errors: [{ messageId: "tooManyMethods", data: { name: "Large", methods: 21, max: 20 } }],
    },
    {
      code: `class Fields { a = () => 1; b = function () { return 2; }; c() {} }`,
      options: [{ maxMethods: 2 }],
      errors: [{ messageId: "tooManyMethods", data: { name: "Fields", methods: 3, max: 2 } }],
    },
    {
      code: `class Long {\n  a() {}\n\n}`,
      options: [{ maxLines: 3 }],
      errors: [{ messageId: "tooManyLines", data: { name: "Long", lines: 4, max: 3 } }],
    },
    {
      code: `export const Named = class {\n${methods(3)}\n};`,
      options: [{ maxLines: 2, maxMethods: 2 }],
      errors: [
        { messageId: "tooManyLines", data: { name: "Named", lines: 5, max: 2 } },
        { messageId: "tooManyMethods", data: { name: "Named", methods: 3, max: 2 } },
      ],
    },
    {
      code: `export default class { ${methods(2)} static s() {} }`,
      options: [{ maxMethods: 2 }],
      errors: [{ messageId: "tooManyMethods", data: { name: "This class", methods: 3, max: 2 } }],
    },
  ],
});
