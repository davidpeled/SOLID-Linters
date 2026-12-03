from __future__ import annotations

import json
from pathlib import Path
from typing import Any

import pytest

from flake8_solid.layers import classify, module_layer
from flake8_solid.rules import RULES
from flake8_solid.settings import (
    ConfigError,
    build_settings,
    load_shared_config,
    normalize,
    settings_for,
)
from tests.conftest import Project


def test_normalize() -> None:
    assert normalize("Use_Cases") == normalize("use-cases") == normalize("use.cases") == "usecases"


def test_source_roots_default_to_src_then_the_project_root(tmp_path: Path) -> None:
    assert build_settings({}, tmp_path).source_roots == (tmp_path.resolve(),)
    (tmp_path / "src").mkdir()
    assert build_settings({}, tmp_path).source_roots == (tmp_path.resolve() / "src",)
    custom = build_settings({"source_roots": ["lib", "services"]}, tmp_path)
    assert custom.source_roots == (tmp_path.resolve() / "lib", tmp_path.resolve() / "services")


def test_first_party_detection(tmp_path: Path) -> None:
    src = tmp_path / "src"
    (src / "pkg").mkdir(parents=True)
    (src / "pkg" / "__init__.py").touch()
    (src / "single.py").touch()
    (src / "notes.txt").touch()
    (src / "not_a_package").mkdir()
    (src / ".hidden").mkdir()
    settings = build_settings({"first_party": ["extra"]}, tmp_path)
    assert settings.first_party == {"pkg", "single", "extra"}
    assert build_settings({"source_roots": ["missing"]}, tmp_path).first_party == frozenset()


def test_layers(tmp_path: Path) -> None:
    settings = build_settings(
        {"layers": {"application": "use_cases", "presentation": False, "shared": "kernel"}},
        tmp_path,
    )
    assert module_layer("app.use-cases.pay", settings) == "application"
    assert module_layer("app.UseCases", settings) == "application"
    assert module_layer("app.application", settings) is None
    assert module_layer("app.presentation", settings) is None
    assert module_layer("app.kernel.ids", settings) == "shared"
    # The innermost layer folder wins, so a bounded context nests its own layers.
    assert module_layer("app.infrastructure.billing.domain.x", settings) == "domain"


def test_classify(tmp_path: Path) -> None:
    settings = build_settings({}, tmp_path)
    root = tmp_path.resolve()
    assert classify(root / "src/app/domain/model/invoice.py", settings) == "domain"
    assert classify(root / "src/app/domain/model/invoice.py", settings) == "domain"  # cached
    assert classify(root / "src/app/main.py", settings) is None
    assert classify(root / "src/app/domain/test_invoice.py", settings) is None
    assert classify(Path("/elsewhere/domain/x.py"), settings) is None


@pytest.mark.parametrize(
    ("raw", "message"),
    [
        ({"unknown": 1}, "[tool.solid] has unknown key(s): unknown"),
        ({"source_roots": "src"}, "source_roots must be a list of strings"),
        ({"first_party": [1]}, "first_party must be a list of strings"),
        ({"shared_config": "no"}, "shared_config must be true or false"),
        ({"layers": []}, "layers must be a table"),
        ({"layers": {"domain": ""}}, "layers.domain must be a folder name or false"),
        ({"layers": {"domain": True}}, "layers.domain must be a folder name or false"),
        ({"rules": {"class-size": 3}}, "rules.class-size must be a table"),
        ({"rules": {"class-size": "loud"}}, 'rules.class-size.severity must be "off", "warn"'),
    ],
)
def test_invalid_settings(tmp_path: Path, raw: dict[str, Any], message: str) -> None:
    with pytest.raises(ConfigError) as error:
        build_settings(raw, tmp_path)
    assert message in str(error.value)


@pytest.mark.parametrize(
    ("rule", "options", "message"),
    [
        ("class-size", {"max_line": 3}, "rules.class-size has unknown option(s): max_line"),
        ("class-size", {"max_lines": "3"}, "rules.class-size.max_lines must be an integer"),
        ("no-type-switch", {"discriminants": "kind"}, "discriminants must be a list of strings"),
        ("no-type-switch", {"discriminants": [1]}, "discriminants must be a list of strings"),
        ("consistent-override-signature", {"strict": True}, "Allowed: severity, none."),
    ],
)
def test_invalid_rule_options(
    tmp_path: Path, rule: str, options: dict[str, Any], message: str
) -> None:
    settings = build_settings({"rules": {rule: options}}, tmp_path)
    by_name = {r.name: r for r in RULES}
    with pytest.raises(ConfigError) as error:
        by_name[rule].options(settings)
    assert message in str(error.value)


def test_shared_config_precedence(project: Project) -> None:
    project.share(
        {
            "$schema": "../catalog/config.schema.json",
            "layers": {"infrastructure": "adapters"},
            "rules": {
                "class-size": {"severity": "error", "max_lines": 10, "max_methods": 2},
                "class-cohesion": "off",
            },
        }
    )
    project.configure("[tool.solid.rules.class-size]\nmax_methods = 4\n")
    settings = settings_for(project.root / "src/app/x.py")
    assert settings.shared_config == project.root.resolve() / "solid.config.json"
    assert module_layer("app.adapters", settings) == "infrastructure"
    size = next(rule for rule in RULES if rule.name == "class-size")
    assert size.effective_severity(settings) == "error"
    assert size.options(settings) == {"max_lines": 10, "max_methods": 4}
    cohesion = next(rule for rule in RULES if rule.name == "class-cohesion")
    assert cohesion.effective_severity(settings) == "off"


def test_shared_config_can_be_ignored(project: Project) -> None:
    project.share({"rules": {"class-size": "off"}})
    project.configure("shared_config = false")
    settings = settings_for(project.root / "src/app/x.py")
    assert settings.shared_config is None
    assert settings.rules == {}


def test_shared_config_without_pyproject(tmp_path: Path, monkeypatch: pytest.MonkeyPatch) -> None:
    (tmp_path / "solid.config.json").write_text('{"rules": {"class-size": "error"}}')
    monkeypatch.chdir(tmp_path)
    settings = settings_for(tmp_path / "pkg" / "x.py")
    assert settings.rules == {"class-size": {"severity": "error"}}


@pytest.mark.parametrize(
    ("text", "message"),
    [
        ("{not json", "is not valid JSON"),
        ("[]", "must be a table"),
        ('{"extends": "x"}', "has unknown key(s): extends"),
        ('{"layers": {"domain": 1}}', "layers.domain must be a folder name or false"),
        ('{"rules": {"class-size": "loud"}}', "severity must be"),
    ],
)
def test_invalid_shared_config(tmp_path: Path, text: str, message: str) -> None:
    path = tmp_path / "solid.config.json"
    path.write_text(text)
    load_shared_config.cache_clear()
    with pytest.raises(ConfigError) as error:
        load_shared_config(path)
    assert message in str(error.value)


def test_invalid_toml(project: Project) -> None:
    (project.root / "pyproject.toml").write_text("[tool.solid\n")
    project.share(json.dumps({}))
    with pytest.raises(ConfigError, match="is not valid TOML"):
        settings_for(project.root / "src/app/x.py")
