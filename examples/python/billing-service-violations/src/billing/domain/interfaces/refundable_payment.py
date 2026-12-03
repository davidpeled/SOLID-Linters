from typing import Protocol


class RefundablePayment(Protocol):
    def charge(self, amount: float) -> float: ...

    def refund(self, payment_id: str) -> None: ...
