// expect: SOL008
// Cash cannot be refunded online, so IRefundablePayment is the wrong interface for it.
using Billing.Domain.Interfaces;

namespace Billing.Infrastructure.Payments;

public sealed class CashPayment : IRefundablePayment
{
    public decimal Charge(decimal amount) => amount;

    public void Refund(string paymentId) { }
}
