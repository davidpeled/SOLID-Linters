"""Rule benchmark: rule time per 1,000 lines on a generated layered project.

    uv run python bench/run.py [--files 400] [--budget 10] [--out bench-results]

Parsing is done up front and not measured, so the number is the plugin's own cost (settings,
classification, import resolution and the nine rules). Exits 1 when the median of the runs is above
the budget.
"""

from __future__ import annotations

import argparse
import ast
import statistics
import sys
import tempfile
import time
from pathlib import Path

from flake8_solid import settings
from flake8_solid.checker import check_tree

LAYOUT = [
    ("domain/model", "from billing.domain.errors.errors import DomainError"),
    ("domain/interfaces", "from billing.domain.model.x0_module import Value0x0"),
    ("application/services", "from billing.domain.interfaces.x1_module import Port1"),
    ("infrastructure/persistence", "from billing.domain.interfaces.x1_module import Port1"),
    ("presentation/controllers", "from billing.application.services.x2_module import Value2x0"),
]

HEADER = '''"""Generated module {index}."""

from __future__ import annotations

from dataclasses import dataclass
from typing import Protocol

{import_line}


class Port{index}(Protocol):
    def find(self, key: str) -> int: ...

    def save(self, key: str, value: int) -> None: ...
'''

BLOCK = """

@dataclass
class Value{index}x{block}(Base):
    name: str
    amount: int

    def doubled(self) -> int:
        total = 0
        for step in range(self.amount):
            if isinstance(step, int):
                total += step * 2
        return total

    def label(self, prefix: str = "") -> str:
        return f"{{prefix}}{{self.name}}"
"""

LINES_PER_FILE = 80
"""The same file length as the ESLint benchmark's generated cases."""


def module_source(index: int, import_line: str) -> str:
    source = HEADER.format(index=index, import_line=import_line)
    block = 0
    while len(source.splitlines()) + len(BLOCK.splitlines()) <= LINES_PER_FILE:
        source += BLOCK.format(index=index, block=block)
        block += 1
    return source + "\n" * (LINES_PER_FILE - len(source.splitlines()))


def generate(root: Path, count: int) -> list[Path]:
    (root / "pyproject.toml").write_text("[tool.solid]\n", encoding="utf-8")
    package = root / "src" / "billing"
    package.mkdir(parents=True)
    (package / "__init__.py").touch()
    files = []
    for index in range(count):
        folder, import_line = LAYOUT[index % len(LAYOUT)]
        path = package / folder / f"x{index}_module.py"
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(module_source(index, import_line), encoding="utf-8")
        files.append(path)
    return files


def measure(files: list[Path]) -> tuple[float, int, int]:
    trees = [(path, ast.parse(path.read_text(encoding="utf-8"))) for path in files]
    lines = sum(len(path.read_text(encoding="utf-8").splitlines()) for path in files)
    settings.clear_caches()
    start = time.perf_counter()
    reports = sum(len(check_tree(path, tree)) for path, tree in trees)
    return (time.perf_counter() - start) * 1000, lines, reports


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--files", type=int, default=400)
    parser.add_argument("--runs", type=int, default=7)
    parser.add_argument(
        "--budget", type=float, default=None, help="ms of rule time per 1,000 lines"
    )
    parser.add_argument("--out", type=Path, default=None, help="folder for report.md")
    args = parser.parse_args(argv)

    with tempfile.TemporaryDirectory() as directory:
        files = generate(Path(directory), args.files)
        results = [measure(files) for _ in range(args.runs)]
    lines, reports = results[0][1], results[0][2]
    median = statistics.median(ms for ms, _, _ in results)
    per_kloc = median / lines * 1000
    per_file = median / len(files)

    report = (
        "## Python rule benchmark\n\n"
        "| Files | Lines | Reports | Rule time per file | Rule time per 1,000 lines | Budget |\n"
        "| ----- | ----- | ------- | ------------------ | ------------------------- | ------ |\n"
        f"| {len(files)} | {lines} | {reports} | {per_file:.3f} ms | {per_kloc:.2f} ms | "
        f"{'-' if args.budget is None else f'{args.budget:g} ms'} |\n"
    )
    print(report)
    if args.out is not None:
        args.out.mkdir(parents=True, exist_ok=True)
        (args.out / "report.md").write_text(report, encoding="utf-8")
    if args.budget is not None and per_kloc > args.budget:
        print(
            f"Over budget: {per_kloc:.2f} ms > {args.budget:g} ms per 1,000 lines", file=sys.stderr
        )
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
