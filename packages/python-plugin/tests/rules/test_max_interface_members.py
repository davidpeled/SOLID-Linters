from __future__ import annotations

from tests.conftest import Project

FILE = "src/app/domain/interfaces/gateway.py"


def members(count: int) -> str:
    return "\n".join(f"    def m{index}(self) -> None: ..." for index in range(count))


def test_valid(project: Project) -> None:
    source = f"""
from typing import Protocol
class Reader(Protocol):
    def __enter__(self) -> None: ...
{members(7)}
class Concrete:
{members(10)}
"""
    assert project.codes(FILE, source) == []


def test_fat_protocol(project: Project) -> None:
    source = f"from typing import Protocol\nclass Gateway(Protocol):\n    name: str\n{members(7)}\n"
    assert project.messages(FILE, source) == [
        "SOL007 Gateway declares 8 members (max 7). Clients that use a few of them still depend on "
        "all of them: split it into role interfaces."
    ]


def test_abc_and_option(project: Project) -> None:
    project.configure("[tool.solid.rules.max-interface-members]\nmax_members = 2\n")
    source = f"import abc\nclass Port(metaclass=abc.ABCMeta):\n{members(3)}\n"
    assert project.codes(FILE, source) == ["SOL007"]
    source = f"from abc import ABC\nclass Port(ABC):\n{members(3)}\n"
    assert project.codes(FILE, source) == ["SOL007"]
