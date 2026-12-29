using System.Threading.Tasks;
using Soenneker.FederalRegister.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.FederalRegister.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FederalRegisterOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IFederalRegisterOpenApiClientUtil _openapiclientutil;

    public FederalRegisterOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IFederalRegisterOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.Documents.ByDocumentNumberJson["2026-12345"].ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/documents/2026-12345.json");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
