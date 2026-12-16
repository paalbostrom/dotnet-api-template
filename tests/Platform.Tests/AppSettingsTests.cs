using Microsoft.Extensions.Configuration;

namespace ApiTemplate.Platform.Tests;

public class AppSettingsTests
{
    [Fact]
    public void Load_uses_defaults_when_configuration_is_empty()
    {
        var settings = AppSettings.Load(new ConfigurationBuilder().Build());

        Assert.Equal(new AppSettings("dev"), settings);
    }

    [Fact]
    public void Load_reads_values_from_configuration()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["API_VERSION"] = "1.2.3" })
            .Build();

        var settings = AppSettings.Load(configuration);

        Assert.Equal(new AppSettings("1.2.3"), settings);
    }
}
