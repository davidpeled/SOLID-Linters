using System;

namespace Billing.Domain.Interfaces;

/// <summary>Port: the current time, so the domain never reads the system clock itself.</summary>
public interface IClock
{
    DateTimeOffset Now();
}
