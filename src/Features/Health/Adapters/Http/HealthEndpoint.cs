using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ApiTemplate.Features.Health.Adapters.Http;

public static class HealthEndpoint
{
    public static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/health", GetHealthAsync);

    private static async Task<IResult> GetHealthAsync(IHealthChecker checker, CancellationToken cancellationToken)
    {
        try
        {
            var status = await checker.CheckAsync(cancellationToken);
            return Results.Ok(new HealthResponse(status.State, status.Version));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }

    private sealed record HealthResponse(string Status, string Version);
}
