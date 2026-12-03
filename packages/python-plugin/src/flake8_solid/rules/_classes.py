"""Helpers the class rules share: what counts as a method, an interface, an override."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Sequence

FunctionNode = ast.FunctionDef | ast.AsyncFunctionDef

ABSTRACT_BASES = frozenset({"Protocol", "ABC"})
"""Subclassing one of these makes a class an interface, not an implementation."""
NEUTRAL_BASES = frozenset({"object", "Generic", "Protocol", "ABC"})
"""Bases that are not something to substitute for."""
ACCESSOR_DECORATORS = frozenset({"property", "cached_property", "setter", "getter", "deleter"})


def last_name(node: ast.expr) -> str | None:
    """`Protocol` for `Protocol`, `typing.Protocol` and `Protocol[T]`."""
    if isinstance(node, ast.Subscript):
        node = node.value
    if isinstance(node, ast.Name):
        return node.id
    if isinstance(node, ast.Attribute):
        return node.attr
    return None


def decorator_names(function: FunctionNode) -> set[str]:
    names = set()
    for decorator in function.decorator_list:
        target = decorator.func if isinstance(decorator, ast.Call) else decorator
        name = last_name(target)
        if name is not None:
            names.add(name)
    return names


def is_dunder(name: str) -> bool:
    return name.startswith("__") and name.endswith("__")


def methods(node: ast.ClassDef) -> Iterator[FunctionNode]:
    """Functions defined directly in the class body."""
    for statement in node.body:
        if isinstance(statement, ast.FunctionDef | ast.AsyncFunctionDef):
            yield statement


def is_interface(node: ast.ClassDef) -> bool:
    """A Protocol or ABC: subclasses `Protocol` / `ABC`, or uses `metaclass=ABCMeta`."""
    if any(last_name(base) in ABSTRACT_BASES for base in node.bases):
        return True
    return any(
        keyword.arg == "metaclass" and last_name(keyword.value) == "ABCMeta"
        for keyword in node.keywords
    )


def substitutable_bases(node: ast.ClassDef) -> list[ast.expr]:
    """Bases a concrete class inherits behaviour or a contract from."""
    return [base for base in node.bases if last_name(base) not in NEUTRAL_BASES]


def is_concrete_subclass(node: ast.ClassDef) -> bool:
    return not is_interface(node) and bool(substitutable_bases(node))


def is_abstract_member(function: FunctionNode) -> bool:
    return bool(decorator_names(function) & {"abstractmethod", "overload"})


def body_without_docstring(body: Sequence[ast.stmt]) -> Sequence[ast.stmt]:
    first = body[0] if body else None
    if (
        isinstance(first, ast.Expr)
        and isinstance(first.value, ast.Constant)
        and isinstance(first.value.value, str)
    ):
        return body[1:]
    return body


def is_empty_body(function: FunctionNode) -> bool:
    """`pass`, `...` or only a docstring."""
    body = body_without_docstring(function.body)
    if not body:
        return True
    if len(body) != 1:
        return False
    statement = body[0]
    return isinstance(statement, ast.Pass) or (
        isinstance(statement, ast.Expr)
        and isinstance(statement.value, ast.Constant)
        and statement.value.value is Ellipsis
    )


def raises_unsupported(
    function: FunctionNode, exceptions: Sequence[str], messages: Sequence[str]
) -> bool:
    """The body (docstring aside) is one `raise` of a listed exception or "not supported"."""
    body = body_without_docstring(function.body)
    if len(body) != 1 or not isinstance(body[0], ast.Raise) or body[0].exc is None:
        return False
    raised = body[0].exc
    target = raised.func if isinstance(raised, ast.Call) else raised
    if last_name(target) in exceptions:
        return True
    if not isinstance(raised, ast.Call) or not raised.args:
        return False
    first = raised.args[0]
    if not isinstance(first, ast.Constant) or not isinstance(first.value, str):
        return False
    text = " ".join(first.value.lower().split())
    return any(message.lower() in text for message in messages)


def class_name_of_bases(node: ast.ClassDef) -> str:
    return ", ".join(ast.unparse(base) for base in substitutable_bases(node))
