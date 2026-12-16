using ApiTemplate.Features.Health.Domain;
using ApiTemplate.Features.Health.UseCases;

namespace ApiTemplate.Features.Health.Tests.UseCases;

public class CheckHealthTests
{
    [Fact]
    public async Task Check_health_reports_up_with_configured_version()
    {
        var useCase = new CheckHealth("1.2.3");

        var status = await useCase.ExecuteAsync(CancellationToken.None);

        Assert.Equal(new ServiceStatus("1.2.3"), status);
    }
}
