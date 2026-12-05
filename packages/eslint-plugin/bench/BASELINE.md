# Rule performance baseline (2026-12-05, 11 rules)

Node v22.23.5, 3 timed run(s) per case after one warm-up, medians. Times are totals for the whole repository.
Measured in a Linux container on generated layered repositories (`bench/generate.ts`). Re-run with
`npm run bench` and compare. CI fails above 5 ms of rule time per 1,000 lines.

| Case                             | Files |  Lines | Wall (ms) | Parse (ms) | Rules (ms) | Rules ms / file | Rules ms / 1k lines | Reports |
| -------------------------------- | ----: | -----: | --------: | ---------: | ---------: | --------------: | ------------------: | ------: |
| generated 100 files x 80 lines   |   100 |   8100 |       313 |        217 |       21.5 |           0.215 |               2.660 |     640 |
| generated 1000 files x 80 lines  |  1000 |  81000 |      2653 |       1763 |      198.2 |           0.198 |               2.447 |    6400 |
| generated 1000 files x 400 lines |  1000 | 401000 |      9573 |       7088 |      456.4 |           0.456 |               1.138 |   33200 |

The reports are expected: the generated interfaces are wider than `max-interface-members` allows, the
400-line files hold classes over the `class-size` budget, and the generated method bodies are full of
unnamed numbers, which `no-magic-numbers` reports (most of the reports since it was added).

## Time per rule (ms)

| Case                             | class-size | class-cohesion | constructor-dependencies | no-type-switch | no-unsupported-override | consistent-override-signature | max-interface-members | no-empty-implementation | depend-on-abstractions | no-magic-numbers | no-magic-strings |
| -------------------------------- | ---------: | -------------: | -----------------------: | -------------: | ----------------------: | ----------------------------: | --------------------: | ----------------------: | ---------------------: | ---------------: | ---------------: |
| generated 100 files x 80 lines   |       4.91 |           7.25 |                     0.74 |           0.73 |                    0.79 |                          0.63 |                  1.63 |                    0.93 |                   2.24 |             2.43 |             0.68 |
| generated 1000 files x 80 lines  |      48.58 |          44.18 |                     7.33 |           6.20 |                    7.76 |                          5.87 |                 12.64 |                    6.97 |                  22.87 |            19.06 |             6.56 |
| generated 1000 files x 400 lines |     102.69 |         207.88 |                     7.13 |           5.84 |                    7.72 |                          5.53 |                 19.48 |                   10.61 |                  24.67 |            40.64 |             8.22 |

`class-size` and `class-cohesion` walk every class body; cohesion also walks every method body once, so it
grows with file length. `no-magic-numbers` visits every numeric literal and climbs to its binding, so it also
grows with file length; it stays well under the other two per line. All stay well inside the budget.
