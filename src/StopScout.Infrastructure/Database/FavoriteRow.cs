using SQLite;

namespace StopScout.Infrastructure.Database;

[Table("favorites")]
internal sealed class FavoriteRow
{
    private const string OnePerStop = "ux_favorites_user_stop";

    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Indexed(OnePerStop, 1, Unique = true)]
    public string UserId { get; set; } = string.Empty;

    [Indexed(OnePerStop, 2, Unique = true)]
    public int StopId { get; set; }
}
