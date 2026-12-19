using StopScout.Application.Abstractions;

namespace StopScout.Maui.Services;

/// <summary>Keeps the id of the signed-in user in the platform's encrypted storage.</summary>
public sealed class SecureSessionStorage : ISessionStorage
{
    private const string UserIdKey = "session.user_id";

    public async Task<string?> GetUserIdAsync()
    {
        try
        {
            return await SecureStorage.Default.GetAsync(UserIdKey);
        }
        catch (Exception)
        {
            // Each platform throws its own types, e.g. when a backup was restored without its key.
            // An unreadable session only means signing in again.
            Clear();
            return null;
        }
    }

    public async Task SaveUserIdAsync(string userId)
    {
        try
        {
            await SecureStorage.Default.SetAsync(UserIdKey, userId);
        }
        catch (Exception)
        {
            // The user stays signed in until the app is closed.
        }
    }

    public void Clear() => SecureStorage.Default.Remove(UserIdKey);
}
