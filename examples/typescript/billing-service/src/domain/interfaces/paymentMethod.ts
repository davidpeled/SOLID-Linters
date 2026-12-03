import type { Money } from "../model/money.ts";

export interface Receipt {
  reference: string;
  amount: Money;
  method: string;
}

/**
 * Port: one way to pay. Each method is its own class, so adding one never edits the billing service
 * (open-closed), and every method can stand in for any other (Liskov).
 */
export interface IPaymentMethod {
  readonly name: string;
  charge(amount: Money, reference: string): Promise<Receipt>;
}
