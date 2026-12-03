"""Layer classification: which layer a file or a module belongs to.

Rules never parse paths themselves; they read `Context.layer` and `ImportRef.layer`.
"""

from __future__ import annotations

from collections.abc import Sequence
from pathlib import Path

from .settings import Settings

TEST_FOLDERS = frozenset({"tests", "test", "__tests__"})
IGNORED_FILES = frozenset({"conftest.py"})


def _is_test_file(name: str) -> bool:
    stem = name.rsplit(".", 1)[0]
    return stem.startswith("test_") or stem.endswith("_test")


def innermost_layer(segments: Sequence[str], settings: Settings) -> str | None:
    """The layer named by the innermost segment, so nested bounded contexts get their own layers."""
    for segment in reversed(segments):
        layer = settings.layer_of_folder(segment)
        if layer is not None:
            return layer
    return None


def classify(path: Path, settings: Settings) -> str | None:
    """The layer of a file, or None for files outside every layer and for tests."""
    if path in settings.file_cache:
        cached: str | None = settings.file_cache[path]
        return cached
    layer = _classify(path, settings)
    settings.file_cache[path] = layer
    return layer


def _folders(path: Path, settings: Settings) -> tuple[str, ...] | None:
    try:
        return path.parent.relative_to(settings.project_root).parts
    except ValueError:
        return None


def is_test_path(path: Path, settings: Settings) -> bool:
    """Test modules and anything under a test folder. No rule checks them."""
    if path.name in IGNORED_FILES or _is_test_file(path.name):
        return True
    folders = _folders(path, settings) or ()
    return any(folder in TEST_FOLDERS for folder in folders)


def _classify(path: Path, settings: Settings) -> str | None:
    folders = _folders(path, settings)
    if folders is None or is_test_path(path, settings):
        return None
    return innermost_layer(folders, settings)


def module_layer(module: str, settings: Settings) -> str | None:
    """The layer of a dotted module name (`billing.infrastructure.db`)."""
    return innermost_layer(module.split("."), settings)
