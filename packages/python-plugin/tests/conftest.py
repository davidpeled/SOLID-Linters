from __future__ import annotations

import ast
import json
import textwrap
from collections.abc import Iterator
from pathlib import Path

import pytest

from flake8_solid import settings
from flake8_solid.checker import check_tree
from flake8_solid.rule import Problem


class Project:
    """A throwaway project: `pyproject.toml`, `src/app/` and whatever files a test writes."""

    def __init__(self, root: Path) -> None:
        self.root = root
        self.ignore: tuple[str, ...] = ()
        """Codes to leave out (passed to check_tree), for suites that use literals freely."""
        self.configure("")
        self.write("src/app/__init__.py")

    def configure(self, toml: str) -> None:
        text = "[tool.solid]\n" + textwrap.dedent(toml)
        (self.root / "pyproject.toml").write_text(text, encoding="utf-8")
        settings.clear_caches()

    def share(self, config: object) -> None:
        """Write `solid.config.json` (a string is written as is)."""
        text = config if isinstance(config, str) else json.dumps(config)
        (self.root / "solid.config.json").write_text(text, encoding="utf-8")
        settings.clear_caches()

    def write(self, relative: str, source: str = "") -> Path:
        path = self.root / relative
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(textwrap.dedent(source), encoding="utf-8")
        settings.clear_caches()
        return path

    def problems(self, relative: str, source: str | None = None) -> list[Problem]:
        path = self.root / relative
        if source is not None or not path.exists():
            self.write(relative, source or "")
        tree = ast.parse(path.read_text(encoding="utf-8"))
        return check_tree(path, tree, ignore=self.ignore)

    def codes(self, relative: str, source: str | None = None) -> list[str]:
        return [problem.code for problem in self.problems(relative, source)]

    def messages(self, relative: str, source: str | None = None) -> list[str]:
        return [problem.text() for problem in self.problems(relative, source)]


@pytest.fixture
def project(tmp_path: Path) -> Iterator[Project]:
    yield Project(tmp_path)
    settings.clear_caches()


MAGIC_VALUE_CODES = ("SOL010", "SOL011")
"""no-magic-numbers and no-magic-strings, which suites of other rules may leave out."""


@pytest.fixture
def without_magic_values(project: Project) -> Project:
    project.ignore = MAGIC_VALUE_CODES
    return project
