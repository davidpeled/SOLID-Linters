# Rule performance baseline (2026-12-05, 11 rules)

.NET 10.0.115 in a 4-core Linux container, 7 timed runs per case, medians (the 1000-file case varied from 2.7 to 3.9 ms per 1,000 lines over three runs on this host; the median is shown). Rule time is the
analyzer's execution time as Roslyn reports it (`logAnalyzerExecutionTime`): settings, classification, the syntax
index, binding the names the rules look at, and all eleven rules, on a fresh compilation each run. Parsing and
compilation set-up are not counted, as the compiler does them for every analyzer. Generated files are 80 lines (one
cohesive class each, with loops, `if`s, a `switch` and named constants, so the project stays clean), the same length as the ESLint and Python benchmarks'
generated cases. Re-run with `dotnet run -c Release --project bench/SolidPrinciples.Analyzers.Bench -- --files <n>`
and compare.

| Case                            | Files |  Lines | Rules ms / file | Rules ms / 1k lines |
| ------------------------------- | ----: | -----: | --------------: | ------------------: |
| generated 100 files x 80 lines  |   100 |   8000 |           0.529 |                6.61 |
| generated 1000 files x 80 lines |  1000 |  80000 |           0.298 |                3.73 |
| generated 5000 files x 80 lines |  5000 | 400000 |           0.149 |                1.86 |

CI (`csharp-bench` in `.github/workflows/ci.yml`) runs the 1000-file case and fails above 10 ms per 1,000 lines,
the same budget as the Python plugin. The SOLID rules bind more than layer rules do (class cohesion binds every
identifier in a method body that names a member, and the override rules ask the compiler for interface mappings),
so the budget leaves room for that.

About 25 ms per compilation is fixed: the compilation's type-name set and the first namespace lookups. That is why
the 100-file case costs more per line; it is paid once per build, not per file.

What keeps it fast:

- one `CSharpSyntaxWalker` pass per file (`SyntaxIndex`) collects types, `if`s, `switch`es, names, `using`s and
  literals, so no rule walks the tree again; SOL010 and SOL011 only look up from each literal to its parents;
- depend-on-abstractions binds only names that some type in the compilation has (locals, parameters and members
  never match);
- class cohesion binds an identifier only when its text is a member name of the class.
