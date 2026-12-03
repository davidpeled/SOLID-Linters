using Billing.Domain.Interfaces;
using Billing.Domain.Model;

namespace Billing.Infrastructure.Payments;

public sealed class BankTransferPayment(string iban) : IPaymentMethod
{
    public string Name => "bank-transfer";

    public Receipt Charge(Money amount, string reference) =>
        new($"{iban[^4..]}-{reference}", amount, Name);
}
