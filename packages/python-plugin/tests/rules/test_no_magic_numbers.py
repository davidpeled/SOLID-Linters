from __future__ import annotations

import pytest

from tests.conftest import Project

FILE = "src/app/application/fees.py"


@pytest.mark.parametrize(
    "source",
    [
        # Ignored by default.
        "total = total + 1 - 1 * 0\nlast = items[-1]\n",
        # The whole value of a named binding.
        """
        def f(self):
            retries = 3
            self.timeout = 2.5
            vat: float = 0.17
            big = -10
        """,
        # Default values, in functions and lambdas.
        "def pay(amount, attempts=3, *, delay=0.25): ...\nf = lambda x=5: x\n",
        # Anywhere inside a constant definition.
        """
        SECONDS_PER_DAY = 60 * 60 * 24
        LIMITS = {"daily": 1000, "monthly": 20000}
        __version__ = (1, 2, 3)
        rate: Final = 0.015 * 2
        fee: typing.Final[float] = 0.25 + 0.5
        class Priority(Enum):
            LOW = 10
            HIGH = 20
            medium = 15
        def f():
            MAX_TOTAL = 100 * 1000
        """,
        # Types and annotations.
        "def f(x: Literal[3]) -> Literal[4]: ...\ncode: Literal[200] = status\n",
        # Strings, booleans and None are not numbers.
        "if x == A or y is True or z is None: pass\nlabel = 'v' + 'w'\n",
    ],
)
def test_valid(project: Project, source: str) -> None:
    assert project.codes(FILE, source) == []


def test_invalid(project: Project) -> None:
    source = """\
def fee(amount):
    return amount * 0.015 + 25

if attempts > 3:
    retry(-5)
total = price * 1.17
self.window = 2 * 500
count += 5
items = range(10)
f = lambda x: x * 3j
"""
    assert [(p.line, p.col, p.code) for p in project.problems(FILE, source)] == [
        (2, 20, "SOL010"),
        (2, 28, "SOL010"),
        (4, 14, "SOL010"),
        (5, 10, "SOL010"),
        (6, 16, "SOL010"),
        (7, 14, "SOL010"),
        (7, 18, "SOL010"),
        (8, 9, "SOL010"),
        (9, 14, "SOL010"),
        (10, 18, "SOL010"),
    ]
    assert project.messages(FILE, "x = y * -0.5\n") == [
        "SOL010 Magic number -0.5. Name it (a constant, an enum member or a setting) so its "
        "meaning is clear and a change of policy edits one definition."
    ]


def test_match_and_nested_statements(project: Project) -> None:
    source = """\
match x:
    case 2 if y > 3:
        z = w * 4
try:
    wait(5)
except Error:
    wait(6)
"""
    assert [(p.line, p.code) for p in project.problems(FILE, source)] == [
        (2, "SOL010"),
        (2, "SOL010"),
        (3, "SOL010"),
        (5, "SOL010"),
        (7, "SOL010"),
    ]


def test_ignored_numbers(project: Project) -> None:
    project.configure('[tool.solid.rules.no-magic-numbers]\nignored_numbers = ["2", "0.50"]\n')
    assert project.codes(FILE, "if count > 2: half = x * 0.5 + 1\n") == ["SOL010"]
    project.configure('[tool.solid.rules.no-magic-numbers]\nignored_numbers = ["two"]\n')
    assert project.messages(FILE, "x = y * 3\n") == [
        'SOL000 rules.no-magic-numbers.ignored_numbers: "two" is not a number.'
    ]
