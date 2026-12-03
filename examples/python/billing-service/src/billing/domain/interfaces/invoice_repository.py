from typing import Protocol

from ..model.invoice import Invoice


class InvoiceRepository(Protocol):
    """Port: where invoices are kept. Owned by the domain, implemented in infrastructure."""

    def find(self, invoice_id: str) -> Invoice | None: ...

    def save(self, invoice: Invoice) -> None: ...
