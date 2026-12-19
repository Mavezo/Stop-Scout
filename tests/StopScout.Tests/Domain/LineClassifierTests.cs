using StopScout.Domain.Rules;
using StopScout.Domain.ValueObjects;

namespace StopScout.Tests.Domain;

public sealed class LineClassifierTests
{
    [Theory]
    [InlineData("2", LineKind.Tram)]
    [InlineData("12", LineKind.Tram)]
    [InlineData("22", LineKind.Bus)]
    [InlineData("177", LineKind.Bus)]
    [InlineData("T8", LineKind.Bus)]
    [InlineData("N1", LineKind.Night)]
    [InlineData("N", LineKind.Bus)]
    [InlineData("—", LineKind.Bus)]
    public void Classify_ReturnsKindOfLine(string line, LineKind expected)
    {
        Assert.Equal(expected, LineClassifier.Classify(line));
    }
}
