namespace StopScout.Infrastructure.Ztm;

/// <summary>Signs requests to CKAN, and only to CKAN, when a token is configured.</summary>
public sealed class CkanAuthorizationHandler : DelegatingHandler
{
    private readonly ZtmOptions _options;

    public CkanAuthorizationHandler(ZtmOptions options)
    {
        _options = options;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(_options.CkanApiToken)
            && request.RequestUri is { Scheme: "https", Host: ZtmEndpoints.CkanHost })
        {
            // CKAN expects the bare token, without a scheme such as "Bearer".
            request.Headers.TryAddWithoutValidation("Authorization", _options.CkanApiToken);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
