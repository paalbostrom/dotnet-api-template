using System.Net;
using ApiTemplate.Features.Health.Adapters.Http;
using ApiTemplate.Features.Health.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace ApiTemplate.Features.Health.Tests.Adapters.Http;

public class HealthEndpointTests
{
    [Fact]
    public async Task Get_health_returns_status_and_version_as_json()
    {
        using var response = await GetAsync(new StubChecker(new ServiceStatus("1.2.3")));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("""{"status":"up","version":"1.2.3"}""", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Get_health_returns_unavailable_when_check_fails()
    {
        using var response = await GetAsync(new FailingChecker());

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    private static async Task<HttpResponseMessage> GetAsync(IHealthChecker checker)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(checker);
        await using var app = builder.Build();
        HealthEndpoint.Map(app);
        await app.StartAsync();

        return await app.GetTestClient().GetAsync(new Uri("/health", UriKind.Relative));
    }

    private sealed class StubChecker(ServiceStatus status) : IHealthChecker
    {
        public Task<ServiceStatus> CheckAsync(CancellationToken cancellationToken) => Task.FromResult(status);
    }

    private sealed class FailingChecker : IHealthChecker
    {
        public Task<ServiceStatus> CheckAsync(CancellationToken cancellationToken) =>
            throw new InvalidOperationException("boom");
    }
}
