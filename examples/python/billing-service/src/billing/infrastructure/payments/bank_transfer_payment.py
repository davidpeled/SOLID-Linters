from ...domain.interfaces.payment_method import PaymentMethod, Receipt
from ...domain.model.money import Money


IBAN_DIGITS_SHOWN = 4
"""How many trailing IBAN digits a receipt shows."""


class BankTransferPayment(PaymentMethod):
    def __init__(self, iban: str) -> None:
        self._iban = iban

    @property
    def name(self) -> str:
        return "bank-transfer"

    def charge(self, amount: Money, reference: str) -> Receipt:
        return Receipt(reference=f"{self._iban[-IBAN_DIGITS_SHOWN:]}-{reference}", amount=amount, method=self.name)
