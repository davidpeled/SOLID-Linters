# Rule performance baseline (2026-12-02, 9 rules)

Node v22.23.5, 3 timed run(s) per case after one warm-up, medians. Times are totals for the whole repository.
Measured in a Linux container on generated layered repositories (`bench/generate.ts`). Re-run with
`npm run bench` and compare. CI fails above 5 ms of rule time per 1,000 lines.

| Case                             | Files |  Lines | Wall (ms) | Parse (ms) | Rules (ms) | Rules ms / file | Rules ms / 1k lines | Reports |
| -------------------------------- | ----: | -----: | --------: | ---------: | ---------: | --------------: | ------------------: | ------: |
| generated 100 files x 80 lines   |   100 |   8100 |       409 |        276 |       19.3 |           0.193 |               2.387 |      40 |
| generated 1000 files x 80 lines  |  1000 |  81000 |      3479 |       2321 |      199.3 |           0.199 |               2.461 |     400 |
| generated 1000 files x 400 lines |  1000 | 401000 |     13542 |       9842 |      603.7 |           0.604 |               1.505 |    1600 |

The reports are expected: the generated interfaces are wider than `max-interface-members` allows and the
400-line files hold classes over the `class-size` budget.

## Time per rule (ms)

| Case                             | class-size | class-cohesion | constructor-dependencies | no-type-switch | no-unsupported-override | consistent-override-signature | max-interface-members | no-empty-implementation | depend-on-abstractions |
| -------------------------------- | ---------: | -------------: | -----------------------: | -------------: | ----------------------: | ----------------------------: | --------------------: | ----------------------: | ---------------------: |
| generated 100 files x 80 lines   |       6.07 |           5.03 |                     0.82 |           0.68 |                    0.93 |                          0.56 |                  1.72 |                    0.79 |                   2.80 |
| generated 1000 files x 80 lines  |      58.48 |          57.68 |                     7.70 |           6.35 |                    7.39 |                          5.65 |                 18.19 |                    6.74 |                  31.05 |
| generated 1000 files x 400 lines |     160.80 |         307.08 |                    10.58 |           7.53 |                   11.91 |                          8.45 |                 27.90 |                   14.84 |                  40.57 |

`class-size` and `class-cohesion` walk every class body; cohesion also walks every method body once, so it
grows with file length. Both stay well inside the budget.
