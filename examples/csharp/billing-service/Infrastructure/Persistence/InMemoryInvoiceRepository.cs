using System.Collections.Generic;
using Billing.Domain.Interfaces;
using Billing.Domain.Model;

namespace Billing.Infrastructure.Persistence;

public sealed class InMemoryInvoiceRepository : IInvoiceRepository
{
    private readonly Dictionary<string, Invoice> _invoices = [];

    public Invoice? Find(string id) => _invoices.GetValueOrDefault(id);

    public void Save(Invoice invoice) => _invoices[invoice.Id] = invoice;
}
