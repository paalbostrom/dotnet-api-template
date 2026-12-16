using Microsoft.CodeAnalysis.CSharp;

namespace ApiTemplate.Architecture.Tests;

public class SourceRuleTests
{
    private const string Other = "namespace ApiTemplate.Features.B.Domain { public class Thing { public const string Name = \"b\"; } }";

    [Theory]
    [InlineData("public class Order : ApiTemplate.Features.B.Domain.Thing;")]
    [InlineData("public class Order { public string Id { get; } = ApiTemplate.Features.B.Domain.Thing.Name; }")]
    [InlineData("public class Order { public object Make() => new ApiTemplate.Features.B.Domain.Thing(); }")]
    [InlineData("public record Order(ApiTemplate.Features.B.Domain.Thing Thing);")]
    public void Use_of_another_feature_is_reported(string declaration)
    {
        var violations = Violations($"namespace ApiTemplate.Features.A.Domain;\n\n{declaration}");

        Assert.Contains(violations, violation => violation.Contains("Features.B.Domain.Thing", StringComparison.Ordinal));
    }

    [Fact]
    public void Use_of_own_layer_is_not_reported()
    {
        var violations = Violations("namespace ApiTemplate.Features.B.Domain;\n\npublic class Order : Thing;");

        Assert.Empty(violations);
    }

    private static IEnumerable<string> Violations(string source)
    {
        var compilation = Repository.Compile()
            .RemoveAllSyntaxTrees()
            .AddSyntaxTrees(
                CSharpSyntaxTree.ParseText(Other, path: Path.Combine(Repository.Root, "src", "Other.cs")),
                CSharpSyntaxTree.ParseText(source, path: Path.Combine(Repository.Root, "src", "Order.cs")));

        return SourceRule.Violations(compilation);
    }
}
