class InvoiceAlreadyPaidError(Exception):
    code = "INVOICE_ALREADY_PAID"

    def __init__(self, invoice_id: str) -> None:
        super().__init__(f"Invoice {invoice_id} is already paid.")


class InvoiceNotFoundError(Exception):
    code = "INVOICE_NOT_FOUND"

    def __init__(self, invoice_id: str) -> None:
        super().__init__(f"Invoice {invoice_id} does not exist.")
