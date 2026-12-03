from __future__ import annotations

import pytest

from tests.conftest import Project

FILE = "src/app/domain/model/repository.py"


@pytest.fixture(autouse=True)
def _only_this_rule(project: Project) -> None:
    # The `...` stubs below would also be empty implementations (SOL008).
    project.configure('[tool.solid.rules]\n"no-empty-implementation" = "off"\n')


@pytest.mark.parametrize(
    "source",
    [
        """
        class Base:
            def save(self, order, audit=True): ...
        class Derived(Base):
            def save(self, order, audit=True, *, trace=None): ...
        """,
        # *args and **kwargs absorb what the base accepts.
        """
        class Base:
            def save(self, order, audit): ...
        class Derived(Base):
            def save(self, *args, **kwargs): ...
        """,
        # Bases outside the module, static and class methods, properties.
        """
        class Derived(Imported):
            def save(self, a, b): ...
        """,
        """
        class Base:
            @staticmethod
            def make(a): ...
            @property
            def x(self): ...
        class Derived(Base):
            @staticmethod
            def make(a, b): ...
            def x(self, a): ...
        """,
        # Cycles and missing names do not hang the rule.
        """
        class A(B): ...
        class B(A):
            def run(self, a, b): ...
        """,
        """
        class Base: ...
        class Derived(Base, mixins.Other):
            def run(self, a): ...
        """,
    ],
)
def test_valid(project: Project, source: str) -> None:
    assert project.codes(FILE, source) == []


def test_requires_more(project: Project) -> None:
    source = """
    class Repository:
        def find(self, id): ...
    class Middle(Repository): ...
    class CachedRepository(Middle):
        def find(self, id, cache, *, strict): ...
    """
    assert project.messages(FILE, source) == [
        "SOL006 CachedRepository.find requires 3 argument(s), but Repository.find requires 1. "
        "Callers written against Repository pass too few: make the extra parameters optional."
    ]


def test_drops_parameters(project: Project) -> None:
    source = """
    class Base:
        def save(self, order, *, audit=False): ...
    class Derived(Base):
        def save(self, order, **kwargs): ...
    class Other(Base):
        def save(self, order): ...
    """
    problems = project.problems(FILE, source)
    assert [(p.code, p.line) for p in problems] == [("SOL006", 5), ("SOL006", 7)]
    assert "Derived.save drops audit, which Base.save accepts" in problems[0].message
