"""SOL002 class-cohesion: a class's methods share its state (LCOM4)."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule
from ._classes import FunctionNode, decorator_names, is_dunder, methods


def _self_name(function: FunctionNode) -> str | None:
    positional = [*function.args.posonlyargs, *function.args.args]
    return positional[0].arg if positional else None


def _uses(function: FunctionNode, self_name: str) -> set[str]:
    """Every `self.name` the method reads or writes, nested functions included, classes not."""
    names: set[str] = set()
    stack: list[ast.AST] = list(function.body)
    while stack:
        node = stack.pop()
        if isinstance(node, ast.ClassDef):
            continue
        if (
            isinstance(node, ast.Attribute)
            and isinstance(node.value, ast.Name)
            and node.value.id == self_name
        ):
            names.add(node.attr)
        stack.extend(ast.iter_child_nodes(node))
    return names


def cohesion_groups(uses: Mapping[str, set[str]]) -> list[list[str]]:
    """Groups of methods linked by shared fields or calls. Stateless methods are left out."""
    method_names = set(uses)
    parent: dict[str, str] = {}

    def find(name: str) -> str:
        root = name
        while parent[root] != root:
            root = parent[root]
        parent[name] = root
        return root

    def union(a: str, b: str) -> None:
        parent[find(a)] = find(b)

    field_owner: dict[str, str] = {}
    stateful = [(name, used) for name, used in uses.items() if used]
    for name, _ in stateful:
        parent[name] = name
    for name, used in stateful:
        for use in sorted(used):
            if use in method_names:
                parent.setdefault(use, use)
                union(name, use)
            elif use in field_owner:
                union(name, field_owner[use])
            else:
                field_owner[use] = name
    groups: dict[str, list[str]] = {}
    for name in parent:
        groups.setdefault(find(name), []).append(name)
    return list(groups.values())


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    for node in context.nodes(ast.ClassDef):
        uses: dict[str, set[str]] = {}
        for function in methods(node):
            if is_dunder(function.name) or decorator_names(function) & {
                "staticmethod",
                "classmethod",
                "overload",
            }:
                continue
            self_name = _self_name(function)
            if self_name is None:
                continue
            used = _uses(function, self_name) - {function.name}
            uses[function.name] = uses.get(function.name, set()) | used
        if sum(1 for used in uses.values() if used) < options["min_methods"]:
            continue
        groups = cohesion_groups(uses)
        if len(groups) <= options["max_components"]:
            continue
        listed = ", ".join(f"[{', '.join(group)}]" for group in groups)
        yield (
            node,
            f"{node.name} has {len(groups)} groups of methods that share no fields: {listed}. "
            "Each group is a separate responsibility; move it to its own class.",
        )


RULE = Rule(
    code="SOL002",
    name="class-cohesion",
    principle="SRP",
    severity="warn",
    description="A class's methods share its state (LCOM4)",
    defaults={"max_components": 1, "min_methods": 4},
    check=check,
)
