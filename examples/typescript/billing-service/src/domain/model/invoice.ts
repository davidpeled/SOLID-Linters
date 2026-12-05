import { InvoiceAlreadyPaidError } from "../errors/invoice.errors.ts";
import { Money } from "./money.ts";

export interface InvoiceLine {
  description: string;
  quantity: number;
  unitPrice: Money;
}

export const InvoiceStatus = { Open: "open", Paid: "paid" } as const;
export type InvoiceStatus = (typeof InvoiceStatus)[keyof typeof InvoiceStatus];

/** The Invoice aggregate: its lines, its total and whether it is paid. */
export class Invoice {
  readonly id: string;
  readonly currency: string;
  readonly issuedAt: Date;
  #lines: InvoiceLine[] = [];
  #status: InvoiceStatus = InvoiceStatus.Open;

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
    this.#status = InvoiceStatus.Paid;
  }

  private assertOpen(): void {
    if (this.#status === InvoiceStatus.Paid) throw new InvoiceAlreadyPaidError(this.id);
  }
}
