export interface IRefundablePayment {
  charge(amount: number): number;
  refund(id: string): void;
}
