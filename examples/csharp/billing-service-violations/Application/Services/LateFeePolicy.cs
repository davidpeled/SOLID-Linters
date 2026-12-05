// expect: SOL010
// What is 14, 0.02 or 50? A change of policy means finding every copy. Name them once, or read them from settings.
using System;

namespace Billing.Application.Services;

public static class LateFeePolicy
{
    public static decimal LateFee(decimal amount, int daysLate) =>
        daysLate <= 14 ? 0m : Math.Min(amount * 0.02m * (daysLate / 30), 50m);
}
