using System.Collections.Generic;
using System.Linq;
using Billing.Application.Interfaces;
using Billing.Domain.Errors;
using Billing.Domain.Interfaces;
using Billing.Domain.Model;

namespace Billing.Application.Services;

/// <summary>
/// Issues and collects invoices. Depends only on ports (DIP), and picks a payment method from a registry instead
/// of switching on its type (OCP).
/// </summary>
public sealed class BillingService(
    IInvoiceRepository invoices,
    IClock clock,
    IEnumerable<IPaymentMethod> methods,
    IPaymentNotifier notifier) : IBillingService
{
    private readonly IReadOnlyDictionary<string, IPaymentMethod> _methods = methods.ToDictionary(method => method.Name);

    public void Issue(string id, string currency, IEnumerable<InvoiceLine> lines)
    {
        var invoice = new Invoice(id, currency, clock.Now());
        foreach (var line in lines)
        {
            invoice.AddLine(line);
        }

        invoices.Save(invoice);
    }

    public Receipt Pay(string id, string method)
    {
        var invoice = invoices.Find(id) ?? throw new InvoiceNotFoundException(id);
        if (!_methods.TryGetValue(method, out var payment))
        {
            throw new KeyNotFoundException($"Unknown payment method \"{method}\".");
        }

        var receipt = payment.Charge(invoice.Total(), invoice.Id);
        invoice.MarkPaid();
        invoices.Save(invoice);
        notifier.PaymentReceived(invoice.Id, receipt);
        return receipt;
    }
}
