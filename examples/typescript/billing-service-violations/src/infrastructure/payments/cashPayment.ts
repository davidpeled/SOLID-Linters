// expect: solid-principles/no-empty-implementation
// Cash cannot be refunded online, so IRefundablePayment is the wrong interface for it.
import type { IRefundablePayment } from "../../domain/interfaces/refundablePayment.ts";

export class CashPayment implements IRefundablePayment {
  charge(amount: number): number {
    return amount;
  }

  refund(): void {}
}
