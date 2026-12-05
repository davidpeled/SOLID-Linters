using Billing.Domain.Interfaces;
using Billing.Domain.Model;

namespace Billing.Infrastructure.Payments;

public sealed class BankTransferPayment(string iban) : IPaymentMethod
{
    /// <summary>How many trailing IBAN digits a receipt shows.</summary>
    private const int IbanDigitsShown = 4;

    public string Name => "bank-transfer";

    public Receipt Charge(Money amount, string reference) =>
        new($"{iban[^IbanDigitsShown..]}-{reference}", amount, Name);
}
