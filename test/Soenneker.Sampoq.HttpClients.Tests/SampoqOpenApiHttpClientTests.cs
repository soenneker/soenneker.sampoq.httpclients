using System.Linq;
using System.Threading.Tasks;
using Soenneker.Sampoq.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Sampoq.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class SampoqOpenApiHttpClientTests : HostedUnitTest
{
    private readonly ISampoqOpenApiHttpClient _httpclient;

    public SampoqOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<ISampoqOpenApiHttpClient>(true);
    }

    [Test]
    public async Task ConfiguresAndCachesClient()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://api.sampoq.com/");
        await Assert.That(client.DefaultRequestHeaders.GetValues("Authorization").Single()).IsEqualTo("Bearer unit-test-key");
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }
}
