using System.Collections.Generic;

namespace Billing.Infrastructure.Persistence;

public sealed class PostgresInvoiceTable
{
    private const long SampleCents = 36_000;

    public IReadOnlyList<(string Id, long Cents)> Rows() => [("inv-1", SampleCents)];
}
