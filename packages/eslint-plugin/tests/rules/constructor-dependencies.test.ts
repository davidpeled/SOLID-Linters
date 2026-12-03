import { constructorDependencies } from "../../src/rules/constructor-dependencies.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();

ruleTester.run("constructor-dependencies", constructorDependencies, {
  valid: [
    "class NoConstructor {}",
    `class OrderService {
      constructor(private readonly orders: Orders, private readonly clock: Clock, private readonly ids: Ids) {}
    }`,
    "class Five { constructor(a, b, c, d, e) {} }",
    { code: "class Two { constructor(a, b) {} }", options: [{ maxDependencies: 2 }] },
  ],
  invalid: [
    {
      code: `class CheckoutService {
        constructor(
          private readonly carts: Carts,
          private readonly payments: Payments,
          private readonly shipping: Shipping,
          private readonly tax: Tax,
          private readonly email: Email,
          private readonly audit: Audit,
        ) {}
      }`,
      errors: [
        {
          messageId: "tooManyDependencies",
          data: { name: "CheckoutService", count: 6, max: 5 },
          line: 2,
        },
      ],
    },
    {
      code: "const Anonymous = class { constructor(a, b, c) {} };",
      options: [{ maxDependencies: 2 }],
      errors: [{ messageId: "tooManyDependencies", data: { name: "Anonymous", count: 3, max: 2 } }],
    },
  ],
});
