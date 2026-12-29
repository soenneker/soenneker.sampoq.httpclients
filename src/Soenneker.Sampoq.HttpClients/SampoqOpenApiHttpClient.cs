using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Sampoq.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.Sampoq.HttpClients;

public sealed class SampoqOpenApiHttpClient : ISampoqOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://api.sampoq.com";

    public SampoqOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(SampoqOpenApiHttpClient), (config: _config, baseUrl: _config["Sampoq:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            // The dataset manifest and exports are available without a key.
            string? apiKey = state.config["Sampoq:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                return new HttpClientOptions { BaseAddress = new Uri(state.baseUrl) };

            string authHeaderName = state.config["Sampoq:AuthHeaderName"] ?? "Authorization";
            string authHeaderValueTemplate = state.config["Sampoq:AuthHeaderValueTemplate"] ?? "Bearer {token}";
            string authHeaderValue = authHeaderValueTemplate.Replace("{token}", apiKey, StringComparison.Ordinal);

            return new HttpClientOptions
            {
                BaseAddress = new Uri(state.baseUrl),
                DefaultRequestHeaders = new Dictionary<string, string>
                {
                    {authHeaderName, authHeaderValue},
                }
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(SampoqOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(SampoqOpenApiHttpClient));
    }
}
