using Billing.Application.Services;
using Billing.Infrastructure.Notifications;
using Billing.Infrastructure.Payments;
using Billing.Infrastructure.Persistence;
using Billing.Infrastructure.System;
using Billing.Presentation;

namespace Billing.Bootstrap;

/// <summary>The only place that knows concrete classes. Outside the layers, so it may use all of them.</summary>
public static class CompositionRoot
{
    private const decimal CardFeeRate = 0.015m;

    public static BillingController Compose() =>
        new(new BillingService(
            new InMemoryInvoiceRepository(),
            new SystemClock(),
            [new CardPayment(CardFeeRate), new BankTransferPayment("DE89370400440532013000")],
            new ConsoleNotifier()));
}
