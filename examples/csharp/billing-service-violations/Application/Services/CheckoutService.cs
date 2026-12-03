// expect: SOL003
// Six collaborators: checkout also prices, taxes, invoices and emails. Split it by responsibility.
namespace Billing.Application.Services;

public sealed class CheckoutService(object carts, object prices, object taxes, object payments, object invoices, object mailer)
{
    public object[] Collaborators { get; } = [carts, prices, taxes, payments, invoices, mailer];
}
