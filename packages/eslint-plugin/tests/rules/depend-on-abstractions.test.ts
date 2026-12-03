import { dependOnAbstractions } from "../../src/rules/depend-on-abstractions.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();
const aliased = createRuleTester({
  solid: { aliases: { "@/": "src/" }, ignoreSharedConfig: true },
});
const renamed = createRuleTester({
  solid: { layers: { infrastructure: "adapters", presentation: false }, ignoreSharedConfig: true },
});

const SERVICE = "src/billing/application/services/invoice.service.ts";

ruleTester.run("depend-on-abstractions", dependOnAbstractions, {
  valid: [
    {
      filename: SERVICE,
      code: `import type { IInvoices } from "../../domain/interfaces/invoices.js";`,
    },
    { filename: SERVICE, code: `import { z } from "zod"; import x from "@/infrastructure/db";` },
    // Concrete layers may import anything; so may files outside the layers and tests.
    {
      filename: "src/billing/infrastructure/db/invoices.repository.ts",
      code: `import { Invoice } from "../../domain/model/invoice.js";`,
    },
    {
      filename: "src/billing/bootstrap/main.ts",
      code: `import { Db } from "../infrastructure/db.js";`,
    },
    {
      filename: "src/billing/application/invoice.service.test.ts",
      code: `import { Db } from "../infrastructure/db.js";`,
    },
    {
      filename: "src/billing/application/__tests__/x.ts",
      code: `import { Db } from "../../infrastructure/db.js";`,
    },
    { filename: SERVICE, code: `const x = load("../../infrastructure/db.js"); require(name);` },
    {
      filename: SERVICE,
      code: `import { Db } from "../../infrastructure/db.js";`,
      options: [{ concreteLayers: ["presentation"] }],
    },
  ],
  invalid: [
    {
      filename: SERVICE,
      code: `import { PostgresInvoices } from "../../infrastructure/persistence/postgresInvoices.repository.js";`,
      errors: [
        {
          messageId: "concreteDependency",
          data: {
            from: "application",
            to: "infrastructure",
            source: "../../infrastructure/persistence/postgresInvoices.repository.js",
          },
        },
      ],
    },
    {
      filename: "src/billing/domain/model/invoice.entity.ts",
      code: `export { Controller } from "../../presentation/controller.js";
        export * from "../../infrastructure";
        const db = await import("../../infrastructure/db.js");
        const http = require("../../presentation/http.js");
        import fs = require("../../infrastructure/fs");`,
      errors: [
        { messageId: "concreteDependency", line: 1 },
        { messageId: "concreteDependency", line: 2 },
        { messageId: "concreteDependency", line: 3 },
        { messageId: "concreteDependency", line: 4 },
        { messageId: "concreteDependency", line: 5 },
      ],
    },
  ],
});

aliased.run("depend-on-abstractions (aliases)", dependOnAbstractions, {
  valid: [
    { filename: SERVICE, code: `import { Invoice } from "@/billing/domain/model/invoice.js";` },
  ],
  invalid: [
    {
      filename: SERVICE,
      code: `import { Db } from "@/billing/infrastructure/db.js";`,
      errors: [{ messageId: "concreteDependency" }],
    },
  ],
});

renamed.run("depend-on-abstractions (layers)", dependOnAbstractions, {
  valid: [
    { filename: SERVICE, code: `import { Db } from "../../infrastructure/db.js";` },
    { filename: SERVICE, code: `import { C } from "../../presentation/c.js";` },
  ],
  invalid: [
    {
      filename: SERVICE,
      code: `import { Db } from "../../adapters/db.js";`,
      errors: [{ messageId: "concreteDependency" }],
    },
  ],
});
