---
"eslint-plugin-solid-principles": minor
---

Two new rules, in `recommended` as warnings: `no-magic-numbers` (`SOL010`) reports numbers that are not named (a module-level or `UPPER_CASE` constant, a `readonly` property, an enum member, a default value or the whole initializer of a variable or property), with an `ignoredNumbers` option (default `["-1", "0", "1"]`); `no-magic-strings` (`SOL011`) reports string literals compared with `===`, `!==`, `==` or `!=`, or used as a `case` label, with an `ignoredStrings` option.
