import { noMagicNumbers } from "../../src/rules/no-magic-numbers.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();
const magic = (value: string) => ({ messageId: "magicNumber" as const, data: { value } });

ruleTester.run("no-magic-numbers", noMagicNumbers, {
  valid: [
    // Ignored by default.
    "total = total + 1 - 1 * 0;",
    "const last = items[items.length - 1];",
    // The whole value of a named binding.
    "function f() { let retries = 3; const vatRate = 0.17; var big = 10n; }",
    "class Invoice { private dueInDays = 30; static limit = -5; }",
    "function pay(amount: number, attempts = 3, { delay = 250 } = {}) {}",
    "const half = 0.5 as const;",
    // Anywhere inside a constant definition.
    "const SECONDS_PER_DAY = 60 * 60 * 24;",
    "export const limits = { daily: 1000, monthly: 20000 };",
    "function f() { const MAX_TOTAL = 100 * 1000; }",
    "class Fees { static readonly CARD = { rate: 0.015, fixed: 0.25 }; readonly retry = [100, 200]; }",
    "enum Priority { Low = 10, High = 1 << 4 }",
    // Types and keys.
    "type Port = 80 | 443; let p: Port; type Second = Tuple[2];",
    "const names = { 200: 'ok' }; function f() { const statuses = { 404: 'missing' }; }",
    // Strings and booleans are not numbers.
    "if (x === 'a' || y === true) {}",
    // A configured list.
    { code: "if (count > 2) {}", options: [{ ignoredNumbers: ["2"] }] },
    { code: "const ratio = price * 0.5;", options: [{ ignoredNumbers: ["0.50"] }] },
    // Test files are not checked.
    { code: "expect(add(2, 3)).toBe(5);", filename: "src/billing.test.ts" },
  ],
  invalid: [
    {
      code: "function fee(amount: number) { return amount * 0.015 + 25; }",
      errors: [magic("0.015"), magic("25")],
    },
    {
      code: "if (attempts > 3) retry(-5);",
      errors: [
        { ...magic("3"), column: 16 },
        { ...magic("-5"), column: 25 },
      ],
    },
    {
      // Not the whole value, and not a constant definition.
      code: "function f() { let total = price * 1.17; const fee = base + 2; }",
      errors: [magic("1.17"), magic("2")],
    },
    {
      // A module-level `let` and a non-readonly property are not constants.
      code: "let timeout = 60 * 1000; class A { delay = 2 * 500; }",
      errors: [magic("60"), magic("1000"), magic("2"), magic("500")],
    },
    {
      // A function inside a constant still runs code, so its numbers are not named.
      code: "export const fee = (amount: number) => amount * 0.03;",
      errors: [magic("0.03")],
    },
    {
      code: "items.slice(0, 10); setTimeout(run, 5000n);",
      errors: [magic("10"), magic("5000n")],
    },
    {
      code: "if (count > 1) {}",
      options: [{ ignoredNumbers: ["0"] }],
      errors: [magic("1")],
    },
  ],
});
