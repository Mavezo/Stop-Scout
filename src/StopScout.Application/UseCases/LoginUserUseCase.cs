using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;

namespace StopScout.Application.UseCases;

public sealed class LoginUserUseCase
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;

    public LoginUserUseCase(IUserRepository users, IPasswordHasher passwordHasher)
    {
        _users = users;
        _passwordHasher = passwordHasher;
    }

    /// <exception cref="AccountException">
    /// The credentials are wrong. An unknown username is deliberately not told apart from a wrong password.
    /// </exception>
    /// <exception cref="StorageException">The database failed.</exception>
    public async Task<User> ExecuteAsync(string username, string password)
    {
        var user = await _users.FindByUsernameAsync(username.Trim());

        return user is not null && await Task.Run(() => _passwordHasher.Verify(password, user.PasswordHash))
            ? user
            : throw new AccountException(AccountError.WrongCredentials);
    }
}
