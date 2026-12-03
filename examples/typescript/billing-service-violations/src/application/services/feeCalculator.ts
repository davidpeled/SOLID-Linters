// expect: solid-principles/no-type-switch
// Every new payment method means another branch here. Give each method a fee() instead.
import { BankTransfer, Card, Cash, type Payment } from "../../domain/model/payments.ts";

export function feeFor(payment: Payment): number {
  if (payment instanceof Card) return payment.amount * 0.015;
  else if (payment instanceof BankTransfer) return 0.5;
  else if (payment instanceof Cash) return 0;
  throw new RangeError("unknown payment");
}
