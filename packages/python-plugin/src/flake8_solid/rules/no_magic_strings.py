"""SOL011 no-magic-strings: code does not branch on string literals."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    ignored = set(options["ignored_strings"])
    for node in context.literals.compared_strings:
        value = str(node.value)
        if value == "" or value in ignored:
            continue
        yield (
            node,
            f'Magic string "{value}" decides a branch. Name it once (a constant or an enum) so a '
            "typo is an error and a new value is a change in one place.",
        )


RULE = Rule(
    code="SOL011",
    name="no-magic-strings",
    principle="OCP",
    severity="warn",
    description="Code does not branch on string literals",
    defaults={"ignored_strings": ["__main__"]},
    check=check,
)
