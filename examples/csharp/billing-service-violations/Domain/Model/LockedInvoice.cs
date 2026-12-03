// expect: SOL005
// Code written against Invoice calls AddLine(); a LockedInvoice breaks it.
using System;
using System.Collections.Generic;

namespace Billing.Domain.Model;

public class Invoice
{
    public List<string> Lines { get; } = [];

    public virtual void AddLine(string line) => Lines.Add(line);
}

public sealed class LockedInvoice : Invoice
{
    public override void AddLine(string line) => throw new NotSupportedException("A locked invoice cannot change.");
}
