using ApiTemplate.Features.Health.Domain;

namespace ApiTemplate.Features.Health.Tests.Domain;

public class ServiceStatusTests
{
    [Fact]
    public void New_status_is_up_with_given_version()
    {
        var status = new ServiceStatus("1.2.3");

        Assert.Equal(ServiceStatus.Up, status.State);
        Assert.Equal("1.2.3", status.Version);
    }

    [Fact]
    public void New_status_without_version_reports_unknown()
    {
        var status = new ServiceStatus("");

        Assert.Equal(ServiceStatus.UnknownVersion, status.Version);
    }
}
