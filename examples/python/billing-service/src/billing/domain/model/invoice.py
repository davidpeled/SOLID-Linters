from __future__ import annotations

from dataclasses import dataclass
from datetime import datetime
from enum import StrEnum

from ..errors.invoice_errors import InvoiceAlreadyPaidError
from .money import Money


class InvoiceStatus(StrEnum):
    OPEN = "open"
    PAID = "paid"


@dataclass(frozen=True)
class InvoiceLine:
    description: str
    quantity: int
    unit_price: Money


class Invoice:
    """The Invoice aggregate: its lines, its total and whether it is paid."""

    def __init__(self, invoice_id: str, currency: str, issued_at: datetime) -> None:
        self.id = invoice_id
        self.currency = currency
        self.issued_at = issued_at
        self._lines: list[InvoiceLine] = []
        self._status = InvoiceStatus.OPEN

    @property
    def status(self) -> InvoiceStatus:
        return self._status

    @property
    def lines(self) -> tuple[InvoiceLine, ...]:
        return tuple(self._lines)

    def add_line(self, line: InvoiceLine) -> None:
        self._assert_open()
        self._lines.append(line)

    def total(self) -> Money:
        total = Money(0, self.currency)
        for line in self._lines:
            total = total.add(line.unit_price.times(line.quantity))
        return total

    def mark_paid(self) -> None:
        self._assert_open()
        self._status = InvoiceStatus.PAID

    def _assert_open(self) -> None:
        if self._status == InvoiceStatus.PAID:
            raise InvoiceAlreadyPaidError(self.id)
