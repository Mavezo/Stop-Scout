using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Polly.Timeout;
using StopScout.Application;

namespace StopScout.Infrastructure.Ztm;

/// <summary>Reads JSON over HTTP and reports every failure as a <see cref="DataSourceException"/>.</summary>
public sealed class ZtmApiClient
{
    public const string HttpClientName = "ztm";

    private readonly IHttpClientFactory _httpClientFactory;

    public ZtmApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    /// <returns>The parsed body, or <c>null</c> when the server answers with an empty one.</returns>
    public async Task<T?> GetAsync<T>(Uri uri, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            using var client = _httpClientFactory.CreateClient(HttpClientName);
            using var response = await client.GetAsync(uri, cancellationToken);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadAsByteArrayAsync(cancellationToken);
            return body.Length == 0 ? null : JsonSerializer.Deserialize(body, typeInfo);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            throw new DataSourceException(DataSourceError.Unauthorized, $"{uri.Host} refused access.", ex);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is not null)
        {
            throw new DataSourceException(DataSourceError.ServerError, $"{uri.Host} answered {(int)ex.StatusCode}.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new DataSourceException(DataSourceError.Offline, $"{uri.Host} is unreachable.", ex);
        }
        catch (JsonException ex)
        {
            throw new DataSourceException(DataSourceError.InvalidResponse, $"{uri.Host} returned malformed JSON.", ex);
        }
        catch (Exception ex) when (ex is TimeoutRejectedException or OperationCanceledException
            && !cancellationToken.IsCancellationRequested)
        {
            throw new DataSourceException(DataSourceError.Timeout, $"{uri.Host} did not answer in time.", ex);
        }
    }
}
