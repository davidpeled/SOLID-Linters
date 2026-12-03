import type { InvoiceLine } from "../../domain/model/invoice.ts";
import type { Receipt } from "../../domain/interfaces/paymentMethod.ts";

/** Use-case port the presentation layer depends on. */
export interface IBillingService {
  issue(id: string, currency: string, lines: InvoiceLine[]): Promise<void>;
  pay(id: string, method: string): Promise<Receipt>;
}
