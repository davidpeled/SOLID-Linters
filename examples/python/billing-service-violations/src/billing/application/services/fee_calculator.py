# expect: SOL004
# Every new payment method means another branch here. Give each method a fee() instead.
from ...domain.model.payments import BankTransfer, Card, Cash, Payment


def fee_for(payment: Payment) -> float:
    if isinstance(payment, Card):
        return payment.amount * 0.015
    elif isinstance(payment, BankTransfer):
        return 0.5
    elif isinstance(payment, Cash):
        return 0.0
    raise TypeError(payment)
