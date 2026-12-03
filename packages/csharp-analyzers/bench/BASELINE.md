# Rule performance baseline (2026-12-03, 9 rules)

.NET 10.0.15 on a 4-core Intel Xeon @ 2.30GHz (Linux container), 7 timed runs per case, medians. Rule time is the
analyzer's execution time as Roslyn reports it (`logAnalyzerExecutionTime`): settings, classification, the syntax
index, binding the names the rules look at, and all nine rules, on a fresh compilation each run. Parsing and
compilation set-up are not counted, as the compiler does them for every analyzer. Generated files are 80 lines (one
cohesive class each, with loops, `if`s and a `switch`), the same length as the ESLint and Python benchmarks'
generated cases. Re-run with `dotnet run -c Release --project bench/SolidPrinciples.Analyzers.Bench -- --files <n>`
and compare.

| Case                            | Files |  Lines | Rules ms / file | Rules ms / 1k lines |
| ------------------------------- | ----: | -----: | --------------: | ------------------: |
| generated 100 files x 80 lines  |   100 |   8000 |           0.379 |                4.74 |
| generated 1000 files x 80 lines |  1000 |  80000 |           0.257 |                3.21 |
| generated 5000 files x 80 lines |  5000 | 400000 |           0.152 |                1.90 |

CI (`csharp-bench` in `.github/workflows/ci.yml`) runs the 1000-file case and fails above 10 ms per 1,000 lines,
the same budget as the Python plugin. The SOLID rules bind more than layer rules do (class cohesion binds every
identifier in a method body that names a member, and the override rules ask the compiler for interface mappings),
so the budget leaves room for that.

About 25 ms per compilation is fixed: the compilation's type-name set and the first namespace lookups. That is why
the 100-file case costs more per line; it is paid once per build, not per file.

What keeps it fast:

- one `CSharpSyntaxWalker` pass per file (`SyntaxIndex`) collects types, `if`s, `switch`es, names and `using`s, so
  no rule walks the tree again;
- depend-on-abstractions binds only names that some type in the compilation has (locals, parameters and members
  never match);
- class cohesion binds an identifier only when its text is a member name of the class.
