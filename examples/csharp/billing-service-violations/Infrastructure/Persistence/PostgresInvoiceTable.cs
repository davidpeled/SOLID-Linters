using System.Collections.Generic;

namespace Billing.Infrastructure.Persistence;

public sealed class PostgresInvoiceTable
{
    public IReadOnlyList<(string Id, long Cents)> Rows() => [("inv-1", 36_000)];
}
