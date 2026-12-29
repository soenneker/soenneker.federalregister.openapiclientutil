using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.FederalRegister.HttpClients.Registrars;
using Soenneker.FederalRegister.OpenApiClientUtil.Abstract;

namespace Soenneker.FederalRegister.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class FederalRegisterOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="FederalRegisterOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddFederalRegisterOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddFederalRegisterOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IFederalRegisterOpenApiClientUtil, FederalRegisterOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="FederalRegisterOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddFederalRegisterOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddFederalRegisterOpenApiHttpClientAsSingleton()
                .TryAddScoped<IFederalRegisterOpenApiClientUtil, FederalRegisterOpenApiClientUtil>();

        return services;
    }
}
