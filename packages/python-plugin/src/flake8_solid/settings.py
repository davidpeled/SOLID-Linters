"""Project settings: defaults, `solid.config.json` and `[tool.solid]` in `pyproject.toml`.

Each value comes from, in increasing order of precedence: the defaults (catalog/rules.json),
the nearest `solid.config.json` (shared with the ESLint and C# plugins), and `[tool.solid]` in the
nearest `pyproject.toml`. This module is the counterpart of `settings.ts`, `shared-config.ts` and
`layers.ts` in the ESLint plugin.
"""

from __future__ import annotations

import json
import tomllib
from collections.abc import Mapping, Sequence
from dataclasses import dataclass, field
from functools import cache
from pathlib import Path
from typing import Any

DEFAULT_LAYERS: Mapping[str, str] = {
    "domain": "domain",
    "application": "application",
    "infrastructure": "infrastructure",
    "presentation": "presentation",
}
"""Layer name -> folder name (catalog/rules.json `settings.layers`)."""

DEFAULT_SOURCE_ROOT = "src"
SHARED_CONFIG_FILE = "solid.config.json"
SEVERITIES = ("off", "warn", "error")
SETTINGS_KEYS = frozenset(
    {"source_roots", "first_party", "layers", "rules", "select", "ignore", "shared_config"}
)
SHARED_KEYS = frozenset({"$schema", "layers", "rules"})


class ConfigError(ValueError):
    """A setting holds a value the plugin cannot use."""


def normalize(value: str) -> str:
    """Lower-case and drop `-`, `_` and `.`, so `use_cases` and `useCases` compare equal."""
    return value.lower().replace("-", "").replace("_", "").replace(".", "")


@dataclass(eq=False, frozen=True)
class Settings:
    project_root: Path
    source_roots: tuple[Path, ...]
    first_party: frozenset[str]
    layers: Mapping[str, str]
    """Normalized folder -> layer name."""
    rules: Mapping[str, Mapping[str, Any]]
    """Rule name -> its `severity` and options, shared config and `[tool.solid]` merged."""
    select: tuple[str, ...]
    ignore: tuple[str, ...]
    shared_config: Path | None = None
    file_cache: dict[Path, Any] = field(default_factory=dict)
    """Path -> layer, so the rules share one classification per file."""

    def layer_of_folder(self, folder: str) -> str | None:
        return self.layers.get(normalize(folder))


def _str_list(value: object, key: str, where: str = "[tool.solid]") -> list[str]:
    if not isinstance(value, list) or not all(isinstance(item, str) for item in value):
        raise ConfigError(f"{where} {key} must be a list of strings.")
    return list(value)


def _table(value: object, key: str, where: str = "[tool.solid]") -> Mapping[str, Any]:
    if not isinstance(value, Mapping):
        raise ConfigError(f"{where} {key} must be a table.")
    return value


def _check_keys(table: Mapping[str, Any], allowed: frozenset[str], where: str) -> None:
    unknown = sorted(set(table) - allowed)
    if unknown:
        raise ConfigError(
            f"{where} has unknown key(s): {', '.join(unknown)}. "
            f"Allowed: {', '.join(sorted(allowed))}."
        )


def _layers(raw: Mapping[str, Any], where: str) -> dict[str, str | bool]:
    layers: dict[str, str | bool] = {}
    for name, folder in raw.items():
        if folder is not False and (not isinstance(folder, str) or not folder):
            raise ConfigError(f"{where} layers.{name} must be a folder name or false.")
        layers[name] = folder
    return layers


def _rules(raw: Mapping[str, Any], where: str) -> dict[str, dict[str, Any]]:
    rules: dict[str, dict[str, Any]] = {}
    for name, value in raw.items():
        if isinstance(value, str):
            value = {"severity": value}
        table = dict(_table(value, f"rules.{name}", where))
        severity = table.get("severity")
        if severity is not None and severity not in SEVERITIES:
            raise ConfigError(f'{where} rules.{name}.severity must be "off", "warn" or "error".')
        rules[name] = table
    return rules


@cache
def load_shared_config(path: Path) -> tuple[dict[str, str | bool], dict[str, dict[str, Any]]]:
    """Layers and rules from a `solid.config.json`, checked like `[tool.solid]`."""
    where = str(path)
    try:
        data = json.loads(path.read_text(encoding="utf-8"))
    except (json.JSONDecodeError, UnicodeDecodeError) as error:
        raise ConfigError(f"{where} is not valid JSON: {error}") from error
    raw = _table(data, "", where)
    _check_keys(raw, SHARED_KEYS, where)
    return (
        _layers(_table(raw.get("layers", {}), "layers", where), where),
        _rules(_table(raw.get("rules", {}), "rules", where), where),
    )


