# SOL010 no-magic-numbers

`OCP` · warn. Name the numbers that carry meaning. Why:
[docs/rules/no-magic-numbers.md](../../rules/no-magic-numbers.md).

ESLint counterpart: [`solid-principles/no-magic-numbers`](../../eslint-plugin/rules/no-magic-numbers.md).

## Rule details

Reports `int`, `float` and `complex` literals (`-5` is one value; `True` and `False` are not numbers) except:

- numbers in `ignored_numbers` (by default -1, 0 and 1);
- the whole value of an assignment to a name or attribute: `retries = 3`, `self.timeout = 2.5`;
- default values of parameters, in functions and lambdas;
- anything inside a constant definition: an assignment to an `UPPER_CASE` or dunder name (enum members
  included), or one annotated `Final`;
- annotations (`Literal[3]`).

Examples of **incorrect** code:

```python
def card_fee(amount: Decimal) -> Decimal:
    return amount * Decimal("0.015") + 25

if attempts > 3:
    time.sleep(5)
```

Examples of **correct** code:

```python
CARD_FEE_RATE = Decimal("0.015")
CARD_FEE_FIXED = 25
MAX_ATTEMPTS = 3
RETRY_DELAY_SECONDS = 5

def card_fee(amount: Decimal) -> Decimal:
    return amount * CARD_FEE_RATE + CARD_FEE_FIXED

if attempts > MAX_ATTEMPTS:
    time.sleep(RETRY_DELAY_SECONDS)
```

## Options

```toml
[tool.solid.rules.no-magic-numbers]
ignored_numbers = ["-1", "0", "1"]   # strings, compared by value: "0.5" also ignores 0.50
```

Giving the option replaces the default list. A string that is not a number is reported as `SOL000`.
