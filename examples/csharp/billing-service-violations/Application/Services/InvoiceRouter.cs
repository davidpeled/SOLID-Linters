// expect: SOL011
// "card", "bank" and "paid" are spelled out wherever they are tested; a typo compiles. Name them in one place.
namespace Billing.Application.Services;

public static class InvoiceRouter
{
    public static string QueueFor(string method, string status)
    {
        if (status == "paid")
        {
            return "archive";
        }

        return method switch
        {
            "card" => "card-settlement",
            "bank" => "bank-settlement",
            _ => "manual-review",
        };
    }
}
