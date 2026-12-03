"""Import collection: every first-party module a file imports, with the layer it belongs to."""

from __future__ import annotations

import ast
from collections.abc import Iterable
from dataclasses import dataclass
from pathlib import Path

from .layers import module_layer
from .settings import Settings


@dataclass(frozen=True)
class ImportRef:
    node: ast.Import | ast.ImportFrom
    module: str
    """The dotted module name, resolved for relative imports."""
    layer: str | None


def _package_of(path: Path, settings: Settings) -> list[str] | None:
    """The dotted package of a file, from the innermost source root that holds it."""
    roots = sorted(
        (root for root in settings.source_roots if path.is_relative_to(root)),
        key=lambda root: len(root.parts),
        reverse=True,
    )
    if not roots:
        return None
    return list(path.parent.relative_to(roots[0]).parts)


def _modules(node: ast.Import | ast.ImportFrom, path: Path, settings: Settings) -> list[str]:
    if isinstance(node, ast.Import):
        return [
            alias.name for alias in node.names if alias.name.split(".")[0] in settings.first_party
        ]
    if node.level == 0:
        base = node.module or ""
        if base.split(".")[0] not in settings.first_party:
            return []
    else:
        package = _package_of(path, settings)
        if package is None or node.level - 1 > len(package):
            return []
        parts = package[: len(package) - (node.level - 1)]
        base = ".".join([*parts, *([node.module] if node.module else [])])
    # `from billing import infrastructure` imports a sub-package: classify each name too.
    return [base, *(f"{base}.{alias.name}" for alias in node.names if alias.name != "*")]


def collect_imports(
    nodes: Iterable[ast.Import | ast.ImportFrom], path: Path, settings: Settings
) -> list[ImportRef]:
    """The first-party modules named by these imports (nested and `TYPE_CHECKING` ones included)."""
    refs: list[ImportRef] = []
    for node in nodes:
        for module in _modules(node, path, settings):
            refs.append(ImportRef(node, module, module_layer(module, settings)))
    return refs
