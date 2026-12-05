"""The literals SOL010 and SOL011 look at, found in one pass over the file's expressions.

The other rules read statements only. These two need every number and every comparison, so one
walk over the expressions of each statement (never into nested statements, which are visited on
their own) collects both, and decides which numbers are named while it still knows where each sits.
"""

from __future__ import annotations

import ast
import re
from collections.abc import Iterable, Iterator
from dataclasses import dataclass, field

UPPER_CASE = re.compile(r"^[A-Z][A-Z0-9_]*$")
NESTED_STATEMENTS = frozenset({"body", "orelse", "finalbody", "handlers", "cases"})
"""Fields that hold statements: those are visited on their own."""
NOT_VALUES = frozenset({"annotation", "returns", "type_params", "type_comment"})
"""Fields that hold types, not values."""
EQUALITY = (ast.Eq, ast.NotEq, ast.In, ast.NotIn)
LEAVES = frozenset(
    {
        ast.Name,
        *(
            kind
            for base in (ast.expr_context, ast.operator, ast.cmpop, ast.unaryop, ast.boolop)
            for kind in base.__subclasses__()
        ),
    }
)
"""Nodes with nothing below them worth a visit: names, operators and load/store contexts."""

Number = int | float | complex


@dataclass
class Literals:
    numbers: list[tuple[ast.expr, Number]] = field(default_factory=list)
    """Numbers that are not named (`-5` is one number, at the `-`)."""
    compared_strings: list[ast.Constant] = field(default_factory=list)
    """Strings compared with `==`, `!=`, `in` or `not in`, or matched by a `case`."""


def number(node: ast.AST) -> Number | None:
    """The value of a number literal or a negated one, else None. Booleans are not numbers."""
    negated = isinstance(node, ast.UnaryOp) and isinstance(node.op, ast.USub)
    target = node.operand if isinstance(node, ast.UnaryOp) and negated else node
    if not isinstance(target, ast.Constant):
        return None
    value = target.value
    if isinstance(value, bool) or not isinstance(value, int | float | complex):
        return None
    return -value if negated else value


def _is_constant_name(target: ast.expr) -> bool:
    return isinstance(target, ast.Name) and (
        UPPER_CASE.match(target.id) is not None
        or (target.id.startswith("__") and target.id.endswith("__"))
    )


def _is_final(annotation: ast.expr) -> bool:
    if isinstance(annotation, ast.Subscript):
        annotation = annotation.value
    return (isinstance(annotation, ast.Name) and annotation.id == "Final") or (
        isinstance(annotation, ast.Attribute) and annotation.attr == "Final"
    )


def _named_value(statement: ast.stmt) -> ast.expr | None:
    """The value a statement names: wholly for a constant, otherwise only when it is one number."""
    if isinstance(statement, ast.Assign):
        targets, value = statement.targets, statement.value
        constant = any(_is_constant_name(target) for target in targets)
    elif isinstance(statement, ast.AnnAssign) and statement.value is not None:
        targets, value = [statement.target], statement.value
        constant = _is_constant_name(statement.target) or _is_final(statement.annotation)
    else:
        return None
    if constant:
        return value
    single = all(isinstance(target, ast.Name | ast.Attribute) for target in targets)
    return value if single and number(value) is not None else None


def _expressions(statement: ast.stmt) -> Iterator[ast.AST]:
    """The roots of a statement's own expressions: no nested statements, types or parameters."""
    skip = _named_value(statement)
    for name, value in ast.iter_fields(statement):
        if name in NESTED_STATEMENTS or name in NOT_VALUES:
            continue
        for child in value if isinstance(value, list) else [value]:
            if (
                isinstance(child, ast.AST)
                and child is not skip
                and not isinstance(child, ast.arguments)
            ):
                yield child
    if isinstance(statement, ast.Match):
        for case in statement.cases:
            yield case.pattern
            if case.guard is not None:
                yield case.guard


def _compared(node: ast.Compare) -> Iterator[ast.expr]:
    operands = [node.left, *node.comparators]
    for index, op in enumerate(node.ops):
        if not isinstance(op, EQUALITY):
            continue
        left, right = operands[index], operands[index + 1]
        yield left
        yield right
        if isinstance(op, ast.In | ast.NotIn) and isinstance(right, ast.Tuple | ast.List | ast.Set):
            yield from right.elts


def collect(statements: Iterable[ast.stmt]) -> Literals:
    found = Literals()
    for statement in statements:
        stack = list(_expressions(statement))
        while stack:
            node = stack.pop()
            kind = type(node)
            if kind in LEAVES:
                continue
            if kind is ast.Constant or kind is ast.UnaryOp:
                value = number(node)
                if value is not None:
                    found.numbers.append((node, value))  # type: ignore[arg-type]
                    continue
            if kind is ast.arguments:
                continue  # a lambda's defaults name their values
            if isinstance(node, ast.Compare):
                seen: set[int] = set()
                for operand in _compared(node):
                    if (
                        isinstance(operand, ast.Constant)
                        and isinstance(operand.value, str)
                        and id(operand) not in seen
                    ):
                        seen.add(id(operand))
                        found.compared_strings.append(operand)
            elif (
                isinstance(node, ast.MatchValue)
                and isinstance(node.value, ast.Constant)
                and isinstance(node.value.value, str)
            ):
                found.compared_strings.append(node.value)
            stack.extend(ast.iter_child_nodes(node))
    found.numbers.sort(key=lambda item: (item[0].lineno, item[0].col_offset))
    found.compared_strings.sort(key=lambda item: (item.lineno, item.col_offset))
    return found
