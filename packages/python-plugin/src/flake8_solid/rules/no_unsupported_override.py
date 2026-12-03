"""SOL005 no-unsupported-override: an override does not just raise "not implemented"."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule
from ._classes import (
    class_name_of_bases,
    is_abstract_member,
    is_concrete_subclass,
    methods,
    raises_unsupported,
)

DEFAULT_MESSAGES = ["not implemented", "not yet implemented", "not supported", "unsupported"]


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    for node in context.nodes(ast.ClassDef):
        if not is_concrete_subclass(node):
            continue
        bases = class_name_of_bases(node)
        for function in methods(node):
            if is_abstract_member(function):
                continue
            if raises_unsupported(function, options["exceptions"], options["messages"]):
                yield (
                    function,
                    f"{node.name}.{function.name} overrides a member of {bases} only to raise. "
                    "Code "
                    f"written against {bases} breaks when handed a {node.name}: do not subclass "
                    f"{bases}, or split it so {node.name} only inherits what it supports.",
                )


RULE = Rule(
    code="SOL005",
    name="no-unsupported-override",
    principle="LSP",
    severity="warn",
    description='Overrides do not just raise "not implemented"',
    defaults={"exceptions": ["NotImplementedError"], "messages": DEFAULT_MESSAGES},
    check=check,
)
