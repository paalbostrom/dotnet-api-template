using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace ApiTemplate.Architecture.Tests;

public static class Repository
{
    public static string Root { get; } = FindRoot();

    public static IEnumerable<string> Files(string directory, string pattern) =>
        Directory.EnumerateFiles(Path.Combine(Root, directory), pattern, SearchOption.AllDirectories)
            .Where(file => !Relative(file).Split('/').Any(part => part is "bin" or "obj" or "Migrations"))
            .Where(file => !file.EndsWith(".g.cs", StringComparison.Ordinal));

    public static string Relative(string path) => Path.GetRelativePath(Root, path).Replace('\\', '/');

    public static IReadOnlyList<string> Features() =>
        [.. Directory.EnumerateDirectories(Path.Combine(Root, "src", "Features"))
            .Select(directory => Path.GetFileName(directory))];

    public static string NamespaceFor(string file)
    {
        var parts = Relative(file).Split('/')[1..^1];
        return string.Join('.', parts.Prepend("ApiTemplate"));
    }

    public static SyntaxTree Parse(string file) =>
        CSharpSyntaxTree.ParseText(SourceText.From(File.ReadAllText(file)), path: file);

    public static CSharpCompilation Compile()
    {
        var usings = CSharpSyntaxTree.ParseText(
            string.Concat(
                new[]
                {
                    "System", "System.Collections.Generic", "System.IO", "System.Linq", "System.Net.Http",
                    "System.Net.Http.Json", "System.Threading", "System.Threading.Tasks",
                    "Microsoft.AspNetCore.Builder", "Microsoft.AspNetCore.Hosting", "Microsoft.AspNetCore.Http",
                    "Microsoft.AspNetCore.Routing", "Microsoft.Extensions.Configuration",
                    "Microsoft.Extensions.DependencyInjection", "Microsoft.Extensions.Hosting",
                    "Microsoft.Extensions.Logging",
                }.Select(name => $"global using global::{name};\n")));
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Where(path => !IsOwnAssembly(Path.GetFileNameWithoutExtension(path)))
            .Select(path => MetadataReference.CreateFromFile(path));

        return CSharpCompilation.Create(
            "Sources",
            Files("src", "*.cs").Select(Parse).Append(usings),
            references,
            new CSharpCompilationOptions(OutputKind.ConsoleApplication, nullableContextOptions: NullableContextOptions.Enable));
    }

    private static bool IsOwnAssembly(string name) =>
        name == "Api" || name == "Platform" || Features().Contains(name);

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Directory.Packages.props")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Repository root not found");
    }
}
