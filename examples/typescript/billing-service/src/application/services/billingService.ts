import { InvoiceNotFoundError } from "../../domain/errors/invoice.errors.ts";
import type { IClock } from "../../domain/interfaces/clock.ts";
import type { IInvoiceRepository } from "../../domain/interfaces/invoiceRepository.ts";
import type { IPaymentMethod, Receipt } from "../../domain/interfaces/paymentMethod.ts";
import { Invoice, type InvoiceLine } from "../../domain/model/invoice.ts";
import type { IBillingService } from "../interfaces/billingService.ts";
import type { IPaymentNotifier } from "../interfaces/notifier.ts";

/**
 * Issues and collects invoices. Depends only on ports (DIP); picks a payment method from a registry
 * instead of switching on its type (OCP).
 */
export class BillingService implements IBillingService {
  readonly #invoices: IInvoiceRepository;
  readonly #clock: IClock;
  readonly #methods: ReadonlyMap<string, IPaymentMethod>;
  readonly #notifier: IPaymentNotifier;

  constructor(
    invoices: IInvoiceRepository,
    clock: IClock,
    methods: readonly IPaymentMethod[],
    notifier: IPaymentNotifier,
  ) {
    this.#invoices = invoices;
    this.#clock = clock;
    this.#methods = new Map(methods.map((method) => [method.name, method]));
    this.#notifier = notifier;
  }

  async issue(id: string, currency: string, lines: InvoiceLine[]): Promise<void> {
    const invoice = new Invoice(id, currency, this.#clock.now());
    for (const line of lines) invoice.addLine(line);
    await this.#invoices.save(invoice);
  }

  async pay(id: string, methodName: string): Promise<Receipt> {
    const invoice = await this.#invoices.find(id);
    if (!invoice) throw new InvoiceNotFoundError(id);
    const method = this.#methods.get(methodName);
    if (!method) throw new RangeError(`Unknown payment method "${methodName}".`);
    const receipt = await method.charge(invoice.total(), invoice.id);
    invoice.markPaid();
    await this.#invoices.save(invoice);
    await this.#notifier.paymentReceived(invoice.id, receipt);
    return receipt;
  }
}
