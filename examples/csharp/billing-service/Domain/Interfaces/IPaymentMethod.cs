using Billing.Domain.Model;

namespace Billing.Domain.Interfaces;

public sealed record Receipt(string Reference, Money Amount, string Method);

/// <summary>
/// Port: one way to pay. Each method is its own class, so adding one never edits the billing service
/// (open-closed), and every method can stand in for any other (Liskov).
/// </summary>
public interface IPaymentMethod
{
    string Name { get; }

    Receipt Charge(Money amount, string reference);
}
