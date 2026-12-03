using System;
using Billing.Domain.Interfaces;

namespace Billing.Infrastructure.System;

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now() => DateTimeOffset.UtcNow;
}
