using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;
using StopScout.Domain.Rules;

namespace StopScout.Application.UseCases;

public sealed class RegisterUserUseCase
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterUserUseCase(IUserRepository users, IPasswordHasher passwordHasher)
    {
        _users = users;
        _passwordHasher = passwordHasher;
    }

    /// <exception cref="AccountException">The username or the password was refused.</exception>
    /// <exception cref="StorageException">The database failed.</exception>
    public async Task<User> ExecuteAsync(string username, string password)
    {
        username = username.Trim();
        Validate(username, password);

        // Hashing is slow on purpose, so it must not block the UI thread.
        var hash = await Task.Run(() => _passwordHasher.Hash(password));
        var user = new User { Username = username, PasswordHash = hash };

        return await _users.TryAddAsync(user) ? user : throw new AccountException(AccountError.UsernameTaken);
    }

    private static void Validate(string username, string password)
    {
        if (!CredentialRules.IsValidUsername(username))
        {
            throw new AccountException(AccountError.InvalidUsername);
        }

        if (CredentialRules.IsPasswordTooShort(password))
        {
            throw new AccountException(AccountError.PasswordTooShort);
        }

        if (CredentialRules.IsPasswordTooLong(password))
        {
            throw new AccountException(AccountError.PasswordTooLong);
        }
    }
}
