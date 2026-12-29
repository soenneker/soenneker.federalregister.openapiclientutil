using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.FederalRegister.HttpClients.Abstract;
using Soenneker.FederalRegister.OpenApiClientUtil.Abstract;
using Soenneker.FederalRegister.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.FederalRegister.OpenApiClientUtil;

public sealed class FederalRegisterOpenApiClientUtil : IFederalRegisterOpenApiClientUtil
{
    private readonly AsyncSingleton<FederalRegisterOpenApiClient> _client;

    public FederalRegisterOpenApiClientUtil(IFederalRegisterOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<FederalRegisterOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new FederalRegisterOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<FederalRegisterOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
