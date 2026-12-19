using StopScout.Infrastructure.Security;

namespace StopScout.Tests.Infrastructure;

public sealed class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher _hasher = new();

    [Fact]
    public void Hash_IsSaltedAndVerifiable()
    {
        var first = _hasher.Hash("zażółć gęślą");
        var second = _hasher.Hash("zażółć gęślą");

        Assert.StartsWith("$2", first, StringComparison.Ordinal);
        Assert.NotEqual(first, second);
        Assert.True(_hasher.Verify("zażółć gęślą", first));
        Assert.False(_hasher.Verify("zazolc gesla", first));
    }
}
