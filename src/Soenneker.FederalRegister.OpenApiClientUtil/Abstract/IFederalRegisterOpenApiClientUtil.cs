using Soenneker.FederalRegister.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.FederalRegister.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IFederalRegisterOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached FederalRegister client.</summary>
    ValueTask<FederalRegisterOpenApiClient> Get(CancellationToken cancellationToken = default);
}
