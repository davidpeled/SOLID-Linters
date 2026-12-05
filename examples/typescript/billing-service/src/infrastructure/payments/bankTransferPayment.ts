import type { IPaymentMethod, Receipt } from "../../domain/interfaces/paymentMethod.ts";
import type { Money } from "../../domain/model/money.ts";

/** How many trailing IBAN digits a receipt shows. */
const IBAN_DIGITS_SHOWN = 4;

export class BankTransferPayment implements IPaymentMethod {
  readonly name = "bank-transfer";
  readonly #iban: string;

  constructor(iban: string) {
    this.#iban = iban;
  }

  charge(amount: Money, reference: string): Promise<Receipt> {
    return Promise.resolve({
      reference: `${this.#iban.slice(-IBAN_DIGITS_SHOWN)}-${reference}`,
      amount,
      method: this.name,
    });
  }
}
