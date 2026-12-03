# expect: SOL008
# Cash cannot be refunded online, so RefundablePayment is the wrong interface for it.
from ...domain.interfaces.refundable_payment import RefundablePayment


class CashPayment(RefundablePayment):
    def charge(self, amount: float) -> float:
        return amount

    def refund(self, payment_id: str) -> None:
        pass
