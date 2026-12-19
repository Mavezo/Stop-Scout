namespace StopScout.Application.Abstractions;

/// <summary>Remembers who is signed in between launches.</summary>
public interface ISessionStorage
{
    Task<string?> GetUserIdAsync();

    Task SaveUserIdAsync(string userId);

    void Clear();
}
