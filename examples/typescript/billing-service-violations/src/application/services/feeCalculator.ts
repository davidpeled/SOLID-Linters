// expect: solid-principles/no-type-switch
// Every new payment method means another branch here. Give each method a fee() instead.
import { BankTransfer, Card, Cash, type Payment } from "../../domain/model/payments.ts";

const CARD_FEE_RATE = 0.015;
const BANK_TRANSFER_FEE = 0.5;

export function feeFor(payment: Payment): number {
  if (payment instanceof Card) return payment.amount * CARD_FEE_RATE;
  else if (payment instanceof BankTransfer) return BANK_TRANSFER_FEE;
  else if (payment instanceof Cash) return 0;
  throw new RangeError("unknown payment");
}
