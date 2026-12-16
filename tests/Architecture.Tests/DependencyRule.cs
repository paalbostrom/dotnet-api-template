namespace ApiTemplate.Architecture.Tests;

public static class DependencyRule
{
    private const string Root = "ApiTemplate";

    private enum Layer
    {
        Unknown,
        App,
        Platform,
        Module,
        Domain,
        UseCases,
        Adapters,
    }

    private readonly record struct Unit(Layer Layer, string Feature);

    public static bool Allows(string from, string to)
    {
        if (!IsOwn(to))
        {
            return Classify(from).Layer is not (Layer.Domain or Layer.UseCases) || !IsDeliveryOrHosting(to);
        }

        var source = Classify(from);
        var target = Classify(to);
        var sameFeature = source.Feature == target.Feature;

        return source.Layer switch
        {
            Layer.App => target.Layer is not Layer.Unknown,
            Layer.Platform => target.Layer is Layer.Platform,
            Layer.Domain => sameFeature && target.Layer is Layer.Domain,
            Layer.UseCases => sameFeature && target.Layer is Layer.Domain or Layer.UseCases,
            Layer.Module or Layer.Adapters =>
                target.Layer is Layer.Platform
                || (sameFeature && target.Layer is Layer.Domain or Layer.UseCases or Layer.Adapters or Layer.Module),
            _ => false,
        };
    }

    public static bool IsOwn(string name) => name == Root || name.StartsWith($"{Root}.", StringComparison.Ordinal);

    private static bool IsDeliveryOrHosting(string name) =>
        name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal)
        || name.StartsWith("Microsoft.Extensions", StringComparison.Ordinal);

    private static Unit Classify(string name) =>
        name.Split('.') switch
        {
            [Root] => new(Layer.App, ""),
            [Root, "Api", ..] => new(Layer.App, ""),
            [Root, "Platform", ..] => new(Layer.Platform, ""),
            [Root, "Features", var feature] => new(Layer.Module, feature),
            [Root, "Features", var feature, "Domain", ..] => new(Layer.Domain, feature),
            [Root, "Features", var feature, "UseCases", ..] => new(Layer.UseCases, feature),
            [Root, "Features", var feature, "Adapters", ..] => new(Layer.Adapters, feature),
            _ => new(Layer.Unknown, ""),
        };
}
