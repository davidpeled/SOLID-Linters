"""SOL006 consistent-override-signature: an override accepts every call its base method accepts."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule
from ._classes import FunctionNode, decorator_names, methods


def _parameters(function: FunctionNode) -> tuple[int, list[str], bool, bool]:
    """(required arguments, parameter names, takes *args, takes **kwargs), `self` left out."""
    args = function.args
    positional = [*args.posonlyargs, *args.args][1:]
    required_positional = max(0, len(positional) - len(args.defaults))
    required_keyword = sum(1 for default in args.kw_defaults if default is None)
    names = [arg.arg for arg in [*positional, *args.kwonlyargs]]
    return (
        required_positional + required_keyword,
        names,
        args.vararg is not None,
        args.kwarg is not None,
    )


def _instance_methods(node: ast.ClassDef) -> dict[str, FunctionNode]:
    return {
        function.name: function
        for function in methods(node)
        if not decorator_names(function) & {"staticmethod", "classmethod", "overload", "property"}
    }


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    classes = {node.name: node for node in context.nodes(ast.ClassDef)}

    def base_method(node: ast.ClassDef, name: str) -> tuple[str, FunctionNode] | None:
        seen = {node.name}
        queue = [base.id for base in node.bases if isinstance(base, ast.Name)]
        while queue:
            base_name = queue.pop(0)
            base = classes.get(base_name)
            if base is None or base_name in seen:
                continue
            seen.add(base_name)
            found = _instance_methods(base).get(name)
            if found is not None:
                return base_name, found
            queue.extend(item.id for item in base.bases if isinstance(item, ast.Name))
        return None

    for node in classes.values():
        for name, function in _instance_methods(node).items():
            found = base_method(node, name)
            if found is None:
                continue
            owner, base = found
            required, names, varargs, kwargs = _parameters(function)
            base_required, base_names, _, _ = _parameters(base)
            if required > base_required:
                yield (
                    function,
                    f"{node.name}.{name} requires {required} argument(s), but {owner}.{name} "
                    f"requires {base_required}. Callers written against {owner} pass too few: make "
                    "the extra parameters optional.",
                )
                continue
            dropped = [param for param in base_names if param not in names]
            if dropped and not (varargs and kwargs):
                yield (
                    function,
                    f"{node.name}.{name} drops {', '.join(dropped)}, which {owner}.{name} accepts. "
                    f"Callers written against {owner} that pass it break: keep the parameter.",
                )


RULE = Rule(
    code="SOL006",
    name="consistent-override-signature",
    principle="LSP",
    severity="warn",
    description="Overrides accept every call the base method accepts",
    defaults={},
    check=check,
)
