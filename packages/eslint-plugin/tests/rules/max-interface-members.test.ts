import { maxInterfaceMembers } from "../../src/rules/max-interface-members.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();
const members = (count: number): string =>
  Array.from({ length: count }, (_, index) => `m${index}(): void;`).join("\n");

ruleTester.run("max-interface-members", maxInterfaceMembers, {
  valid: [
    `interface IOrderReader { ${members(7)} }`,
    // Overloads count once; inherited members do not count.
    `interface IParser extends IBase { parse(a: string): void; parse(a: Buffer): void; ${members(6)} }`,
    { code: `interface IThree { a: string; b(): void; c?: number }`, options: [{ maxMembers: 3 }] },
    // Type aliases are not interfaces.
    `type Wide = { ${members(10)} };`,
  ],
  invalid: [
    {
      code: `interface IOrderRepository {
        find(id: string): Order;
        findAll(): Order[];
        save(order: Order): void;
        delete(id: string): void;
        exportCsv(): string;
        importCsv(csv: string): void;
        sendReport(email: string): void;
        archive(): void;
      }`,
      errors: [
        {
          messageId: "tooManyMembers",
          data: { name: "IOrderRepository", count: 8, max: 7 },
        },
      ],
    },
    {
      code: `interface ICallable { (): void; new (): ICallable; [key: string]: unknown; ["computed"]: 1 }`,
      options: [{ maxMembers: 3 }],
      errors: [{ messageId: "tooManyMembers", data: { name: "ICallable", count: 4, max: 3 } }],
    },
  ],
});
