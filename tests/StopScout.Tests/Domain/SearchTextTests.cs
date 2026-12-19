using StopScout.Domain.Formatting;

namespace StopScout.Tests.Domain;

public sealed class SearchTextTests
{
    [Theory]
    [InlineData("Wyspiańskiego", "wyspianskiego")]
    [InlineData("  Łostowice Świętokrzyska ", "lostowice swietokrzyska")]
    [InlineData("Żabi Kruk", "zabi kruk")]
    [InlineData(null, "")]
    public void Normalize_DropsCaseAndPolishDiacritics(string? value, string expected)
    {
        Assert.Equal(expected, SearchText.Normalize(value));
    }
}
