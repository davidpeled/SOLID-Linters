from __future__ import annotations

import pytest

from tests.conftest import Project

pytestmark = pytest.mark.usefixtures("without_magic_values")

FILE = "src/app/application/fee_service.py"


@pytest.mark.parametrize(
    "source",
    [
        # Two branches are a decision, not a ladder.
        """
        if isinstance(p, Card): fee = 1
        elif isinstance(p, Bank): fee = 2
        else: fee = 0
        """,
        # Different subjects, value comparisons, negations.
        """
        if isinstance(a, A): x()
        elif isinstance(b, B): y()
        elif isinstance(c, C): z()
        """,
        """
        if status == "open": a()
        elif status == "closed": b()
        elif status == "draft": c()
        """,
        """
        if not isinstance(x, A): a()
        elif type(x) is not B: b()
        elif isinstance(x): c()
        """,
        # Discriminants are opt-in; a match on values is not a type switch.
        """
        if event.kind == "a": a()
        elif event.kind == "b": b()
        elif event.kind == "c": c()
        """,
        """
        match event.kind:
            case "a": pass
            case "b": pass
            case "c": pass
        """,
        """
        match shape:
            case Circle(): pass
            case [x, y]: pass
            case {"k": v}: pass
        """,
        # A nested `if` inside `else:` with other statements does not chain.
        """
        if isinstance(x, A): a()
        else:
            log()
            if isinstance(x, B): b()
        """,
    ],
)
def test_valid(project: Project, source: str) -> None:
    assert project.codes(FILE, source) == []


@pytest.mark.parametrize(
    ("source", "expected"),
    [
        (
            """
            def area(shape):
                if isinstance(shape, Circle): return 1
                elif isinstance(shape, Square) or isinstance(shape, Rect): return 2
                elif type(shape) is Triangle: return 3
            """,
            "if/elif chain branches on the type of `shape` 3 times",
        ),
        (
            """
            if shape.__class__ == Circle: a()
            elif shape.__class__.__name__ == "Square": b()
            elif Triangle is type(shape): c()
            """,
            "branches on the type of `shape` 3 times",
        ),
        (
            """
            match shape:
                case Circle(radius=r): pass
                case Square() | Rect(): pass
                case Triangle() as t: pass
                case _: pass
            """,
            "This match branches on the type of `shape` 3 times",
        ),
    ],
)
def test_invalid(project: Project, source: str, expected: str) -> None:
    problems = project.problems(FILE, source)
    assert [p.code for p in problems] == ["SOL004"]
    assert expected in problems[0].message


def test_discriminants(project: Project) -> None:
    project.configure(
        """
        [tool.solid.rules.no-type-switch]
        discriminants = ["kind"]
        min_branches = 2
        """
    )
    chain = 'if event.kind == "a": a()\nelif Kind.B == event.kind: b()\n'
    assert project.codes(FILE, chain) == ["SOL004"]
    match = 'match event.kind:\n    case "a": pass\n    case "b" | "c": pass\n'
    assert project.codes(FILE, match) == ["SOL004"]
