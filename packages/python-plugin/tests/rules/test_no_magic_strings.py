from __future__ import annotations

import pytest

from tests.conftest import Project

FILE = "src/app/application/router.py"


@pytest.mark.parametrize(
    "source",
    [
        # Named values.
        "if invoice.status == InvoiceStatus.PAID: pass\n",
        "match kind:\n    case PaymentKind.CARD: pass\n",
        # The empty string, `__main__`, and strings that decide no branch.
        'if name == "" or name != "": pass\nif __name__ == "__main__": main()\n',
        'log.info("paid")\nraise ValueError("not found")\nkey = "id"\n',
        'if x < "m" or y is "z": pass\n',
        # Mapping keys in a pattern are structure, not compared values.
        'match event:\n    case {"type": kind}: pass\n',
    ],
)
def test_valid(project: Project, source: str) -> None:
    assert project.codes(FILE, source) == []


def test_invalid(project: Project) -> None:
    source = """\
if invoice.status == "paid":
    pass
if "admin" != role and role not in ("guest", "anonymous", ""):
    pass
match method:
    case "card" | "bank":
        pass
    case ["cash", x] if x in {"eur"}:
        pass
"""
    assert [(p.line, p.col) for p in project.problems(FILE, source)] == [
        (1, 21),
        (3, 3),
        (3, 36),
        (3, 45),
        (6, 9),
        (6, 18),
        (8, 10),
        (8, 30),
    ]
    assert project.messages(FILE, 'ok = kind == "card"\n') == [
        'SOL011 Magic string "card" decides a branch. Name it once (a constant or an enum) so a '
        "typo is an error and a new value is a change in one place."
    ]


def test_ignored_strings(project: Project) -> None:
    project.share({"rules": {"no-magic-strings": {"ignored_strings": ["production"]}}})
    source = 'if env == "production" or env == "staging" or __name__ == "__main__": pass\n'
    # The option replaces the default list, so `__main__` is reported once it is left out.
    assert [p.col for p in project.problems(FILE, source)] == [33, 58]
