# SOL002 class-cohesion

**Principle:** Single Responsibility (SRP). **Default severity:** warn.

A class's methods share its state. Groups of methods that share nothing are separate responsibilities.

## Why

Cohesion is the structural form of "one reason to change". The rule measures **LCOM4** (lack of cohesion
of methods, version 4): build a graph whose nodes are the instance methods, link two methods when they use
the same field or when one calls the other, and count the connected groups. One group means every method
works on the same state. Two groups mean the class is two classes sharing a file:

```
UserManager
  addUser, listUsers        -> users
  sendEmail, configureSmtp  -> smtpHost        (nothing links the two groups)
```

## What counts

- Instance methods and property accessors with a body. Constructors, static members and (in Python) dunder
  methods are left out: a constructor touches every field and would hide the split.
- A method "uses" a field when it reads or writes it through `this` / `self` (or an unqualified member name in
  C#). Calling another method, or reading a property implemented as a method, links the two methods.
- Methods that use no instance state at all are left out: they are helpers that could be static, which is a
  different problem.

A class is only checked when at least `min_methods` of its methods use state, so small classes are not
judged on too little evidence.

## Options

| Option           | Default | Meaning                                             |
| ---------------- | ------- | --------------------------------------------------- |
| `max_components` | 1       | Most unconnected method groups a class may have     |
| `min_methods`    | 4       | Classes with fewer stateful methods are not checked |

## Limits

The rule sees one class at a time and only direct field access. Two groups that cooperate through a third
object, or through inheritance, still count as two. That is why the rule is a warning.

## Plugins

[ESLint](../eslint-plugin/rules/class-cohesion.md) · [Python](../python-plugin/rules/class-cohesion.md) ·
[C#](../csharp-analyzers/rules/class-cohesion.md)
