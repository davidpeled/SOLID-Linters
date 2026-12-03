import type { IPaymentMethod, Receipt } from "../../domain/interfaces/paymentMethod.ts";
import type { Money } from "../../domain/model/money.ts";

export class CardPayment implements IPaymentMethod {
  readonly name = "card";
  readonly #feeRate: number;

  constructor(feeRate: number) {
    this.#feeRate = feeRate;
  }

  charge(amount: Money, reference: string): Promise<Receipt> {
    const charged = amount.add(amount.times(this.#feeRate));
    return Promise.resolve({ reference: `card-${reference}`, amount: charged, method: this.name });
  }
}
