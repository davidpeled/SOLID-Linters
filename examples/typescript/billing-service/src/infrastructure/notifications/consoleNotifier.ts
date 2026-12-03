import type { IPaymentNotifier } from "../../application/interfaces/notifier.ts";
import type { Receipt } from "../../domain/interfaces/paymentMethod.ts";

export class ConsoleNotifier implements IPaymentNotifier {
  paymentReceived(invoiceId: string, receipt: Receipt): Promise<void> {
    console.log(`invoice ${invoiceId} paid by ${receipt.method}: ${receipt.amount.format()}`);
    return Promise.resolve();
  }
}
