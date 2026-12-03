class Payment:
    def __init__(self, amount: float) -> None:
        self.amount = amount


class Card(Payment):
    pass


class BankTransfer(Payment):
    pass


class Cash(Payment):
    pass
