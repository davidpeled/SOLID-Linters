from __future__ import annotations

import pytest

from tests.conftest import Project

SERVICE = "src/app/billing/application/services/invoice_service.py"


@pytest.mark.parametrize(
    "source",
    [
        "from app.billing.domain.interfaces.invoices import Invoices",
        "from ...domain.model import invoice",
        "import json\nimport requests\nfrom infrastructure import x",  # not first-party
        "from ....... import too_far",
        "from app.billing import application",
    ],
)
def test_valid(project: Project, source: str) -> None:
    assert project.codes(SERVICE, source) == []


@pytest.mark.parametrize(
    ("path", "source"),
    [
        # Concrete layers, files outside the layers and tests may import anything.
        (
            "src/app/billing/infrastructure/db/invoices_repository.py",
            "from app.billing.domain import x",
        ),
        ("src/app/billing/bootstrap/main.py", "from app.billing.infrastructure.db import Db"),
        (
            "src/app/billing/application/test_service.py",
            "from app.billing.infrastructure import Db",
        ),
        ("tests/application/service.py", "from app.billing.infrastructure import Db"),
        ("../outside/application/x.py", "from app.billing.infrastructure import Db"),
    ],
)
def test_outside_abstract_layers(project: Project, path: str, source: str) -> None:
    assert project.codes(path, source) == []


@pytest.mark.parametrize(
    ("source", "module"),
    [
        ("from app.billing.infrastructure.db import Db", "app.billing.infrastructure.db"),
        ("import app.billing.presentation.http", "app.billing.presentation.http"),
        ("from ...infrastructure.db import Db", "app.billing.infrastructure.db"),
        ("from app.billing import infrastructure", "app.billing.infrastructure"),
        (
            "from typing import TYPE_CHECKING\n"
            "if TYPE_CHECKING:\n    from app.billing.infrastructure import Db",
            "app.billing.infrastructure",
        ),
        ("def f():\n    from ... import infrastructure", "app.billing.infrastructure"),
    ],
)
def test_invalid(project: Project, source: str, module: str) -> None:
    problems = project.problems(SERVICE, source)
    assert [(p.code, p.severity) for p in problems] == [("SOL009", "error")]
    assert f"application code imports {problems[0].message.split(' ')[3]} code (`{module}`)" in (
        problems[0].message
    )


def test_layers_and_options(project: Project) -> None:
    project.configure(
        """
        first_party = ["shared"]

        [tool.solid.layers]
        infrastructure = "adapters"
        presentation = false

        [tool.solid.rules.depend-on-abstractions]
        abstract_layers = ["domain"]
        """
    )
    domain = "src/app/domain/model/invoice.py"
    assert project.codes(domain, "from app.adapters.db import Db") == ["SOL009"]
    assert project.codes(domain, "from shared.adapters.db import Db") == ["SOL009"]
    assert project.codes(domain, "from app.infrastructure.db import Db") == []
    assert project.codes(domain, "from app.presentation import x") == []
    assert project.codes(SERVICE, "from app.adapters.db import Db") == []
