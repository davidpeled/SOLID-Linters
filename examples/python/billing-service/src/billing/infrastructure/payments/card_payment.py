from ...domain.interfaces.payment_method import PaymentMethod, Receipt
from ...domain.model.money import Money


class CardPayment(PaymentMethod):
    def __init__(self, fee_rate: float) -> None:
        self._fee_rate = fee_rate

    @property
    def name(self) -> str:
        return "card"

    def charge(self, amount: Money, reference: str) -> Receipt:
        charged = amount.add(amount.times(self._fee_rate))
        return Receipt(reference=f"card-{reference}", amount=charged, method=self.name)
