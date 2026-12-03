# SOL008 no-empty-implementation

**Principle:** Interface Segregation (ISP). **Default severity:** error.

A class does not implement an interface member with an empty body, or with nothing but a "not implemented"
or "not supported" error.

## Why

An implementation that has nothing to do for a member is the symptom of a fat interface seen from the
implementing side: the class was forced to accept a contract wider than its role.

```text
class SimplePrinter implements IMultiFunctionDevice {
  print(doc) { ... }
  scan() {}                          <- forced to "implement" scanning
  fax()  { throw "not supported" }   <- and faxing
}
```

Split the interface (`IPrinter`, `IScanner`, `IFax`) and implement only the roles the class plays.

## What counts

- **Empty:** a member body with no statements. In TypeScript and C#, a comment inside the body marks the
  emptiness as deliberate (a null object, an optional hook) and is not reported. Python's syntax tree has no
  comments: use `# noqa: SOL008` there.
- **Throwing:** a body that only throws, matched by the same `exceptions` and `messages` options as
  [no-unsupported-override](no-unsupported-override.md). When the class also has a base class, a throwing
  override is left to that rule, so one problem is never reported twice.

What counts as "implementing an interface" differs by plugin: TypeScript checks classes with an
`implements` clause; C# uses the compiler's own answer (the member implements an interface member);
Python cannot tell an interface from a base class, so it checks methods of concrete classes that have
bases, and reports only empty bodies (`pass`, `...` or a docstring): Python's throwing methods are left to
SOL005.

## Options

Same as [no-unsupported-override](no-unsupported-override.md): `exceptions` and `messages`.

## Plugins

[ESLint](../eslint-plugin/rules/no-empty-implementation.md) ·
[Python](../python-plugin/rules/no-empty-implementation.md) ·
[C#](../csharp-analyzers/rules/no-empty-implementation.md)
