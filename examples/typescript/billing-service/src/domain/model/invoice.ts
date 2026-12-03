import { InvoiceAlreadyPaidError } from "../errors/invoice.errors.ts";
import { Money } from "./money.ts";

export interface InvoiceLine {
  description: string;
  quantity: number;
  unitPrice: Money;
}

export type InvoiceStatus = "open" | "paid";

/** The Invoice aggregate: its lines, its total and whether it is paid. */
export class Invoice {
  readonly id: string;
  readonly currency: string;
  readonly issuedAt: Date;
  #lines: InvoiceLine[] = [];
  #status: InvoiceStatus = "open";

  constructor(id: string, currency: string, issuedAt: Date) {
    this.id = id;
    this.currency = currency;
    this.issuedAt = issuedAt;
  }

  get status(): InvoiceStatus {
    return this.#status;
  }

  get lines(): readonly InvoiceLine[] {
    return this.#lines;
  }

  addLine(line: InvoiceLine): void {
    this.assertOpen();
    this.#lines.push(line);
  }

  total(): Money {
    return this.#lines.reduce(
      (sum, line) => sum.add(line.unitPrice.times(line.quantity)),
      new Money(0, this.currency),
    );
  }

  markPaid(): void {
    this.assertOpen();
    this.#status = "paid";
  }

  private assertOpen(): void {
    if (this.#status === "paid") throw new InvoiceAlreadyPaidError(this.id);
  }
}
