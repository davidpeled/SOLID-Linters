# expect: SOL010
# What is 14, 0.02 or 50? A change of policy means finding every copy. Name them once, or read them from settings.
def late_fee(amount: float, days_late: int) -> float:
    if days_late <= 14:
        return 0.0
    return min(amount * 0.02 * (days_late // 30), 50.0)
