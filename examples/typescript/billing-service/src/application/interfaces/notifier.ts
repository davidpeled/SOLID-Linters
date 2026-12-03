import type { Receipt } from "../../domain/interfaces/paymentMethod.ts";

/** Port: tells someone an invoice was paid. A role interface with one member (ISP). */
export interface IPaymentNotifier {
  paymentReceived(invoiceId: string, receipt: Receipt): Promise<void>;
}
