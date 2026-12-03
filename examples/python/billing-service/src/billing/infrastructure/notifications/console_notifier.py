from ...application.interfaces.notifier import PaymentNotifier
from ...domain.interfaces.payment_method import Receipt


class ConsoleNotifier(PaymentNotifier):
    def payment_received(self, invoice_id: str, receipt: Receipt) -> None:
        print(f"invoice {invoice_id} paid by {receipt.method}: {receipt.amount.format()}")
