# expect: SOL009
# The application layer names a concrete database adapter. Depend on a port it owns instead.
from ...infrastructure.persistence.postgres_invoice_table import PostgresInvoiceTable


class InvoiceExporter:
    def __init__(self, table: PostgresInvoiceTable) -> None:
        self._table = table

    def export(self) -> str:
        return "\n".join(f"{invoice},{cents}" for invoice, cents in self._table.rows())
