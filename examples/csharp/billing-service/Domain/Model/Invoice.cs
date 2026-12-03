using System;
using System.Collections.Generic;
using Billing.Domain.Errors;

namespace Billing.Domain.Model;

public sealed record InvoiceLine(string Description, int Quantity, Money UnitPrice);

public enum InvoiceStatus
{
    Open,
    Paid,
}

/// <summary>The Invoice aggregate: its lines, its total and whether it is paid.</summary>
public sealed class Invoice(string id, string currency, DateTimeOffset issuedAt)
{
    private readonly List<InvoiceLine> _lines = [];

    public string Id { get; } = id;

    public string Currency { get; } = currency;

    public DateTimeOffset IssuedAt { get; } = issuedAt;

    public InvoiceStatus Status { get; private set; } = InvoiceStatus.Open;

    public IReadOnlyList<InvoiceLine> Lines => _lines;

    public void AddLine(InvoiceLine line)
    {
        AssertOpen();
        _lines.Add(line);
    }

    public Money Total()
    {
        var total = new Money(0, Currency);
        foreach (var line in _lines)
        {
            total = total.Add(line.UnitPrice.Times(line.Quantity));
        }

        return total;
    }

    public void MarkPaid()
    {
        AssertOpen();
        Status = InvoiceStatus.Paid;
    }

    private void AssertOpen()
    {
        if (Status == InvoiceStatus.Paid)
        {
            throw new InvoiceAlreadyPaidException(Id);
        }
    }
}
