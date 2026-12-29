using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Sampoq.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Sampoq.
/// </summary>
public interface ISampoqOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Sampoq client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
