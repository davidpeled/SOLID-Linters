from dataclasses import dataclass
from typing import Protocol

from ..model.money import Money


@dataclass(frozen=True)
class Receipt:
    reference: str
    amount: Money
    method: str


class PaymentMethod(Protocol):
    """Port: one way to pay.

    Each method is its own class, so adding one never edits the billing service (open-closed), and
    every method can stand in for any other (Liskov).
    """

    @property
    def name(self) -> str: ...

    def charge(self, amount: Money, reference: str) -> Receipt: ...
