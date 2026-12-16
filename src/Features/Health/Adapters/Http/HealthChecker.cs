using ApiTemplate.Features.Health.Domain;
using ApiTemplate.Features.Health.UseCases;

namespace ApiTemplate.Features.Health.Adapters.Http;

public sealed class HealthChecker(CheckHealth checkHealth) : IHealthChecker
{
    public Task<ServiceStatus> CheckAsync(CancellationToken cancellationToken) =>
        checkHealth.ExecuteAsync(cancellationToken);
}
