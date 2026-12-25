# eslint-plugin-solid-principles

## 0.2.2

### Patch Changes

- fae49f0: Raise the `@typescript-eslint/utils` dependency to `^8.76.0`.

## 0.2.1

### Patch Changes

- ac98da6: Raise the `@typescript-eslint/utils` dependency to `^8.75.0`.

## 0.2.0

### Minor Changes

- 14c1447: Two new rules, in `recommended` as warnings: `no-magic-numbers` (`SOL010`) reports numbers that are not named (a module-level or `UPPER_CASE` constant, a `readonly` property, an enum member, a default value or the whole initializer of a variable or property), with an `ignoredNumbers` option (default `["-1", "0", "1"]`); `no-magic-strings` (`SOL011`) reports string literals compared with `===`, `!==`, `==` or `!=`, or used as a `case` label, with an `ignoredStrings` option.

## 0.1.0

### Minor Changes

- First release: nine rules for the SOLID principles, with the codes shared with the Python and C# plugins (`SOL001` to `SOL009`): `class-size`, `class-cohesion`, `constructor-dependencies`, `no-type-switch`, `no-unsupported-override`, `consistent-override-signature`, `max-interface-members`, `no-empty-implementation` and `depend-on-abstractions`, all in the `recommended` config.
- Thresholds, severities and layer folders can be shared with the other plugins through `solid.config.json`; `settings.solid` and rule options override it.
