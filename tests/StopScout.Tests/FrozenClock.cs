using StopScout.Application.Abstractions;

namespace StopScout.Tests;

internal sealed class FrozenClock(DateTimeOffset now) : IClock
{
    public DateTimeOffset UtcNow { get; set; } = now;
}
