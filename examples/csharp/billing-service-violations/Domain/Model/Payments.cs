namespace Billing.Domain.Model;

public abstract class Payment(decimal amount)
{
    public decimal Amount { get; } = amount;
}

public sealed class Card(decimal amount) : Payment(amount);

public sealed class BankTransfer(decimal amount) : Payment(amount);

public sealed class Cash(decimal amount) : Payment(amount);
