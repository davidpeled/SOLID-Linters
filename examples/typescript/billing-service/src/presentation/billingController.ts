import type { IBillingService } from "../application/interfaces/billingService.ts";
import { Money } from "../domain/model/money.ts";

export interface IssueRequest {
  id: string;
  currency: string;
  lines: { description: string; quantity: number; unitPriceCents: number }[];
}

/** Translates requests into use-case calls. Depends on the use-case port, not the service class. */
export class BillingController {
  readonly #billing: IBillingService;

  constructor(billing: IBillingService) {
    this.#billing = billing;
  }

  async issue(request: IssueRequest): Promise<{ status: number }> {
    await this.#billing.issue(
      request.id,
      request.currency,
      request.lines.map((line) => ({
        description: line.description,
        quantity: line.quantity,
        unitPrice: new Money(line.unitPriceCents, request.currency),
      })),
    );
    return { status: 201 };
  }

  async pay(id: string, method: string): Promise<{ status: number; body: string }> {
    const receipt = await this.#billing.pay(id, method);
    return { status: 200, body: `${receipt.reference} ${receipt.amount.format()}` };
  }
}
