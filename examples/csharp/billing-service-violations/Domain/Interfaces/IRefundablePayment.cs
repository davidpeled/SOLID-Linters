namespace Billing.Domain.Interfaces;

public interface IRefundablePayment
{
    decimal Charge(decimal amount);

    void Refund(string paymentId);
}
