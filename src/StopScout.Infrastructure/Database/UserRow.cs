using SQLite;

namespace StopScout.Infrastructure.Database;

[Table("users")]
internal sealed class UserRow
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;

    [NotNull]
    public string Username { get; set; } = string.Empty;

    /// <summary>Upper-cased name. SQLite's own NOCASE does not cover Polish letters.</summary>
    [NotNull, Unique]
    public string UsernameKey { get; set; } = string.Empty;

    [NotNull]
    public string PasswordHash { get; set; } = string.Empty;
}
