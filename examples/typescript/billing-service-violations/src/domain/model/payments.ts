export class Payment {
  readonly amount: number;

  constructor(amount: number) {
    this.amount = amount;
  }
}

export class Card extends Payment {}
export class BankTransfer extends Payment {}
export class Cash extends Payment {}
