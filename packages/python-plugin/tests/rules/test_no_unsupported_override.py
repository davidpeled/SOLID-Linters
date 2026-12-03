from __future__ import annotations

import pytest

from tests.conftest import Project

FILE = "src/app/domain/model/bird.py"


@pytest.mark.parametrize(
    "source",
    [
        # A real override, and classes without a base to substitute for.
        "class Penguin(Bird):\n    def move(self): return self.swim()\n",
        "class Draft:\n    def publish(self): raise NotImplementedError\n",
        "class Draft(object):\n    def publish(self): raise NotImplementedError\n",
        # Protocols, ABCs and abstract members define the contract; they do not override it.
        "from typing import Protocol\n"
        "class Port(Protocol):\n    def run(self): raise NotImplementedError\n",
        "import abc\nclass Base(abc.ABC):\n    def run(self): raise NotImplementedError\n",
        "import abc\nclass Base(Parent, metaclass=abc.ABCMeta):\n"
        "    def run(self): raise NotImplementedError\n",
        "from abc import abstractmethod\nclass Base(Parent):\n"
        "    @abstractmethod\n    def run(self): raise NotImplementedError\n",
        # Domain errors, guards and bare re-raises are behaviour.
        "class Closed(Account):\n    def withdraw(self): raise AccountClosedError(self.id)\n",
        "class Safe(Base):\n    def run(self, x):\n"
        "        if x < 0: raise ValueError('not supported')\n        return x\n",
        "class Rethrow(Base):\n    def run(self): raise\n",
        "class Other(Base):\n    def run(self): raise ValueError(code)\n",
        "class Other(Base):\n    def run(self): raise ValueError()\n",
    ],
)
def test_valid(project: Project, source: str) -> None:
    assert project.codes(FILE, source) == []


@pytest.mark.parametrize(
    "body",
    [
        "raise NotImplementedError",
        "raise NotImplementedError('penguins cannot fly')",
        '"""Docstring."""\n        raise ValueError("Flying is  NOT SUPPORTED here")',
        "raise errors.NotImplementedError()",
    ],
)
def test_invalid(project: Project, body: str) -> None:
    source = f"class Penguin(Bird, Generic[T]):\n    def fly(self) -> None:\n        {body}\n"
    assert project.messages(FILE, source) == [
        "SOL005 Penguin.fly overrides a member of Bird only to raise. Code written against Bird "
        "breaks when handed a Penguin: do not subclass Bird, or split it so Penguin only inherits "
        "what it supports."
    ]


def test_options(project: Project) -> None:
    project.configure('[tool.solid.rules.no-unsupported-override]\nexceptions = ["TodoError"]\n')
    assert project.codes(FILE, "class A(B):\n    def x(self): raise TodoError\n") == ["SOL005"]
    assert project.codes(FILE, "class A(B):\n    def x(self): raise NotImplementedError\n") == []
