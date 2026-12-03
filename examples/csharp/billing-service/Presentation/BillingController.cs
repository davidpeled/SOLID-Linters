using System.Collections.Generic;
using System.Linq;
using Billing.Application.Interfaces;
using Billing.Domain.Model;

namespace Billing.Presentation;

public sealed record LineRequest(string Description, int Quantity, long UnitPriceCents);

public sealed record IssueRequest(string Id, string Currency, IReadOnlyList<LineRequest> Lines);

/// <summary>Translates requests into use-case calls. Depends on the use-case port, not the service class.</summary>
public sealed class BillingController(IBillingService billing)
{
    public int Issue(IssueRequest request)
    {
        billing.Issue(
            request.Id,
            request.Currency,
            request.Lines.Select(line => new InvoiceLine(line.Description, line.Quantity, new Money(line.UnitPriceCents, request.Currency))));
        return 201;
    }

    public (int Status, string Body) Pay(string id, string method)
    {
        var receipt = billing.Pay(id, method);
        return (200, $"{receipt.Reference} {receipt.Amount.Format()}");
    }
}
