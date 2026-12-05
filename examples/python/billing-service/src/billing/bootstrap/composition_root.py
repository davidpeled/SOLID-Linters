"""The only place that knows concrete classes. Outside the layers, so it may import all of them."""

from ..application.services.billing_service import DefaultBillingService
from ..infrastructure.notifications.console_notifier import ConsoleNotifier
from ..infrastructure.payments.bank_transfer_payment import BankTransferPayment
from ..infrastructure.payments.card_payment import CardPayment
from ..infrastructure.persistence.in_memory_invoice_repository import InMemoryInvoiceRepository
from ..infrastructure.system.system_clock import SystemClock
from ..presentation.billing_controller import BillingController


CARD_FEE_RATE = 0.015


def compose_application() -> BillingController:
    billing = DefaultBillingService(
        invoices=InMemoryInvoiceRepository(),
        clock=SystemClock(),
        methods=[CardPayment(CARD_FEE_RATE), BankTransferPayment("DE89370400440532013000")],
        notifier=ConsoleNotifier(),
    )
    return BillingController(billing)
