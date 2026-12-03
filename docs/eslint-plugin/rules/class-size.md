# solid-principles/class-size

`SOL001` · SRP · warn in `recommended`. Keep classes under a line and method budget.
Why, and what the limits mean: [docs/rules/class-size.md](../../rules/class-size.md).

## Rule details

Checks class declarations and class expressions. Lines run from `class` to the closing brace. Methods are
the class's own methods and fields that hold a function (`handle = () => {}`); constructors, `get`/`set`
accessors and overload signatures do not count, and overloads of one name count once.

Examples of **incorrect** code (with `{ maxMethods: 3 }`):

```ts
export class StatementService {
  header() {}
  line() {}
  total() {}
  render() {}
}
```

Examples of **correct** code:

```ts
export class StatementWriter {
  header() {}
  line() {}
  total() {}
}

export class StatementRenderer {
  render(writer: StatementWriter) {}
}
```

## Options

```js
"solid-principles/class-size": ["warn", { maxLines: 300, maxMethods: 20 }]
```

Or, for every plugin at once, in `solid.config.json`:
`{ "rules": { "class-size": { "max_lines": 300, "max_methods": 20 } } }`.
