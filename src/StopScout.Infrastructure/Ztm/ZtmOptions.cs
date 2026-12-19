namespace StopScout.Infrastructure.Ztm;

public sealed class ZtmOptions
{
    /// <summary>Where the stop list and the fleet are kept between launches.</summary>
    public required string CacheDirectory { get; init; }

    /// <summary>CKAN API token. The datasets in use are public, so it is optional.</summary>
    public string? CkanApiToken { get; init; }

    /// <summary>ZTM republishes its registers once a night.</summary>
    public TimeSpan CacheLifetime { get; init; } = TimeSpan.FromHours(24);
}
