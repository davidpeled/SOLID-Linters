"""SOL007 max-interface-members: an interface stays small."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule
from ._classes import is_dunder, is_interface, methods


def members(node: ast.ClassDef) -> set[str]:
    """Public methods (overloads once, dunders not at all) and annotated attributes."""
    names = {function.name for function in methods(node) if not is_dunder(function.name)}
    for statement in node.body:
        if isinstance(statement, ast.AnnAssign) and isinstance(statement.target, ast.Name):
            names.add(statement.target.id)
    return names


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    for node in context.nodes(ast.ClassDef):
        if not is_interface(node):
            continue
        count = len(members(node))
        if count > options["max_members"]:
            yield (
                node,
                f"{node.name} declares {count} members (max {options['max_members']}). "
                "Clients that "
                "use a few of them still depend on all of them: split it into role interfaces.",
            )


RULE = Rule(
    code="SOL007",
    name="max-interface-members",
    principle="ISP",
    severity="warn",
    description="Protocols and ABCs stay small",
    defaults={"max_members": 7},
    check=check,
)
