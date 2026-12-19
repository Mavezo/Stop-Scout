using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using StopScout.Application;
using StopScout.Application.Abstractions;

namespace StopScout.Infrastructure.Ztm;

/// <summary>
/// Slowly changing ZTM data, served from memory, then from disk, then from the server.
/// An outdated copy is still returned when the server is unreachable.
/// </summary>
internal sealed class CachedZtmResource<TDto, TModel> : IDisposable
    where TDto : class
    where TModel : class
{
    private readonly ZtmApiClient _api;
    private readonly IClock _clock;
    private readonly TimeSpan _lifetime;
    private readonly Uri _uri;
    private readonly string _cacheFile;
    private readonly JsonTypeInfo<TDto> _typeInfo;
    private readonly Func<TDto?, TModel?> _map;
    private readonly SemaphoreSlim _gate = new(1, 1);

    private Snapshot? _snapshot;

    /// <param name="map">Returns <c>null</c> when the response holds nothing usable.</param>
    public CachedZtmResource(
        ZtmApiClient api,
        IClock clock,
        ZtmOptions options,
        Uri uri,
        string cacheFileName,
        JsonTypeInfo<TDto> typeInfo,
        Func<TDto?, TModel?> map)
    {
        _api = api;
        _clock = clock;
        _lifetime = options.CacheLifetime;
        _uri = uri;
        _cacheFile = Path.Combine(options.CacheDirectory, cacheFileName);
        _typeInfo = typeInfo;
        _map = map;
    }

    public async Task<TModel> GetAsync(bool forceRefresh, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            _snapshot ??= await ReadCacheAsync(cancellationToken);
            if (!forceRefresh && _snapshot is { } cached && _clock.UtcNow - cached.FetchedAt < _lifetime)
            {
                return cached.Model;
            }

            try
            {
                _snapshot = await DownloadAsync(cancellationToken);
            }
            catch (DataSourceException) when (_snapshot is not null && !forceRefresh)
            {
                // This data rarely changes: yesterday's copy beats an error.
            }

            return _snapshot!.Model;
        }
        finally
        {
            _gate.Release();
        }
    }

    public void Dispose() => _gate.Dispose();

    private async Task<Snapshot> DownloadAsync(CancellationToken cancellationToken)
    {
        var response = await _api.GetAsync(_uri, _typeInfo, cancellationToken);
        var model = _map(response)
            ?? throw new DataSourceException(DataSourceError.InvalidResponse, $"{_uri} holds no usable data.");

        await WriteCacheAsync(response!, cancellationToken);
        return new Snapshot(model, _clock.UtcNow);
    }

    private async Task<Snapshot?> ReadCacheAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_cacheFile))
        {
            return null;
        }

        try
        {
            await using var stream = File.OpenRead(_cacheFile);
            var model = _map(await JsonSerializer.DeserializeAsync(stream, _typeInfo, cancellationToken));
            return model is null ? null : new Snapshot(model, File.GetLastWriteTimeUtc(_cacheFile));
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            return null;
        }
    }

    private async Task WriteCacheAsync(TDto response, CancellationToken cancellationToken)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_cacheFile)!);

            // Written aside and moved, so an interrupted write never leaves half a file behind.
            var temporary = _cacheFile + ".tmp";
            await using (var stream = File.Create(temporary))
            {
                await JsonSerializer.SerializeAsync(stream, response, _typeInfo, cancellationToken);
            }

            File.Move(temporary, _cacheFile, overwrite: true);
            File.SetLastWriteTimeUtc(_cacheFile, _clock.UtcNow.UtcDateTime);
        }
        catch (IOException)
        {
            // The cache is an optimisation; a full disk must not hide data that was just downloaded.
        }
    }

    private sealed record Snapshot(TModel Model, DateTimeOffset FetchedAt);
}
