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
    private const int HttpCreated = 201;
    private const int HttpOk = 200;

    public int Issue(IssueRequest request)
    {
        billing.Issue(
            request.Id,
            request.Currency,
            request.Lines.Select(line => new InvoiceLine(line.Description, line.Quantity, new Money(line.UnitPriceCents, request.Currency))));
        return HttpCreated;
    }

    public (int Status, string Body) Pay(string id, string method)
    {
        var receipt = billing.Pay(id, method);
        return (HttpOk, $"{receipt.Reference} {receipt.Amount.Format()}");
    }
}
