# expect: SOL006
# Callers of Discount.apply(amount) cannot use a LoyaltyDiscount: it needs a second argument.
class Discount:
    def apply(self, amount: float) -> float:
        return amount


class LoyaltyDiscount(Discount):
    def apply(self, amount: float, years: int) -> float:  # type: ignore[override]
        return amount * (1 - min(years, 10) / 100)
