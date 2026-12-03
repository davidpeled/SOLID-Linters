using System;
using Billing.Application.Interfaces;
using Billing.Domain.Interfaces;

namespace Billing.Infrastructure.Notifications;

public sealed class ConsoleNotifier : IPaymentNotifier
{
    public void PaymentReceived(string invoiceId, Receipt receipt) =>
        Console.WriteLine($"invoice {invoiceId} paid by {receipt.Method}: {receipt.Amount.Format()}");
}
