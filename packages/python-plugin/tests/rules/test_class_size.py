from __future__ import annotations

from tests.conftest import Project

FILE = "src/app/application/report_service.py"


def methods(count: int) -> str:
    return "\n".join(f"    def m{index}(self) -> None: ..." for index in range(count))


def test_small_classes_pass(project: Project) -> None:
    assert project.codes(FILE, f"class Report:\n{methods(20)}\n") == []


def test_dunders_accessors_and_overloads_do_not_count(project: Project) -> None:
    source = f"""
from functools import cached_property
from typing import overload
class Report:
    def __init__(self) -> None: ...
    def __repr__(self) -> str: ...
    @property
    def a(self) -> int: ...
    @a.setter
    def a(self, value: int) -> None: ...
    @cached_property
    def b(self) -> int: ...
    @overload
    def m0(self, x: int) -> None: ...
{methods(20)}
"""
    assert project.codes(FILE, source) == []


def test_too_many_methods(project: Project) -> None:
    messages = project.messages(FILE, f"class Report:\n{methods(21)}\n")
    assert messages == [
        "SOL001 Report has 21 methods (max 20). Group them by the state they use and move each "
        "group to its own class."
    ]


def test_too_many_lines_with_options(project: Project) -> None:
    project.configure(
        """
        [tool.solid.rules.class-size]
        max_lines = 3
        max_methods = 1
        """
    )
    problems = project.problems(
        FILE, "class Report:\n    def a(self): ...\n\n    def b(self): ...\n"
    )
    assert [p.code for p in problems] == ["SOL001", "SOL001"]
    messages = " ".join(p.message for p in problems)
    assert "is 4 lines long (max 3)" in messages
    assert "has 2 methods (max 1)" in messages


def test_interfaces_are_left_to_sol007(project: Project) -> None:
    project.configure("[tool.solid.rules.class-size]\nmax_methods = 1\n")
    source = (
        "from typing import Protocol\nclass Port(Protocol):\n"
        "    def a(self): ...\n    def b(self): ...\n"
    )
    assert project.codes(FILE, source) == []
