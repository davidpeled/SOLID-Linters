import { classCohesion } from "../../src/rules/class-cohesion.js";
import { createRuleTester } from "../setup-rule-tester.js";

const ruleTester = createRuleTester();

ruleTester.run("class-cohesion", classCohesion, {
  valid: [
    // Every method touches the same field.
    `class Cart {
      private items: string[] = [];
      add(item: string) { this.items.push(item); }
      remove(item: string) { this.items = this.items.filter((i) => i !== item); }
      count() { return this.items.length; }
      clear() { this.items = []; }
    }`,
    // Methods connect through calls, getters and arrow functions.
    `class Invoice {
      #lines: number[] = [];
      private taxRate = 0.2;
      add(amount: number) { this.#lines.push(amount); }
      get subtotal() { return this.#lines.reduce((a, b) => a + b, 0); }
      tax() { return this.subtotal * this.taxRate; }
      total = () => this.subtotal + this.tax();
      describe() { return \`\${this.total()}\`; }
    }`,
    // Stateless helpers and static methods are left out.
    `class Helpers {
      private a = 1;
      one() { return this.a; }
      two() { return 2; }
      three() { return 3; }
      static four() { return 4; }
    }`,
    // Too few stateful methods to judge.
    `class Pair { a = 1; b = 2; x() { return this.a; } y() { return this.b; } }`,
    // \`this\` inside a nested function is not the class's.
    {
      code: `class Two {
        a = 1; b = 2;
        x() { return this.a; } y() { return this.a; }
        z() { return this.b; } w() { return this.b; }
      }`,
      options: [{ maxComponents: 2 }],
    },
    `class Nested {
      a = 1;
      x() { return this.a; } y() { return this.a; } z() { return this.a; }
      w() { return this.a + function (this: { b: number }) { return this.b; }.call({ b: 1 }); }
    }`,
  ],
  invalid: [
    {
      code: `class UserManager {
        private users: string[] = [];
        private smtp = "localhost";
        addUser(name: string) { this.users.push(name); }
        listUsers() { return this.users; }
        sendEmail(to: string) { return \`\${this.smtp}:\${to}\`; }
        configureSmtp(host: string) { this.smtp = host; }
      }`,
      errors: [
        {
          messageId: "lowCohesion",
          data: {
            name: "UserManager",
            count: 2,
            groups: "[addUser, listUsers], [sendEmail, configureSmtp]",
          },
        },
      ],
    },
    {
      code: `const Report = class {
        a = 1; b = 2; c = 3;
        x() { return this.a; } y() { return this.b; } z() { return this.c; }
      };`,
      options: [{ minMethods: 3 }],
      errors: [
        {
          messageId: "lowCohesion",
          data: { name: "Report", count: 3, groups: "[x], [y], [z]" },
        },
      ],
    },
  ],
});
