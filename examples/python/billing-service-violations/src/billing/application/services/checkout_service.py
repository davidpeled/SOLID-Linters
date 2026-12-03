# expect: SOL003
# Six collaborators: checkout also prices, taxes, invoices and emails. Split it by responsibility.
class CheckoutService:
    def __init__(
        self,
        carts: object,
        prices: object,
        taxes: object,
        payments: object,
        invoices: object,
        mailer: object,
    ) -> None:
        self._collaborators = [carts, prices, taxes, payments, invoices, mailer]
