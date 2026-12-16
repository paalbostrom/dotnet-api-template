namespace ApiTemplate.Features.Health.Domain;

public sealed record ServiceStatus
{
    public const string Up = "up";
    public const string UnknownVersion = "unknown";

    public ServiceStatus(string version)
    {
        Version = string.IsNullOrEmpty(version) ? UnknownVersion : version;
    }

    public string State { get; } = Up;

    public string Version { get; }
}
