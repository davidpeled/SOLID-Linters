from collections.abc import Sequence

from ...domain.errors.invoice_errors import InvoiceNotFoundError
from ...domain.interfaces.clock import Clock
from ...domain.interfaces.invoice_repository import InvoiceRepository
from ...domain.interfaces.payment_method import PaymentMethod, Receipt
from ...domain.model.invoice import Invoice, InvoiceLine
from ..interfaces.billing_service import BillingService
from ..interfaces.notifier import PaymentNotifier


class DefaultBillingService(BillingService):
    """Issues and collects invoices.

    Depends only on ports (DIP), and picks a payment method from a registry instead of switching on its
    type (OCP).
    """

    def __init__(
        self,
        invoices: InvoiceRepository,
        clock: Clock,
        methods: Sequence[PaymentMethod],
        notifier: PaymentNotifier,
    ) -> None:
        self._invoices = invoices
        self._clock = clock
        self._methods = {method.name: method for method in methods}
        self._notifier = notifier

    def issue(self, invoice_id: str, currency: str, lines: Sequence[InvoiceLine]) -> None:
        invoice = Invoice(invoice_id, currency, self._clock.now())
        for line in lines:
            invoice.add_line(line)
        self._invoices.save(invoice)

    def pay(self, invoice_id: str, method: str) -> Receipt:
        invoice = self._invoices.find(invoice_id)
        if invoice is None:
            raise InvoiceNotFoundError(invoice_id)
        payment = self._methods.get(method)
        if payment is None:
            raise LookupError(f'Unknown payment method "{method}".')
        receipt = payment.charge(invoice.total(), invoice.id)
        invoice.mark_paid()
        self._invoices.save(invoice)
        self._notifier.payment_received(invoice.id, receipt)
        return receipt
