using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;

namespace ApiTemplate.Features.Health.Tests;

public class HealthModuleTests
{
    [Fact]
    public async Task Module_exposes_health_endpoint()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddHealth("1.2.3");
        await using var app = builder.Build();
        app.MapHealth();
        await app.StartAsync();

        using var response = await app.GetTestClient().GetAsync(new Uri("/health", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
