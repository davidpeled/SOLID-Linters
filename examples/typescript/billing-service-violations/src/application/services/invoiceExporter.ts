// expect: solid-principles/depend-on-abstractions
// The application layer names a concrete database adapter. Depend on a port it owns instead.
import { PostgresInvoiceTable } from "../../infrastructure/persistence/postgresInvoiceTable.ts";

export class InvoiceExporter {
  readonly #table: PostgresInvoiceTable;

  constructor(table: PostgresInvoiceTable) {
    this.#table = table;
  }

  export(): string {
    return this.#table.dump();
  }
}
