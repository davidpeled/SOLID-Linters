from __future__ import annotations

import pytest

from tests.conftest import Project

FILE = "src/app/infrastructure/printing/simple_printer_adapter.py"


@pytest.mark.parametrize(
    "source",
    [
        "class Printer(PrinterPort):\n    def print(self, doc): self.queue.append(doc)\n",
        # Without a base, as an interface, or for dunders, static and abstract members.
        "class Plain:\n    def run(self): pass\n",
        "from typing import Protocol\nclass Port(Protocol):\n    def run(self): ...\n",
        "class Impl(Port):\n    def __init__(self): pass\n",
        "class Impl(Port):\n    @staticmethod\n    def make(): ...\n",
        "from typing import overload\nclass Impl(Port):\n"
        "    @overload\n    def run(self, x: int): ...\n    def run(self, x): return x\n",
        "class Impl(Port):\n    def run(self):\n        x = 1\n        return x\n",
    ],
)
def test_valid(project: Project, source: str) -> None:
    assert project.codes(FILE, source) == []


def test_raising_is_left_to_sol005(project: Project) -> None:
    source = "class Impl(Port):\n    def run(self): raise NotImplementedError\n"
    assert project.codes(FILE, source) == ["SOL005"]


@pytest.mark.parametrize("body", ["pass", "...", '"""Nothing to scan."""'])
def test_invalid(project: Project, body: str) -> None:
    source = (
        f"class SimplePrinter(MultiFunctionDevice):\n    def scan(self) -> None:\n        {body}\n"
    )
    problems = project.problems(FILE, source)
    assert [(p.code, p.severity) for p in problems] == [("SOL008", "error")]
    assert problems[0].message.startswith(
        "SimplePrinter.scan implements MultiFunctionDevice with an empty body."
    )
