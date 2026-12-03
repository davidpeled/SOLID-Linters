import { noTypeSwitch } from "../../src/rules/no-type-switch.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();

ruleTester.run("no-type-switch", noTypeSwitch, {
  valid: [
    // Two branches are a decision, not a ladder.
    `if (shape instanceof Circle) area = 1; else if (shape instanceof Square) area = 2; else area = 0;`,
    // Different subjects.
    `if (a instanceof A) x(); else if (b instanceof B) y(); else if (c instanceof C) z();`,
    // Value comparisons are not type tests.
    `if (status === "open") a(); else if (status === "closed") b(); else if (status === "draft") c();`,
    // Discriminants are opt-in.
    `switch (event.type) { case "a": break; case "b": break; case "c": break; }`,
    `if (event.kind === "a") a(); else if (event.kind === "b") b(); else if (event.kind === "c") c();`,
    // Negated tests and nested ifs do not chain.
    `if (!(x instanceof A)) a(); else if (x !== b) b(); else if (x instanceof C) c();`,
    `switch (value) { case 1: case 2: case 3: break; }`,
    `switch (true) { case a > 1: break; case x instanceof B: break; case x instanceof C: break; }`,
  ],
  invalid: [
    {
      code: `function area(shape: Shape): number {
        if (shape instanceof Circle) return Math.PI * shape.r ** 2;
        else if (shape instanceof Square) return shape.side ** 2;
        else if (shape instanceof Triangle) return (shape.base * shape.height) / 2;
        throw new Error("unknown shape");
      }`,
      errors: [
        {
          messageId: "typeSwitch",
          data: { statement: "if/else chain", subject: "shape", count: 3 },
          line: 2,
        },
      ],
    },
    {
      code: `if (payment! instanceof Card || payment! instanceof Debit) a();
        else if (payment instanceof Cash) b();
        else if (payment instanceof Voucher) c();`,
      errors: [
        {
          messageId: "typeSwitch",
          data: { statement: "if/else chain", subject: "payment", count: 3 },
        },
      ],
    },
    {
      code: `switch (true) {
        case node instanceof A: break;
        case node instanceof B: break;
        case node instanceof C: break;
        default: break;
      }`,
      errors: [
        { messageId: "typeSwitch", data: { statement: "switch", subject: "node", count: 3 } },
      ],
    },
    {
      code: `switch (shape.constructor) { case Circle: break; case Square: break; case Triangle: break; }`,
      errors: [
        { messageId: "typeSwitch", data: { statement: "switch", subject: "shape", count: 3 } },
      ],
    },
    {
      code: `if (shape.constructor.name === "Circle") a();
        else if (shape.constructor === Square) b();
        else if ("Triangle" == shape.constructor.name) c();`,
      errors: [
        {
          messageId: "typeSwitch",
          data: { statement: "if/else chain", subject: "shape", count: 3 },
        },
      ],
    },
    {
      code: `switch (event.kind) { case "a": break; case "b": break; }`,
      options: [{ discriminants: ["kind"], minBranches: 2 }],
      errors: [
        { messageId: "typeSwitch", data: { statement: "switch", subject: "event.kind", count: 2 } },
      ],
    },
    {
      code: `if (event.type === "a") a(); else if (event.type === Kind.B) b(); else if (event.type === \`c\`) c();`,
      options: [{ discriminants: ["type"] }],
      errors: [
        {
          messageId: "typeSwitch",
          data: { statement: "if/else chain", subject: "event.type", count: 3 },
        },
      ],
    },
  ],
});
