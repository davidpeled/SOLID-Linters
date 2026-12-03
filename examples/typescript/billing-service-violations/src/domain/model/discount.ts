// expect: solid-principles/consistent-override-signature
// Callers of Discount.apply(amount) cannot use a LoyaltyDiscount: it needs a second argument.
export class Discount {
  apply(amount: number): number {
    return amount;
  }
}

export class LoyaltyDiscount extends Discount {
  override apply(amount: number, years: number): number {
    return amount * (1 - Math.min(years, 10) / 100);
  }
}
