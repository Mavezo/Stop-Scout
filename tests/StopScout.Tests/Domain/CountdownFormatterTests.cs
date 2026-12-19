using StopScout.Domain.Formatting;

namespace StopScout.Tests.Domain;

public sealed class CountdownFormatterTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 18, 20, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(-1, "odjechał")]
    [InlineData(0, "<1 min")]
    [InlineData(59, "<1 min")]
    [InlineData(60, "1 min")]
    [InlineData(179, "2 min")]
    [InlineData(4500, "75 min")]
    public void Format_RoundsDown(int secondsLeft, string expected)
    {
        Assert.Equal(expected, CountdownFormatter.Format(Now.AddSeconds(secondsLeft), Now));
    }
}
