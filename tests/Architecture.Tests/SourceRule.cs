using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ApiTemplate.Architecture.Tests;

public static class SourceRule
{
    public static IReadOnlyCollection<string> Violations(CSharpCompilation compilation)
    {
        var violations = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var tree in compilation.SyntaxTrees.Where(tree => tree.FilePath.Length > 0))
        {
            var model = compilation.GetSemanticModel(tree);
            foreach (var name in tree.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>())
            {
                if (name.Ancestors().Any(a => a is UsingDirectiveSyntax)
                    || model.GetSymbolInfo(name).Symbol is not { ContainingNamespace: not null } symbol
                    || symbol is INamespaceSymbol)
                {
                    continue;
                }

                var source = name.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().FirstOrDefault()?.Name.ToString()
                    ?? Repository.NamespaceFor(tree.FilePath);
                var target = symbol.ContainingNamespace.ToDisplayString();
                if (!DependencyRule.Allows(source, target))
                {
                    violations.Add($"{Repository.Relative(tree.FilePath)}: {source} uses {target}.{symbol.Name}");
                }
            }
        }

        return violations;
    }
}
