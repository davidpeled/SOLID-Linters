"""Every rule matches catalog/rules.json, and is registered once, documented, tested and listed."""

from __future__ import annotations

import json
import re
from pathlib import Path
from typing import Any

import pytest

from flake8_solid.rule import Rule
from flake8_solid.rules import RULES
from flake8_solid.settings import DEFAULT_LAYERS

REPO = Path(__file__).resolve().parents[3]
CATALOG: dict[str, Any] = json.loads((REPO / "catalog" / "rules.json").read_text(encoding="utf-8"))
DOCS = REPO / "docs" / "python-plugin" / "rules"
TESTS = Path(__file__).parent / "rules"


def catalog_defaults(options: dict[str, Any]) -> dict[str, Any]:
    """The catalog's defaults for Python: a value given per language is the Python one."""
    return {
        key: value["python"] if isinstance(value, dict) else value for key, value in options.items()
    }


def test_rules_match_the_catalog() -> None:
    assert [rule.code for rule in RULES] == [entry["code"] for entry in CATALOG["rules"]]
    for rule, entry in zip(RULES, CATALOG["rules"], strict=True):
        assert (rule.name, rule.principle, rule.severity) == (
            entry["name"],
            entry["principle"],
            entry["severity"],
        )
        assert dict(rule.defaults) == catalog_defaults(entry["options"]), rule.name


def test_layers_match_the_catalog() -> None:
    assert dict(DEFAULT_LAYERS) == CATALOG["settings"]["layers"]


def test_codes_and_names_are_unique_and_ordered() -> None:
    codes = [rule.code for rule in RULES]
    assert codes == [f"SOL{index:03}" for index in range(1, len(RULES) + 1)]
    assert len({rule.name for rule in RULES}) == len(RULES)


def test_the_eslint_plugin_has_the_same_rules() -> None:
    eslint_docs = REPO / "docs" / "eslint-plugin" / "rules"
    assert sorted(path.stem for path in eslint_docs.glob("*.md")) == sorted(
        rule.name for rule in RULES
    )


@pytest.mark.parametrize("rule", RULES, ids=lambda rule: rule.code)
def test_rule_has_doc_and_tests(rule: Rule) -> None:
    doc = DOCS / f"{rule.name}.md"
    assert doc.is_file(), f"missing {doc}"
    assert doc.read_text(encoding="utf-8").startswith(f"# {rule.code} {rule.name}\n")
    assert (TESTS / f"test_{rule.name.replace('-', '_')}.py").is_file()


def test_readme_lists_every_rule() -> None:
    readme = (REPO / "packages" / "python-plugin" / "README.md").read_text(encoding="utf-8")
    listed = re.findall(r"^\| (SOL\d{3}) \| [A-Z]+ +\| \[([a-z-]+)\]", readme, flags=re.MULTILINE)
    assert listed == [(rule.code, rule.name) for rule in RULES]
