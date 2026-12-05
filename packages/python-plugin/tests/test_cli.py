from __future__ import annotations

import pytest

from flake8_solid.cli import main
from tests.conftest import Project

EMPTY = "class Printer(Device):\n    def scan(self) -> None:\n        pass\n"
SWITCH = (
    "def f(x):\n"
    "    if isinstance(x, A): a()\n"
    "    elif isinstance(x, B): b()\n"
    "    elif isinstance(x, C): c()\n"
)


def run(capsys: pytest.CaptureFixture[str], *args: str) -> tuple[int, str, str]:
    code = main(list(args))
    out, err = capsys.readouterr()
    return code, out, err


def test_clean_project(project: Project, capsys: pytest.CaptureFixture[str]) -> None:
    project.write("src/app/domain/model/invoice.py", "class Invoice:\n    pass\n")
    assert run(capsys, str(project.root)) == (0, "", "")


def test_errors_fail_and_skipped_folders(
    project: Project, capsys: pytest.CaptureFixture[str]
) -> None:
    project.write("src/app/infrastructure/printer.py", EMPTY)
    project.write(".venv/lib/app/printer.py", EMPTY)
    project.write("src/app/node_modules/printer.py", EMPTY)
    code, out, err = run(capsys, str(project.root / "src"))
    assert code == 1
    assert out.splitlines() == [
        f"{project.root / 'src/app/infrastructure/printer.py'}:2:5: SOL008 "
        + out.split("SOL008 ", 1)[1].splitlines()[0]
    ]
    assert out.rstrip().endswith("[error]")
    assert "1 problem (1 error, 0 warnings)" in err


def test_warnings_pass_unless_over_the_limit(
    project: Project, capsys: pytest.CaptureFixture[str]
) -> None:
    path = project.write("src/app/application/fees.py", SWITCH)
    code, out, err = run(capsys, str(path))
    assert code == 0
    assert out.rstrip().endswith("[warn]")
    assert "(0 errors, 1 warning)" in err
    assert run(capsys, str(path), "--max-warnings", "0")[0] == 1
    assert run(capsys, str(path), "--max-warnings", "1")[0] == 0


def test_severity_from_config(project: Project, capsys: pytest.CaptureFixture[str]) -> None:
    path = project.write("src/app/application/fees.py", SWITCH)
    project.share({"rules": {"no-type-switch": "error"}})
    assert run(capsys, str(path))[0] == 1
    project.configure('[tool.solid.rules]\n"no-type-switch" = "off"\n')
    assert run(capsys, str(path)) == (0, "", "")


def test_select_and_ignore(project: Project, capsys: pytest.CaptureFixture[str]) -> None:
    project.write("src/app/infrastructure/printer.py", EMPTY)
    project.write("src/app/application/fees.py", SWITCH)
    root = str(project.root)
    assert "SOL008" not in run(capsys, root, "--select", "sol004")[1]
    assert "SOL008" not in run(capsys, root, "--ignore", "SOL008, ")[1]
    project.configure('ignore = ["SOL008"]')
    assert "SOL008" not in run(capsys, root)[1]
    project.configure('select = ["SOL008"]')
    assert "SOL004" not in run(capsys, root)[1]


def test_noqa(project: Project, capsys: pytest.CaptureFixture[str]) -> None:
    project.write(
        "src/app/infrastructure/printer.py",
        """\
        class A(Device):
            def a(self): pass  # noqa
            def b(self): pass  # noqa: SOL008
            def c(self): pass  # NOQA:E501,SOL008
            def d(self): pass  # noqa: E501
            def e(self): pass
        """,
    )
    code, out, _err = run(capsys, str(project.root))
    assert code == 1
    assert [line.split(":")[1] for line in out.splitlines()] == ["5", "6"]


def test_noqa_past_the_end(project: Project, capsys: pytest.CaptureFixture[str]) -> None:
    project.configure("[tool.solid.rules.class-size]\nmax_methods = 0\n")
    project.write("src/app/domain/a.py", "")
    project.write("src/app/domain/b.py", "class A:\n    def a(self): return 1\n")
    assert run(capsys, str(project.root))[0] == 0


def test_syntax_and_config_errors(project: Project, capsys: pytest.CaptureFixture[str]) -> None:
    project.write("src/app/domain/invoice.py", "def (:\n")
    code, out, _err = run(capsys, str(project.root))
    assert code == 1
    assert "E999 SyntaxError" in out
    project.write("src/app/domain/invoice.py", "")
    project.configure("bogus = 1")
    code, out, _err = run(capsys, str(project.root))
    assert code == 1
    assert "SOL000" in out


def test_missing_path(capsys: pytest.CaptureFixture[str]) -> None:
    code, _out, err = run(capsys, "does/not/exist")
    assert code == 2
    assert "no such file or folder" in err


def test_list_rules(capsys: pytest.CaptureFixture[str]) -> None:
    code, out, _err = run(capsys, "--list-rules")
    assert code == 0
    assert len(out.splitlines()) == 11
    assert out.startswith("SOL001  SRP  class-size")
