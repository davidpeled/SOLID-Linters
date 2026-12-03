from typing import Protocol

from ...domain.interfaces.payment_method import Receipt


class PaymentNotifier(Protocol):
    """Port: tells someone an invoice was paid. A role interface with one member (ISP)."""

    def payment_received(self, invoice_id: str, receipt: Receipt) -> None: ...
