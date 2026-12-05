import { BillingService } from "../application/services/billingService.ts";
import { ConsoleNotifier } from "../infrastructure/notifications/consoleNotifier.ts";
import { BankTransferPayment } from "../infrastructure/payments/bankTransferPayment.ts";
import { CardPayment } from "../infrastructure/payments/cardPayment.ts";
import { InMemoryInvoiceRepository } from "../infrastructure/persistence/inMemoryInvoiceRepository.ts";
import { SystemClock } from "../infrastructure/system/systemClock.ts";
import { BillingController } from "../presentation/billingController.ts";

const CARD_FEE_RATE = 0.015;

/** The only place that knows concrete classes. Outside the layers, so it may import all of them. */
export function composeApplication(): BillingController {
  const billing = new BillingService(
    new InMemoryInvoiceRepository(),
    new SystemClock(),
    [new CardPayment(CARD_FEE_RATE), new BankTransferPayment("DE89370400440532013000")],
    new ConsoleNotifier(),
  );
  return new BillingController(billing);
}