def _detect_first_party(source_roots: Sequence[Path]) -> set[str]:
    names: set[str] = set()
    for root in source_roots:
        if not root.is_dir():
            continue
        for child in root.iterdir():
            if child.name.startswith("."):
                continue
            if child.is_dir() and (child / "__init__.py").is_file():
                names.add(child.name)
            elif child.suffix == ".py" and child.is_file():
                names.add(child.stem)
    return names


def build_settings(
    raw: Mapping[str, Any], project_root: Path, shared_path: Path | None = None
) -> Settings:
    """Resolve a `[tool.solid]` table (possibly empty) and a shared config against the defaults."""
    _check_keys(raw, SETTINGS_KEYS, "[tool.solid]")
    project_root = project_root.resolve()

    use_shared = raw.get("shared_config", True)
    if not isinstance(use_shared, bool):
        raise ConfigError("[tool.solid] shared_config must be true or false.")
    shared_layers: dict[str, str | bool] = {}
    shared_rules: dict[str, dict[str, Any]] = {}
    if use_shared and shared_path is not None:
        shared_layers, shared_rules = load_shared_config(shared_path)
    else:
        shared_path = None

    if "source_roots" in raw:
        roots = [
            (project_root / root).resolve()
            for root in _str_list(raw["source_roots"], "source_roots")
        ]
    elif (project_root / DEFAULT_SOURCE_ROOT).is_dir():
        roots = [project_root / DEFAULT_SOURCE_ROOT]
    else:
        roots = [project_root]

    merged_layers: dict[str, str | bool] = {
        **DEFAULT_LAYERS,
        **shared_layers,
        **_layers(_table(raw.get("layers", {}), "layers"), "[tool.solid]"),
    }
    layers = {
        normalize(folder): name for name, folder in merged_layers.items() if isinstance(folder, str)
    }

    own_rules = _rules(_table(raw.get("rules", {}), "rules"), "[tool.solid]")
    rules = {
        name: {**shared_rules.get(name, {}), **own_rules.get(name, {})}
        for name in {*shared_rules, *own_rules}
    }

    first_party = _detect_first_party(roots) | set(
        _str_list(raw.get("first_party", []), "first_party")
    )
    return Settings(
        project_root=project_root,
        source_roots=tuple(roots),
        first_party=frozenset(first_party),
        layers=layers,
        rules=rules,
        select=tuple(_str_list(raw.get("select", []), "select")),
        ignore=tuple(_str_list(raw.get("ignore", []), "ignore")),
        shared_config=shared_path,
    )


@cache
def _find_above(directory: Path, name: str) -> Path | None:
    for candidate in (directory, *directory.parents):
        path = candidate / name
        if path.is_file():
            return path
    return None


@cache
def _load(pyproject: Path | None, shared: Path | None, fallback_root: Path) -> Settings:
    if pyproject is None:
        return build_settings({}, fallback_root, shared)
    with pyproject.open("rb") as handle:
        try:
            data = tomllib.load(handle)
        except tomllib.TOMLDecodeError as error:
            raise ConfigError(f"{pyproject} is not valid TOML: {error}") from error
    raw = data.get("tool", {}).get("solid", {})
    return build_settings(_table(raw, ""), pyproject.parent, shared)


@cache
def _resolve_dir(directory: Path) -> Path:
    return directory.resolve()


def resolve_path(path: Path) -> Path:
    """`path.resolve()` with the directory part cached: resolving is the costliest step."""
    return _resolve_dir(path.parent) / path.name


def settings_for(path: Path) -> Settings:
    """Settings for the file at `path`: nearest `pyproject.toml` and nearest `solid.config.json`."""
    directory = resolve_path(path).parent
    pyproject = _find_above(directory, "pyproject.toml")
    shared = _find_above(directory, SHARED_CONFIG_FILE)
    root = Path.cwd().resolve() if pyproject is None else pyproject.parent
    return _load(pyproject, shared, root)


def clear_caches() -> None:
    """Forget loaded settings (for tests and long-running editors)."""
    _find_above.cache_clear()
    _load.cache_clear()
    _resolve_dir.cache_clear()
    load_shared_config.cache_clear()
