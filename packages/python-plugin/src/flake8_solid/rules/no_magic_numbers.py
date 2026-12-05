"""SOL010 no-magic-numbers: numbers that carry meaning are named."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule
from ..settings import ConfigError


def _ignored(values: list[str]) -> set[float]:
    ignored: set[float] = set()
    for value in values:
        try:
            ignored.add(float(value))
        except ValueError as error:
            raise ConfigError(
                f'rules.no-magic-numbers.ignored_numbers: "{value}" is not a number.'
            ) from error
    return ignored


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    ignored = _ignored(options["ignored_numbers"])
    for node, value in context.literals.numbers:
        if value in ignored:
            continue
        yield (
            node,
            f"Magic number {value!r}. Name it (a constant, an enum member or a setting) so its "
            "meaning is clear and a change of policy edits one definition.",
        )


RULE = Rule(
    code="SOL010",
    name="no-magic-numbers",
    principle="OCP",
    severity="warn",
    description="Numbers that carry meaning are named",
    defaults={"ignored_numbers": ["-1", "0", "1"]},
    check=check,
)
