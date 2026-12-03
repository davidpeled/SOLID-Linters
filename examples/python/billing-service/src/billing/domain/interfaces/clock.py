from datetime import datetime
from typing import Protocol


class Clock(Protocol):
    """Port: the current time, so the domain never reads the system clock itself."""

    def now(self) -> datetime: ...
