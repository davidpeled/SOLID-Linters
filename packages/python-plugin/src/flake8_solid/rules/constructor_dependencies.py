"""SOL003 constructor-dependencies: a constructor takes at most a handful of dependencies."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule
from ._classes import methods


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    for node in context.nodes(ast.ClassDef):
        init = next((function for function in methods(node) if function.name == "__init__"), None)
        if init is None:
            continue
        args = init.args
        count = max(0, len(args.posonlyargs) + len(args.args) - 1) + len(args.kwonlyargs)
        if count > options["max_dependencies"]:
            yield (
                init,
                f"{node.name} takes {count} constructor dependencies (max "
                f"{options['max_dependencies']}). "
                "A class that needs this many collaborators usually "
                "has more than one responsibility.",
            )


RULE = Rule(
    code="SOL003",
    name="constructor-dependencies",
    principle="SRP",
    severity="warn",
    description="Constructors take at most a handful of dependencies",
    defaults={"max_dependencies": 5},
    check=check,
)
