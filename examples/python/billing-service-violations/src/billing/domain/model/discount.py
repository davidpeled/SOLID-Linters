# expect: SOL006
# Callers of Discount.apply(amount) cannot use a LoyaltyDiscount: it needs a second argument.
MAX_LOYALTY_YEARS = 10
PERCENT = 100


class Discount:
    def apply(self, amount: float) -> float:
        return amount


class LoyaltyDiscount(Discount):
    def apply(self, amount: float, years: int) -> float:  # type: ignore[override]
        return amount * (1 - min(years, MAX_LOYALTY_YEARS) / PERCENT)
