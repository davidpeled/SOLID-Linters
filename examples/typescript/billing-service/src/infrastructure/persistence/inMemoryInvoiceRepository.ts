import type { IInvoiceRepository } from "../../domain/interfaces/invoiceRepository.ts";
import type { Invoice } from "../../domain/model/invoice.ts";

export class InMemoryInvoiceRepository implements IInvoiceRepository {
  readonly #invoices = new Map<string, Invoice>();

  find(id: string): Promise<Invoice | undefined> {
    return Promise.resolve(this.#invoices.get(id));
  }

  save(invoice: Invoice): Promise<void> {
    this.#invoices.set(invoice.id, invoice);
    return Promise.resolve();
  }
}
