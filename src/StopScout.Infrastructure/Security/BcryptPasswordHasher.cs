using StopScout.Application.Abstractions;

namespace StopScout.Infrastructure.Security;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    /// <summary>2^12 rounds. The hash stores its cost and salt, so raising this keeps old passwords valid.</summary>
    private const int WorkFactor = 12;

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string passwordHash) => BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
