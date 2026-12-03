import type { Invoice } from "../model/invoice.ts";

/** Port: where invoices are kept. Owned by the domain, implemented in infrastructure. */
export interface IInvoiceRepository {
  find(id: string): Promise<Invoice | undefined>;
  save(invoice: Invoice): Promise<void>;
}
