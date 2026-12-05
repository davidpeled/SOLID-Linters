// expect: SOL006
// Callers that hold a Discount never reach LoyaltyDiscount.Apply: `new` hides instead of overriding.
namespace Billing.Domain.Model;

public class Discount
{
    public decimal Apply(decimal amount) => amount;
}

public sealed class LoyaltyDiscount : Discount
{
    private const decimal LoyaltyRate = 0.9m;

    public new decimal Apply(decimal amount) => amount * LoyaltyRate;
}
