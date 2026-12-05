// expect: SOL004
// Every new payment method means another branch here. Give each method a Fee() instead.
using System;
using Billing.Domain.Model;

namespace Billing.Application.Services;

public static class FeeCalculator
{
    private const decimal CardFeeRate = 0.015m;
    private const decimal BankTransferFee = 0.50m;

    public static decimal FeeFor(Payment payment) => payment switch
    {
        Card card => card.Amount * CardFeeRate,
        BankTransfer => BankTransferFee,
        Cash => 0m,
        _ => throw new ArgumentOutOfRangeException(nameof(payment)),
    };
}
