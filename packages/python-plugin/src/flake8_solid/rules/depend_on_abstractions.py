"""SOL009 depend-on-abstractions: high-level layers do not import concrete layers."""

from __future__ import annotations

import ast
from collections.abc import Iterator, Mapping
from typing import Any

from ..rule import Context, Rule


def check(context: Context, options: Mapping[str, Any]) -> Iterator[tuple[ast.AST, str]]:
    layer = context.layer
    if layer is None or layer not in options["abstract_layers"]:
        return
    reported: set[tuple[int, str]] = set()
    for ref in context.imports:
        if ref.layer is None or ref.layer not in options["concrete_layers"]:
            continue
        key = (id(ref.node), ref.layer)
        if key in reported:
            continue
        reported.add(key)
        yield (
            ref.node,
            f"{layer} code imports {ref.layer} code (`{ref.module}`). High-level policy must not "
            f"depend on details: declare the abstraction it needs in the {layer} layer and let "
            f"{ref.layer} implement it.",
        )


RULE = Rule(
    code="SOL009",
    name="depend-on-abstractions",
    principle="DIP",
    severity="error",
    description="domain and application do not import infrastructure or presentation",
    defaults={
        "abstract_layers": ["domain", "application"],
        "concrete_layers": ["infrastructure", "presentation"],
    },
    check=check,
)
