using ApiTemplate.Features.Health.Domain;

namespace ApiTemplate.Features.Health.UseCases;

public sealed class CheckHealth(string version)
{
    public Task<ServiceStatus> ExecuteAsync(CancellationToken cancellationToken) =>
        Task.FromResult(new ServiceStatus(version));
}
