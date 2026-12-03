# expect: SOL001
# solid.config.json in this example lowers the budget to 5 methods, so one more is a violation.
class StatementService:
    def __init__(self) -> None:
        self._lines: list[str] = []

    def add(self, line: str) -> None:
        self._lines.append(line)

    def clear(self) -> None:
        self._lines.clear()

    def count(self) -> int:
        return len(self._lines)

    def first(self) -> str:
        return self._lines[0]

    def last(self) -> str:
        return self._lines[-1]

    def render(self) -> str:
        return "\n".join(self._lines)
