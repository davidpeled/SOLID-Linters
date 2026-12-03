from ...domain.interfaces.invoice_repository import InvoiceRepository
from ...domain.model.invoice import Invoice


class InMemoryInvoiceRepository(InvoiceRepository):
    def __init__(self) -> None:
        self._invoices: dict[str, Invoice] = {}

    def find(self, invoice_id: str) -> Invoice | None:
        return self._invoices.get(invoice_id)

    def save(self, invoice: Invoice) -> None:
        self._invoices[invoice.id] = invoice
