import { noMagicStrings } from "../../src/rules/no-magic-strings.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();
const magic = (value: string) => ({ messageId: "magicString" as const, data: { value } });

ruleTester.run("no-magic-strings", noMagicStrings, {
  valid: [
    // Named values.
    "if (invoice.status === InvoiceStatus.Paid) {}",
    "switch (kind) { case PaymentKind.Card: break; }",
    // typeof checks and emptiness checks are not magic.
    'if (typeof value === "string" || "number" === typeof value) {}',
    'switch (typeof value) { case "object": break; }',
    'if (name === "" || name !== ``) {}',
    // Strings that do not decide a branch.
    'logger.info("invoice paid"); throw new Error("not found"); const key = "id";',
    'const label = status + "!"; if (x < "m") {}',
    // Template literals with substitutions are built, not compared constants.
    "if (key === `${prefix}.id`) {}",
    // A configured list.
    { code: 'if (env === "production") {}', options: [{ ignoredStrings: ["production"] }] },
    // Test files are not checked.
    { code: 'expect(status === "paid").toBe(true);', filename: "src/billing.spec.ts" },
  ],
  invalid: [
    {
      code: 'if (invoice.status === "paid") {}',
      errors: [{ ...magic("paid"), column: 24 }],
    },
    {
      code: 'if ("admin" == role || role != `guest`) {}',
      errors: [magic("admin"), magic("guest")],
    },
    {
      code: 'switch (method) { case "card": break; case "bank": break; default: }',
      errors: [magic("card"), magic("bank")],
    },
    {
      code: 'if (env === "production" || env === "staging") {}',
      options: [{ ignoredStrings: ["production"] }],
      errors: [magic("staging")],
    },
  ],
});
