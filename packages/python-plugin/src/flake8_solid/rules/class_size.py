"""SOL001 class-size: a class stays under a line and method budget."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule
from ._classes import ACCESSOR_DECORATORS, decorator_names, is_dunder, is_interface, methods


def counted_methods(node: ast.ClassDef) -> set[str]:
    """Methods the class declares, each name once. Dunders, accessors and overloads are left out."""
    return {
        function.name
        for function in methods(node)
        if not is_dunder(function.name)
        and not decorator_names(function) & (ACCESSOR_DECORATORS | {"overload"})
    }


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    for node in context.nodes(ast.ClassDef):
        # Protocols and ABCs are interfaces: SOL007 sizes them, as in the other plugins.
        if is_interface(node):
            continue
        lines = (node.end_lineno or node.lineno) - node.lineno + 1
        if lines > options["max_lines"]:
            yield (
                node,
                f"{node.name} is {lines} lines long (max {options['max_lines']}). "
                "A class this size "
                "usually has more than one reason to change: split it by responsibility.",
            )
        count = len(counted_methods(node))
        if count > options["max_methods"]:
            yield (
                node,
                f"{node.name} has {count} methods (max {options['max_methods']}). "
                "Group them by the "
                "state they use and move each group to its own class.",
            )


RULE = Rule(
    code="SOL001",
    name="class-size",
    principle="SRP",
    severity="warn",
    description="Classes stay under a line and method budget",
    defaults={"max_lines": 300, "max_methods": 20},
    check=check,
)
