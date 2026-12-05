using System;
using System.Globalization;

namespace Billing.Domain.Model;

/// <summary>An amount in minor units (cents) of one currency. Immutable.</summary>
public readonly record struct Money(long Cents, string Currency)
{
    private const decimal CentsPerUnit = 100m;

    public Money Add(Money other)
    {
        if (other.Currency != Currency)
        {
            throw new InvalidOperationException($"Cannot add {other.Currency} to {Currency}.");
        }

        return this with { Cents = Cents + other.Cents };
    }

    public Money Times(decimal factor) => this with { Cents = (long)Math.Round(Cents * factor) };

    public string Format() => string.Create(CultureInfo.InvariantCulture, $"{Cents / CentsPerUnit:F2} {Currency}");
}
