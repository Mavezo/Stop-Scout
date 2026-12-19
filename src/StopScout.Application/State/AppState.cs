using System.Collections.Immutable;

namespace StopScout.Application.State;

/// <summary>Immutable snapshot of what every screen shares. Replaced as a whole on each change.</summary>
public sealed record AppState(Account? Account, ImmutableHashSet<int> FavoriteStopIds)
{
    public static readonly AppState SignedOut = new(null, []);

    public bool IsSignedIn => Account is not null;
}

/// <summary>The signed-in user without the password hash, which no screen needs.</summary>
public sealed record Account(string Id, string Username);
