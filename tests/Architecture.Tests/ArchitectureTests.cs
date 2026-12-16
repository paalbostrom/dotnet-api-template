using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ApiTemplate.Architecture.Tests;

public class ArchitectureTests
{
    [Fact]
    public void Sources_follow_the_dependency_rule()
    {
        var compilation = Repository.Compile();
        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error);
        Assert.Empty(errors);

        Assert.Empty(SourceRule.Violations(compilation));
    }

    [Fact]
    public void Namespaces_match_folders()
    {
        var mismatches =
            from file in Repository.Files("src", "*.cs")
            from declaration in Repository.Parse(file).GetRoot().DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>()
            where declaration.Name.ToString() != Repository.NamespaceFor(file)
            select $"{Repository.Relative(file)}: expected namespace {Repository.NamespaceFor(file)}";

        Assert.Empty(mismatches);
    }

    [Fact]
    public void Types_outside_the_entrypoint_declare_a_namespace()
    {
        var missing = Repository.Files("src", "*.cs")
            .Where(file => Repository.Parse(file).GetRoot().ChildNodes().OfType<BaseTypeDeclarationSyntax>().Any())
            .Select(Repository.Relative);

        Assert.Empty(missing);
    }

    [Fact]
    public void Projects_reference_only_what_the_rule_allows()
    {
        foreach (var feature in Repository.Features())
        {
            var references = ProjectReferences($"src/Features/{feature}/{feature}.csproj");
            Assert.All(references, reference => Assert.Equal("Platform", reference));
        }

        Assert.Empty(ProjectReferences("src/Platform/Platform.csproj"));
    }

    [Fact]
    public void Every_feature_is_referenced_by_the_api()
    {
        var references = ProjectReferences("src/Api/Api.csproj");

        Assert.All(Repository.Features(), feature => Assert.Contains(feature, references));
    }

    [Fact]
    public void Every_project_is_in_the_solution()
    {
        var solution = File.ReadAllText(Directory.GetFiles(Repository.Root, "*.slnx").Single());

        var projects = Repository.Files("src", "*.csproj").Concat(Repository.Files("tests", "*.csproj"));

        Assert.All(projects, project => Assert.Contains(Repository.Relative(project), solution, StringComparison.Ordinal));
    }

    [Fact]
    public void Code_has_no_comments()
    {
        var comments =
            from file in Repository.Files("src", "*.cs").Concat(Repository.Files("tests", "*.cs"))
            from trivia in Repository.Parse(file).GetRoot().DescendantTrivia(descendIntoTrivia: true)
            where trivia.Kind() is SyntaxKind.SingleLineCommentTrivia
                or SyntaxKind.MultiLineCommentTrivia
                or SyntaxKind.SingleLineDocumentationCommentTrivia
                or SyntaxKind.MultiLineDocumentationCommentTrivia
                or SyntaxKind.DisabledTextTrivia
            select $"{Repository.Relative(file)}:{trivia.GetLocation().GetLineSpan().StartLinePosition.Line + 1}";

        Assert.Empty(comments);
    }

    [Fact]
    public void Every_feature_is_documented()
    {
        foreach (var feature in Repository.Features())
        {
            var path = Path.Combine(Repository.Root, "docs", "features", feature, "README.md");
            Assert.True(File.Exists(path), $"feature {feature} has no docs/features/{feature}/README.md");

            var doc = File.ReadAllText(path);
            foreach (var title in new[] { "What", "Why", "Use cases", "Acceptance criteria", "Architecture" })
            {
                Assert.True(SectionBody(doc, title).Length > 0, $"{feature}: section '{title}' is missing or empty");
            }

            Assert.Contains("```mermaid", doc, StringComparison.Ordinal);
        }
    }

    private static string SectionBody(string doc, string title)
    {
        var match = Regex.Match(doc, $@"^## {title}[ \t]*\r?$(.*?)(?=^## |\z)", RegexOptions.Multiline | RegexOptions.Singleline);
        return Regex.Replace(match.Groups[1].Value, "<!--.*?-->", "", RegexOptions.Singleline).Trim();
    }

    private static List<string> ProjectReferences(string project) =>
        [.. System.Xml.Linq.XDocument.Load(Path.Combine(Repository.Root, project))
            .Descendants("ProjectReference")
            .Select(reference => Path.GetFileNameWithoutExtension(reference.Attribute("Include")!.Value.Replace('\\', '/')))];
}
