from dataclasses import dataclass

from ..application.interfaces.billing_service import BillingService
from ..domain.model.invoice import InvoiceLine
from ..domain.model.money import Money


HTTP_CREATED = 201
HTTP_OK = 200


@dataclass(frozen=True)
class LineRequest:
    description: str
    quantity: int
    unit_price_cents: int


@dataclass(frozen=True)
class IssueRequest:
    invoice_id: str
    currency: str
    lines: tuple[LineRequest, ...]


class BillingController:
    """Translates requests into use-case calls. Depends on the use-case port, not the service class."""

    def __init__(self, billing: BillingService) -> None:
        self._billing = billing

    def issue(self, request: IssueRequest) -> int:
        self._billing.issue(
            request.invoice_id,
            request.currency,
            [
                InvoiceLine(line.description, line.quantity, Money(line.unit_price_cents, request.currency))
                for line in request.lines
            ],
        )
        return HTTP_CREATED

    def pay(self, invoice_id: str, method: str) -> tuple[int, str]:
        receipt = self._billing.pay(invoice_id, method)
        return HTTP_OK, f"{receipt.reference} {receipt.amount.format()}"
