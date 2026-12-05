# expect: SOL004
# Every new payment method means another branch here. Give each method a fee() instead.
from ...domain.model.payments import BankTransfer, Card, Cash, Payment


CARD_FEE_RATE = 0.015
BANK_TRANSFER_FEE = 0.5


def fee_for(payment: Payment) -> float:
    if isinstance(payment, Card):
        return payment.amount * CARD_FEE_RATE
    elif isinstance(payment, BankTransfer):
        return BANK_TRANSFER_FEE
    elif isinstance(payment, Cash):
        return 0.0
    raise TypeError(payment)
