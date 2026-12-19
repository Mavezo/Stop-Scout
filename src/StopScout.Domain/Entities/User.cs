namespace StopScout.Domain.Entities;

public sealed class User
{
    public string Id { get; init; } = Guid.NewGuid().ToString();

    public required string Username { get; init; }

    public required string PasswordHash { get; init; }
}
