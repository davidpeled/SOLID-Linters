// expect: SOL009
// The application layer names a concrete database adapter. Depend on a port it owns instead.
using System.Linq;
using Billing.Infrastructure.Persistence;

namespace Billing.Application.Services;

public sealed class InvoiceExporter(PostgresInvoiceTable table)
{
    public string Export() => string.Join("\n", table.Rows().Select(row => $"{row.Id},{row.Cents}"));
}
