import type { IPaymentMethod, Receipt } from "../../domain/interfaces/paymentMethod.ts";
import type { Money } from "../../domain/model/money.ts";

export class BankTransferPayment implements IPaymentMethod {
  readonly name = "bank-transfer";
  readonly #iban: string;

  constructor(iban: string) {
    this.#iban = iban;
  }

  charge(amount: Money, reference: string): Promise<Receipt> {
    return Promise.resolve({
      reference: `${this.#iban.slice(-4)}-${reference}`,
      amount,
      method: this.name,
    });
  }
}
