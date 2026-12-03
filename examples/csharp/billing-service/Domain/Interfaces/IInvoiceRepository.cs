using Billing.Domain.Model;

namespace Billing.Domain.Interfaces;

/// <summary>Port: where invoices are kept. Owned by the domain, implemented in infrastructure.</summary>
public interface IInvoiceRepository
{
    Invoice? Find(string id);

    void Save(Invoice invoice);
}
