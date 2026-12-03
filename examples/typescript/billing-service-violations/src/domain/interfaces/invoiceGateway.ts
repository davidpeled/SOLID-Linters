// expect: solid-principles/max-interface-members
// A reader that only needs find() still depends on exports, emails and archiving.
export interface IInvoiceGateway {
  find(id: string): Promise<unknown>;
  findAll(): Promise<unknown[]>;
  save(invoice: unknown): Promise<void>;
  delete(id: string): Promise<void>;
  exportCsv(): Promise<string>;
  importCsv(csv: string): Promise<void>;
  emailReminder(id: string): Promise<void>;
  archive(before: Date): Promise<number>;
}
