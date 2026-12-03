"""SOL004 no-type-switch: no if/elif or match ladders over the runtime type of a value."""

from __future__ import annotations

import ast
from collections import Counter
from collections.abc import Iterator, Mapping, Sequence
from typing import Any

from ..rule import Context, Rule

LITERALS = (ast.Constant, ast.Name, ast.Attribute)


def _class_subject(node: ast.expr) -> ast.expr | None:
    """`type(x)`, `x.__class__` and `x.__class__.__name__`: the subject is `x`."""
    if isinstance(node, ast.Attribute) and node.attr == "__name__":
        node = node.value
    if isinstance(node, ast.Attribute) and node.attr == "__class__":
        return node.value
    if (
        isinstance(node, ast.Call)
        and isinstance(node.func, ast.Name)
        and node.func.id == "type"
        and len(node.args) == 1
    ):
        return node.args[0]
    return None


def _is_discriminant(node: ast.expr, discriminants: Sequence[str]) -> bool:
    return isinstance(node, ast.Attribute) and node.attr in discriminants


def tested_subject(test: ast.expr, discriminants: Sequence[str]) -> str | None:
    """The value whose type a condition tests, as source text, or None when it is no type test."""
    if isinstance(test, ast.BoolOp) and isinstance(test.op, ast.Or):
        subjects = {tested_subject(value, discriminants) for value in test.values}
        return subjects.pop() if len(subjects) == 1 else None
    if (
        isinstance(test, ast.Call)
        and isinstance(test.func, ast.Name)
        and test.func.id == "isinstance"
        and len(test.args) == 2
    ):
        return ast.unparse(test.args[0])
    if (
        isinstance(test, ast.Compare)
        and len(test.ops) == 1
        and isinstance(test.ops[0], ast.Is | ast.Eq)
    ):
        for side, other in ((test.left, test.comparators[0]), (test.comparators[0], test.left)):
            subject = _class_subject(side)
            if subject is not None:
                return ast.unparse(subject)
            if _is_discriminant(side, discriminants) and isinstance(other, LITERALS):
                return ast.unparse(side)
    return None


def _is_class_pattern(pattern: ast.pattern) -> bool:
    if isinstance(pattern, ast.MatchAs) and pattern.pattern is not None:
        return _is_class_pattern(pattern.pattern)
    if isinstance(pattern, ast.MatchOr):
        return all(_is_class_pattern(option) for option in pattern.patterns)
    return isinstance(pattern, ast.MatchClass)


def _is_value_pattern(pattern: ast.pattern) -> bool:
    if isinstance(pattern, ast.MatchOr):
        return all(_is_value_pattern(option) for option in pattern.patterns)
    return isinstance(pattern, ast.MatchValue)


def _largest(subjects: Sequence[str]) -> tuple[str, int]:
    return Counter(subjects).most_common(1)[0] if subjects else ("", 0)


def _message(statement: str, subject: str, count: int) -> str:
    return (
        f"This {statement} branches on the type of `{subject}` {count} times. Every new type means "
        "editing it again: move the behaviour into the types "
        "(a method, a strategy or a lookup table)."
    )


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    discriminants = options["discriminants"]
    minimum = options["min_branches"]
    ifs = context.nodes(ast.If)
    elifs = {
        id(node.orelse[0])
        for node in ifs
        if len(node.orelse) == 1 and isinstance(node.orelse[0], ast.If)
    }
    for node in ifs:
        if id(node) in elifs:
            continue
        subjects: list[str] = []
        current: ast.stmt | None = node
        while isinstance(current, ast.If):
            subject = tested_subject(current.test, discriminants)
            if subject is not None:
                subjects.append(subject)
            current = (
                current.orelse[0]
                if len(current.orelse) == 1 and isinstance(current.orelse[0], ast.If)
                else None
            )
        subject, count = _largest(subjects)
        if count >= minimum:
            yield node, _message("if/elif chain", subject, count)
    for match in context.nodes(ast.Match):
        if _is_discriminant(match.subject, discriminants):
            count = sum(1 for case in match.cases if _is_value_pattern(case.pattern))
        else:
            count = sum(1 for case in match.cases if _is_class_pattern(case.pattern))
        if count >= minimum:
            yield match, _message("match", ast.unparse(match.subject), count)


RULE = Rule(
    code="SOL004",
    name="no-type-switch",
    principle="OCP",
    severity="warn",
    description="No isinstance or match ladders over the type of a value",
    defaults={"min_branches": 3, "discriminants": []},
    check=check,
)
