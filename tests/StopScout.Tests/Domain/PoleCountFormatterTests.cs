using StopScout.Domain.Formatting;

namespace StopScout.Tests.Domain;

public sealed class PoleCountFormatterTests
{
    [Theory]
    [InlineData(1, "1 słupek")]
    [InlineData(2, "2 słupki")]
    [InlineData(4, "4 słupki")]
    [InlineData(5, "5 słupków")]
    [InlineData(12, "12 słupków")]
    [InlineData(22, "22 słupki")]
    public void Format_UsesPolishPlural(int count, string expected)
    {
        Assert.Equal(expected, PoleCountFormatter.Format(count));
    }
}
