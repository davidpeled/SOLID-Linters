using System;

namespace Billing.Domain.Errors;

public sealed class InvoiceAlreadyPaidException(string invoiceId) : Exception($"Invoice {invoiceId} is already paid.")
{
    public string Code => "INVOICE_ALREADY_PAID";
}

public sealed class InvoiceNotFoundException(string invoiceId) : Exception($"Invoice {invoiceId} does not exist.")
{
    public string Code => "INVOICE_NOT_FOUND";
}
