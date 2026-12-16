using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ApiTemplate.Api.Tests;

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("/health")]
    public async Task Every_feature_is_wired(string route)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(new Uri(route, UriKind.Relative));

        Assert.NotEqual(HttpStatusCode.NotFound, response.StatusCode);
    }
}
