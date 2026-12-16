using ApiTemplate.Features.Health.Adapters.Http;
using ApiTemplate.Features.Health.UseCases;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace ApiTemplate.Features.Health;

public static class HealthModule
{
    public static IServiceCollection AddHealth(this IServiceCollection services, string version) =>
        services
            .AddSingleton(new CheckHealth(version))
            .AddSingleton<IHealthChecker, HealthChecker>();

    public static void MapHealth(this IEndpointRouteBuilder routes) => HealthEndpoint.Map(routes);
}
