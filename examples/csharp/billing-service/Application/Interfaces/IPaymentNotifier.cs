using Billing.Domain.Interfaces;

namespace Billing.Application.Interfaces;

/// <summary>Port: tells someone an invoice was paid. A role interface with one member (ISP).</summary>
public interface IPaymentNotifier
{
    void PaymentReceived(string invoiceId, Receipt receipt);
}
