export class InvoiceAlreadyPaidError extends Error {
  readonly code = "INVOICE_ALREADY_PAID";

  constructor(invoiceId: string) {
    super(`Invoice ${invoiceId} is already paid.`);
    this.name = "InvoiceAlreadyPaidError";
  }
}

export class InvoiceNotFoundError extends Error {
  readonly code = "INVOICE_NOT_FOUND";

  constructor(invoiceId: string) {
    super(`Invoice ${invoiceId} does not exist.`);
    this.name = "InvoiceNotFoundError";
  }
}
