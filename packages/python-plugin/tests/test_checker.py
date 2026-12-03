from __future__ import annotations

import ast
from pathlib import Path

import pytest

from flake8_solid.checker import check_tree, selected
from flake8_solid.plugin import SolidChecker
from tests.conftest import Project

EMPTY = "class Printer(Device):\n    def scan(self) -> None:\n        pass\n"


@pytest.mark.parametrize(
    ("code", "select", "ignore", "expected"),
    [
        ("SOL003", [], [], True),
        ("SOL003", ["SOL"], [], True),
        ("SOL003", ["SOL004"], [], False),
        ("SOL003", [], ["SOL003"], False),
        ("SOL003", ["SOL003"], ["SOL"], True),
        ("SOL003", ["SOL"], ["SOL00"], False),
    ],
)
def test_selected(code: str, select: list[str], ignore: list[str], expected: bool) -> None:
    assert selected(code, select, ignore) is expected


def test_check_tree_selection(project: Project) -> None:
    path = project.write("src/app/infrastructure/printer.py", EMPTY)
    tree = ast.parse(EMPTY)
    assert [p.code for p in check_tree(path, tree)] == ["SOL008"]
    assert check_tree(path, tree, ignore=["SOL008"]) == []
    assert check_tree(path, tree, select=["SOL001"]) == []


@pytest.mark.parametrize(
    "relative",
    [
        "tests/printer.py",
        "src/app/infrastructure/test_printer.py",
        "src/app/infrastructure/printer_test.py",
        "src/app/conftest.py",
    ],
)
def test_test_files_are_skipped(project: Project, relative: str) -> None:
    path = project.write(relative, EMPTY)
    assert check_tree(path, ast.parse(EMPTY)) == []


def test_config_errors_become_sol000(project: Project) -> None:
    path = project.write("src/app/infrastructure/printer.py", EMPTY)
    project.configure("[tool.solid.rules.class-size]\nmax_lines = true\n")
    problems = check_tree(path, ast.parse(EMPTY))
    assert [(p.code, p.severity) for p in problems] == [("SOL000", "error")]
    assert problems[0].message == "rules.class-size.max_lines must be an integer."


def test_flake8_checker(project: Project) -> None:
    path = project.write("src/app/infrastructure/printer.py", EMPTY)
    results = list(SolidChecker(ast.parse(EMPTY), str(path)).run())
    assert len(results) == 1
    line, col, text, kind = results[0]
    assert (line, col, kind) == (2, 4, SolidChecker)
    assert text.startswith("SOL008 ")
    assert list(SolidChecker(ast.parse(""), "stdin").run()) == []


def test_flake8_end_to_end(project: Project, monkeypatch: pytest.MonkeyPatch) -> None:
    from flake8.main.cli import main as flake8_main

    project.write("src/app/infrastructure/printer.py", EMPTY)
    monkeypatch.chdir(project.root)
    assert flake8_main(["--select", "SOL", "src"]) == 1
    project.write(
        "src/app/infrastructure/printer.py", EMPTY.replace("None:", "None:  # noqa: SOL008")
    )
    assert flake8_main(["--select", "SOL", "src"]) == 0


def test_path_is_resolved(project: Project, monkeypatch: pytest.MonkeyPatch) -> None:
    project.write("src/app/infrastructure/printer.py", EMPTY)
    monkeypatch.chdir(project.root)
    relative = Path("src/app/infrastructure/printer.py")
    assert [p.code for p in check_tree(relative, ast.parse(EMPTY))] == ["SOL008"]
