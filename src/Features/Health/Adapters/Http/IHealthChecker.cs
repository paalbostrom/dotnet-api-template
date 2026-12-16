using ApiTemplate.Features.Health.Domain;

namespace ApiTemplate.Features.Health.Adapters.Http;

public interface IHealthChecker
{
    Task<ServiceStatus> CheckAsync(CancellationToken cancellationToken);
}
