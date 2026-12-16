namespace ApiTemplate.Architecture.Tests;

public class DependencyRuleTests
{
    [Theory]
    [InlineData("Features.A.Domain", "Features.A.Domain", true)]
    [InlineData("Features.A.Domain", "Features.A.UseCases", false)]
    [InlineData("Features.A.Domain", "Platform", false)]
    [InlineData("Features.A.UseCases", "Features.A.Domain", true)]
    [InlineData("Features.A.UseCases", "Features.A.Adapters.Http", false)]
    [InlineData("Features.A.UseCases", "Features.A", false)]
    [InlineData("Features.A.UseCases", "Platform", false)]
    [InlineData("Features.A.Adapters.Http", "Features.A.UseCases", true)]
    [InlineData("Features.A.Adapters.Http", "Platform", true)]
    [InlineData("Features.A", "Features.A.Adapters.Http", true)]
    [InlineData("Features.A.UseCases", "Features.B.UseCases", false)]
    [InlineData("Features.A", "Features.B", false)]
    [InlineData("Features.A.Misc", "Features.A.Domain", false)]
    [InlineData("Platform", "Features.A", false)]
    [InlineData("Platform.Http", "Platform", true)]
    [InlineData("Api", "Features.A", true)]
    [InlineData("Features.A", "Api", false)]
    public void Rule_between_own_namespaces(string from, string to, bool allowed)
    {
        Assert.Equal(allowed, DependencyRule.Allows($"ApiTemplate.{from}", $"ApiTemplate.{to}"));
    }

    [Theory]
    [InlineData("Features.A.Domain", "Microsoft.AspNetCore.Http", false)]
    [InlineData("Features.A.UseCases", "Microsoft.Extensions.Configuration", false)]
    [InlineData("Features.A.UseCases", "System.Threading", true)]
    [InlineData("Features.A.Adapters.Http", "Microsoft.AspNetCore.Http", true)]
    public void Rule_for_external_namespaces(string from, string to, bool allowed)
    {
        Assert.Equal(allowed, DependencyRule.Allows($"ApiTemplate.{from}", to));
    }
}
