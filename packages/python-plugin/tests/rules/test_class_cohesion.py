from __future__ import annotations

import pytest

from tests.conftest import Project

pytestmark = pytest.mark.usefixtures("without_magic_values")

FILE = "src/app/application/user_service.py"


@pytest.mark.parametrize(
    "source",
    [
        # Every method touches the same field.
        """
        class Cart:
            def __init__(self) -> None:
                self.items: list[str] = []
            def add(self, item: str) -> None: self.items.append(item)
            def remove(self, item: str) -> None: self.items.remove(item)
            def count(self) -> int: return len(self.items)
            def clear(self) -> None: self.items = []
        """,
        # Linked through calls and properties; nested functions see `self`.
        """
        class Invoice:
            def add(self, amount: int) -> None: self.lines.append(amount)
            @property
            def subtotal(self) -> int: return sum(self.lines)
            def tax(self) -> float: return self.subtotal * self.rate
            def total(self) -> float: return self.subtotal + self.tax()
            def describe(self) -> str:
                def inner() -> str: return str(self.total())
                return inner()
        """,
        # Stateless, static and class methods and dunders are left out; nested classes are skipped.
        """
        class Helpers:
            def one(self) -> int: return self.a
            def two(self) -> int: return self.a
            def three(self) -> int: return 3
            @staticmethod
            def four() -> int: return 4
            @classmethod
            def five(cls) -> int: return cls.b
            def __repr__(self) -> str: return self.b
            def six(self) -> int:
                class Inner:
                    def x(inner) -> int: return inner.c
                return self.a
        """,
        # Too few stateful methods to judge; a method with no parameters is skipped.
        """
        class Pair:
            def x(self) -> int: return self.a
            def y(self) -> int: return self.b
            def broken() -> None: ...
        """,
    ],
)
def test_valid(project: Project, source: str) -> None:
    assert project.codes(FILE, source) == []


def test_two_responsibilities(project: Project) -> None:
    source = """
    class UserManager:
        def add_user(self, name: str) -> None: self.users.append(name)
        def list_users(self) -> list[str]: return self.users
        def send_email(self, to: str) -> str: return f"{self.smtp}:{to}"
        def configure_smtp(self, host: str) -> None: self.smtp = host
    """
    assert project.messages(FILE, source) == [
        "SOL002 UserManager has 2 groups of methods that share no fields: "
        "[add_user, list_users], [send_email, configure_smtp]. Each group is a separate "
        "responsibility; move it to its own class."
    ]


def test_options(project: Project) -> None:
    project.configure(
        """
        [tool.solid.rules.class-cohesion]
        max_components = 2
        min_methods = 2
        """
    )
    source = """
    class Report:
        def x(self) -> int: return self.a
        def y(self) -> int: return self.b
        def z(self) -> int: return self.c
    """
    assert project.codes(FILE, source) == ["SOL002"]
