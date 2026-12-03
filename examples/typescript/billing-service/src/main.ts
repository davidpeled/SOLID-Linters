import { composeApplication } from "./bootstrap/compositionRoot.ts";

const controller = composeApplication();
await controller.issue({
  id: "inv-1",
  currency: "EUR",
  lines: [{ description: "Consulting", quantity: 3, unitPriceCents: 12_000 }],
});
const paid = await controller.pay("inv-1", "card");
console.log(paid.status, paid.body);
