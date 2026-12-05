from __future__ import annotations

from dataclasses import dataclass


CENTS_PER_UNIT = 100


@dataclass(frozen=True)
class Money:
    """An amount in minor units (cents) of one currency. Immutable."""

    cents: int
    currency: str

    def add(self, other: Money) -> Money:
        if other.currency != self.currency:
            raise ValueError(f"Cannot add {other.currency} to {self.currency}.")
        return Money(self.cents + other.cents, self.currency)

    def times(self, factor: float) -> Money:
        return Money(round(self.cents * factor), self.currency)

    def format(self) -> str:
        return f"{self.cents / CENTS_PER_UNIT:.2f} {self.currency}"
