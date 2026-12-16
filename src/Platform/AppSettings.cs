using Microsoft.Extensions.Configuration;

namespace ApiTemplate.Platform;

public sealed record AppSettings(string Version)
{
    public static AppSettings Load(IConfiguration configuration)
    {
        var version = configuration["API_VERSION"];
        return new AppSettings(string.IsNullOrEmpty(version) ? "dev" : version);
    }
}
