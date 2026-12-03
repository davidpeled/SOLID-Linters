from __future__ import annotations

from tests.conftest import Project

FILE = "src/app/application/checkout_service.py"


def test_valid(project: Project) -> None:
    source = """
    class NoInit: ...
    class Five:
        def __init__(self, a, b, c, d, e, *args, **kwargs) -> None: ...
    class Unbound:
        def __init__() -> None: ...
    """
    assert project.codes(FILE, source) == []


def test_too_many(project: Project) -> None:
    source = """
    class CheckoutService:
        def __init__(self, carts, payments, shipping, /, taxes, email, *, audit) -> None: ...
    """
    problems = project.problems(FILE, source)
    assert [(p.code, p.line) for p in problems] == [("SOL003", 3)]
    assert "CheckoutService takes 6 constructor dependencies (max 5)" in problems[0].message


def test_option(project: Project) -> None:
    project.configure("[tool.solid.rules.constructor-dependencies]\nmax_dependencies = 1\n")
    assert project.codes(FILE, "class A:\n    def __init__(self, a, b): ...\n") == ["SOL003"]
