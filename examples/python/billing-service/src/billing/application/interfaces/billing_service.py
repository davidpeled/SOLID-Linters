from collections.abc import Sequence
from typing import Protocol

from ...domain.interfaces.payment_method import Receipt
from ...domain.model.invoice import InvoiceLine


class BillingService(Protocol):
    """Use-case port the presentation layer depends on."""

    def issue(self, invoice_id: str, currency: str, lines: Sequence[InvoiceLine]) -> None: ...

    def pay(self, invoice_id: str, method: str) -> Receipt: ...
