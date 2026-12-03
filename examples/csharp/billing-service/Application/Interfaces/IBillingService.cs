using System.Collections.Generic;
using Billing.Domain.Interfaces;
using Billing.Domain.Model;

namespace Billing.Application.Interfaces;

/// <summary>Use-case port the presentation layer depends on.</summary>
public interface IBillingService
{
    void Issue(string id, string currency, IEnumerable<InvoiceLine> lines);

    Receipt Pay(string id, string method);
}
