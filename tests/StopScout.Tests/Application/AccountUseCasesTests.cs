using StopScout.Application;
using StopScout.Application.Abstractions;
using StopScout.Application.UseCases;
using StopScout.Tests.Infrastructure;

namespace StopScout.Tests.Application;

public sealed class AccountUseCasesTests
{
    [Fact]
    public async Task Login_AfterRegistration_ReturnsSameUser()
    {
        await using var database = new TestDatabase();
        var registered = await Register(database).ExecuteAsync("  Anna ", "tramwaj12");

        var user = await Login(database).ExecuteAsync("anna", "tramwaj12");

        Assert.Equal(registered.Id, user.Id);
        Assert.Equal("Anna", user.Username);
        Assert.NotEqual("tramwaj12", user.PasswordHash);
    }

    [Theory]
    [InlineData("anna", "Tramwaj12")]
    [InlineData("jan", "tramwaj12")]
    public async Task Login_WrongUserOrPassword_IsRefusedTheSameWay(string username, string password)
    {
        await using var database = new TestDatabase();
        await Register(database).ExecuteAsync("anna", "tramwaj12");

        var error = await Assert.ThrowsAsync<AccountException>(() => Login(database).ExecuteAsync(username, password));

        Assert.Equal(AccountError.WrongCredentials, error.Error);
    }

    [Theory]
    [InlineData("an", "tramwaj12", AccountError.InvalidUsername)]
    [InlineData("anna nowak", "tramwaj12", AccountError.InvalidUsername)]
    [InlineData("anna", "tramwaj", AccountError.PasswordTooShort)]
    [InlineData("anna", "żżżżżżżżżżżżżżżżżżżżżżżżżżżżżżżżżżżżż", AccountError.PasswordTooLong)]
    [InlineData("TAKEN", "tramwaj12", AccountError.UsernameTaken)]
    public async Task Register_RefusesBadInput(string username, string password, AccountError expected)
    {
        await using var database = new TestDatabase();
        await Register(database).ExecuteAsync("taken", "tramwaj12");

        var error = await Assert.ThrowsAsync<AccountException>(() => Register(database).ExecuteAsync(username, password));

        Assert.Equal(expected, error.Error);
    }

    private static RegisterUserUseCase Register(TestDatabase database) => new(database.Users, new FakeHasher());

    private static LoginUserUseCase Login(TestDatabase database) => new(database.Users, new FakeHasher());

    /// <summary>BCrypt is slow by design and has its own test.</summary>
    private sealed class FakeHasher : IPasswordHasher
    {
        public string Hash(string password) => $"hashed:{password}";

        public bool Verify(string password, string passwordHash) => passwordHash == Hash(password);
    }
}
