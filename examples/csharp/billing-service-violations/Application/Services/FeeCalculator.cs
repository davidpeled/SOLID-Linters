// expect: SOL004
// Every new payment method means another branch here. Give each method a Fee() instead.
using System;
using Billing.Domain.Model;

namespace Billing.Application.Services;

public static class FeeCalculator
{
    public static decimal FeeFor(Payment payment) => payment switch
    {
        Card card => card.Amount * 0.015m,
        BankTransfer => 0.50m,
        Cash => 0m,
        _ => throw new ArgumentOutOfRangeException(nameof(payment)),
    };
}
