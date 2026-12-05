# Rule performance baseline (2026-12-05, 11 rules)

Python 3.13.18 in a Linux container, 7 timed runs per case, medians. Rule time covers everything the
plugin does per file (settings, classification, import resolution and all eleven rules) with cold caches;
parsing is done up front and not counted, as flake8 parses once for every plugin. Generated files are 80
lines (a Protocol plus dataclasses with methods, an `isinstance` check and a first-party import), the
same length as the ESLint benchmark's generated cases. Re-run with `uv run python bench/run.py --files <n>`
and compare.

| Case                            | Files |  Lines | Rules ms / file | Rules ms / 1k lines |
| ------------------------------- | ----: | -----: | --------------: | ------------------: |
| generated 100 files x 80 lines  |   100 |   8000 |           0.408 |                5.10 |
| generated 1000 files x 80 lines |  1000 |  80000 |           0.441 |                5.51 |
| generated 5000 files x 80 lines |  5000 | 400000 |           0.429 |                5.36 |

CI (`python-bench` in `.github/workflows/ci.yml`) runs the 1000-file case and fails above 10 ms per
1,000 lines. That is twice the ESLint budget because, unlike the DDD rules, the SOLID rules read class
bodies: `class-cohesion` walks every method body to find `self.<name>` uses, which is about a third of the
time. Pure-Python AST walking is several times slower than the ESLint traversal in V8.

The cost is per file, not per line. The first version ran `ast.walk` over the whole tree in every rule
(22 ms per 1,000 lines); collecting the file's statements once in `Context.nodes()` and walking only
statements (classes, `if`, `match` and imports are all statements) brought it to 4.4 ms.

`no-magic-numbers` and `no-magic-strings` (added 2026-12-05) need every expression, not only statements.
`literals.py` collects both rules' literals in one walk over each statement's own expressions, skipping names
and operators; that walk is the 1 ms per 1,000 lines they added (4.47 -> 5.51).
