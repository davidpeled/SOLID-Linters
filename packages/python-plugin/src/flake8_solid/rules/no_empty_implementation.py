"""SOL008 no-empty-implementation: no empty bodies in classes that implement a base contract."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule
from ._classes import (
    class_name_of_bases,
    decorator_names,
    is_abstract_member,
    is_concrete_subclass,
    is_dunder,
    is_empty_body,
    methods,
)
from .no_unsupported_override import DEFAULT_MESSAGES


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    # Python cannot tell an interface from a base class, so raising members are left to SOL005 and
    # `exceptions` / `messages` are accepted for parity with the other plugins.
    for node in context.nodes(ast.ClassDef):
        if not is_concrete_subclass(node):
            continue
        bases = class_name_of_bases(node)
        for function in methods(node):
            if (
                is_dunder(function.name)
                or is_abstract_member(function)
                or "staticmethod" in decorator_names(function)
            ):
                continue
            if is_empty_body(function):
                yield (
                    function,
                    f"{node.name}.{function.name} implements {bases} with an empty body. If "
                    f"{node.name} has nothing to do here, the interface is too wide for it: "
                    "split it "
                    f"so {node.name} implements only what it uses. If doing nothing is correct, "
                    "suppress this line with `# noqa: SOL008` and say why.",
                )


RULE = Rule(
    code="SOL008",
    name="no-empty-implementation",
    principle="ISP",
    severity="error",
    description="Methods of concrete subclasses are not empty",
    defaults={"exceptions": ["NotImplementedError"], "messages": DEFAULT_MESSAGES},
    check=check,
)
