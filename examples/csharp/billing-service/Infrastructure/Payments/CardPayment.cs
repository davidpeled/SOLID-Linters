using Billing.Domain.Interfaces;
using Billing.Domain.Model;

namespace Billing.Infrastructure.Payments;

public sealed class CardPayment(decimal feeRate) : IPaymentMethod
{
    public string Name => "card";

    public Receipt Charge(Money amount, string reference) =>
        new($"card-{reference}", amount.Add(amount.Times(feeRate)), Name);
}
