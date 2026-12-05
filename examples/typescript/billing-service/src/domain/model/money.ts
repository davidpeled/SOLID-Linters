const CENTS_PER_UNIT = 100;
const DECIMAL_PLACES = 2;

/** An amount in minor units (cents) of one currency. Immutable. */
export class Money {
  readonly cents: number;
  readonly currency: string;

  constructor(cents: number, currency: string) {
    if (!Number.isInteger(cents)) throw new RangeError("Money is counted in whole cents.");
    this.cents = cents;
    this.currency = currency;
  }

  add(other: Money): Money {
    this.assertSameCurrency(other);
    return new Money(this.cents + other.cents, this.currency);
  }

  times(factor: number): Money {
    return new Money(Math.round(this.cents * factor), this.currency);
  }

  format(): string {
    return `${(this.cents / CENTS_PER_UNIT).toFixed(DECIMAL_PLACES)} ${this.currency}`;
  }

  private assertSameCurrency(other: Money): void {
    if (other.currency !== this.currency)
      throw new RangeError(`Cannot add ${other.currency} to ${this.currency}.`);
  }
}
