"""What every rule shares: the rule record, the per-file context and the problem it reports."""

from __future__ import annotations

import ast
from collections.abc import Callable, Iterator, Mapping, Sequence
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any, Literal, NamedTuple, TypeVar

from .imports import ImportRef, collect_imports
from .layers import classify
from .literals import Literals, collect
from .settings import ConfigError, Settings

Severity = Literal["off", "warn", "error"]
Statement = TypeVar("Statement", bound=ast.stmt)


def statements(tree: ast.Module) -> list[ast.stmt]:
    """Every statement in the file, nested ones included, in source order.

    Classes, `if` chains, `match` and imports are all statements, and no expression holds a
    statement, so the rules never need a full `ast.walk` (~5x slower).
    """
    found: list[ast.stmt] = []
    stack: list[ast.stmt] = list(reversed(tree.body))
    while stack:
        node = stack.pop()
        found.append(node)
        nested: list[ast.stmt] = []
        for name in ("body", "orelse", "finalbody"):
            value = getattr(node, name, None)
            if isinstance(value, list):
                nested.extend(value)
        for handler in getattr(node, "handlers", ()):
            nested.extend(handler.body)
        for case in getattr(node, "cases", ()):
            nested.extend(case.body)
        stack.extend(reversed(nested))
    return found


class Problem(NamedTuple):
    line: int
    col: int
    code: str
    message: str
    severity: str = "warn"

    def text(self) -> str:
        return f"{self.code} {self.message}"


@dataclass
class Context:
    """One file being checked. Its layer and imports are computed once, shared by all rules."""

    path: Path
    tree: ast.Module
    settings: Settings
    _imports: list[ImportRef] | None = field(default=None, repr=False)
    _by_type: dict[type, list[ast.stmt]] | None = field(default=None, repr=False)
    _statements: list[ast.stmt] | None = field(default=None, repr=False)
    _literals: Literals | None = field(default=None, repr=False)

    @property
    def statements(self) -> list[ast.stmt]:
        """Every statement in the file, nested ones included, in source order (found once)."""
        if self._statements is None:
            self._statements = statements(self.tree)
        return self._statements

    @property
    def literals(self) -> Literals:
        """Unnamed numbers and compared strings, for SOL010 and SOL011 (found in one pass)."""
        if self._literals is None:
            self._literals = collect(self.statements)
        return self._literals

    def nodes(self, kind: type[Statement]) -> Sequence[Statement]:
        """The file's statements of one type (`ast.ClassDef`, `ast.If` ...), found in one pass."""
        if self._by_type is None:
            self._by_type = {}
            for node in self.statements:
                self._by_type.setdefault(type(node), []).append(node)
        return self._by_type.get(kind, [])  # type: ignore[return-value]

    @property
    def layer(self) -> str | None:
        return classify(self.path, self.settings)

    @property
    def imports(self) -> list[ImportRef]:
        if self._imports is None:
            nodes: list[ast.Import | ast.ImportFrom] = [
                *self.nodes(ast.Import),
                *self.nodes(ast.ImportFrom),
            ]
            self._imports = collect_imports(nodes, self.path, self.settings)
        return self._imports


Check = Callable[[Context, Mapping[str, Any]], Iterator[tuple[ast.AST, str]]]


@dataclass(frozen=True)
class Rule:
    code: str
    name: str
    principle: str
    severity: Severity
    description: str
    defaults: Mapping[str, Any]
    check: Check

    def configured(self, settings: Settings) -> Mapping[str, Any]:
        return settings.rules.get(self.name, {})

    def effective_severity(self, settings: Settings) -> str:
        severity = self.configured(settings).get("severity", self.severity)
        return str(severity)

    def options(self, settings: Settings) -> dict[str, Any]:
        """The defaults, overridden by `solid.config.json` and `[tool.solid.rules.<name>]`."""
        given = {k: v for k, v in self.configured(settings).items() if k != "severity"}
        unknown = sorted(set(given) - set(self.defaults))
        if unknown:
            allowed = ", ".join(sorted(self.defaults)) or "none"
            raise ConfigError(
                f"rules.{self.name} has unknown option(s): {', '.join(unknown)}. "
                f"Allowed: severity, {allowed}."
            )
        for key, value in given.items():
            expected = type(self.defaults[key])
            valid = (
                isinstance(value, int) and not isinstance(value, bool)
                if expected is int
                else isinstance(value, expected)
            )
            if not valid or (expected is list and not all(isinstance(i, str) for i in value)):
                raise ConfigError(f"rules.{self.name}.{key} must be {_type_name(expected)}.")
        return {**self.defaults, **given}

    def run(self, context: Context) -> Iterator[Problem]:
        severity = self.effective_severity(context.settings)
        if severity == "off":
            return
        for node, message in self.check(context, self.options(context.settings)):
            yield at(node, self.code, message, severity)


def _type_name(kind: type) -> str:
    return {list: "a list of strings", bool: "true or false", int: "an integer"}.get(
        kind, kind.__name__
    )


def at(node: ast.AST, code: str, message: str, severity: str = "warn") -> Problem:
    """A problem at a statement or expression."""
    line = getattr(node, "lineno", 1)
    col = getattr(node, "col_offset", 0)
    return Problem(line, col, code, message, severity)
