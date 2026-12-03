# expect: SOL005
# Code written against Invoice calls add_line(); a LockedInvoice breaks it.
class Invoice:
    def __init__(self) -> None:
        self.lines: list[str] = []

    def add_line(self, line: str) -> None:
        self.lines.append(line)


class LockedInvoice(Invoice):
    def add_line(self, line: str) -> None:
        raise NotImplementedError("a locked invoice cannot change")
