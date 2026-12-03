# SOL005 no-unsupported-override

`LSP` · warn. An override does not just throw "not supported". Why: [docs/rules/no-unsupported-override.md](../../rules/no-unsupported-override.md).

ESLint counterpart: [`solid-principles/no-unsupported-override`](../../eslint-plugin/rules/no-unsupported-override.md). Python counterpart:
[SOL005](../../python-plugin/rules/no-unsupported-override.md).

## Rule details

A method, property or indexer marked `override` whose whole body is one `throw` (statement or `=> throw`) is
reported when the thrown type's name is in `exceptions`, or its first argument is a string literal (or the text
of an interpolated string) containing one of `messages`, ignoring case. For a property or indexer, every
accessor with a body must only throw. The message names the base type the member overrides.

A throw of a domain exception (`throw new AccountClosedException()`) and a guard that throws before doing real
work are not reported.

Examples of **incorrect** code:

```csharp
public sealed class Penguin : Bird
{
    public override void Fly() => throw new NotSupportedException("Penguins cannot fly.");
}
```

Examples of **correct** code:

```csharp
public abstract class Bird { public abstract void Move(); }
public sealed class Penguin : Bird { public override void Move() => Swim(); }
```

## Options

```ini
solid.rules.no-unsupported-override.exceptions = NotImplementedException, NotSupportedException, PlatformNotSupportedException
solid.rules.no-unsupported-override.messages = not implemented, not yet implemented, not supported, unsupported
```
