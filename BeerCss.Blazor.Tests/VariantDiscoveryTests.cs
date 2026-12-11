namespace BeerCss.Blazor.Tests;

using BeerCss.Blazor.Generators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

/// <summary>
/// The discovery helpers that turn one symbol into a string, without a component around them.
/// </summary>
public sealed class VariantDiscoveryTests
{
    private const string Types = """
        namespace Example
        {
            public enum TextColor
            {
                Default,
            }

            public interface IHaveTextColor
            {
                /// <summary>
                /// The helper. <see cref="TextColor.Default"/> leaves it as is.
                /// </summary>
                TextColor TextColor { get; set; }
            }

            public interface IHaveUndocumented
            {
                TextColor TextColor { get; set; }
            }
        }
        """;

    [Fact]
    public void ExtensionsTypeSitsInThePropertyTypesNamespace()
    {
        var type = Compile(Types).GetTypeByMetadataName("Example.TextColor");

        Assert.NotNull(type);
        Assert.Equal("global::Example.TextColorExtensions", VariantDiscovery.ExtensionsType(type!));
    }

    [Fact]
    public void ExtensionsTypeOfAGlobalNamespaceTypeHasNoNamespace()
    {
        var type = Compile("public enum Loose { Default }").GetTypeByMetadataName("Loose");

        Assert.NotNull(type);
        Assert.Equal("global::LooseExtensions", VariantDiscovery.ExtensionsType(type!));
    }

    [Fact]
    public void DocumentationCopiesTheCommentAndResolvesReferences()
    {
        var property = Property("Example.IHaveTextColor");

        var documentation = VariantDiscovery.Documentation(property);

        Assert.Contains("/// <summary>", documentation);
        Assert.Contains("/// The helper.", documentation);
        Assert.Contains("cref=\"F:Example.TextColor.Default\"", documentation);
        Assert.Contains("/// </summary>", documentation);
        Assert.All(
            documentation.Split("\r\n", StringSplitOptions.RemoveEmptyEntries),
            line => Assert.StartsWith("/// ", line));
    }

    [Fact]
    public void DocumentationIsEmptyWhenThePropertyHasNoComment()
    {
        var property = Property("Example.IHaveUndocumented");

        Assert.Equal(string.Empty, VariantDiscovery.Documentation(property));
    }

    private static IPropertySymbol Property(string interfaceName)
    {
        var contract = Compile(Types).GetTypeByMetadataName(interfaceName);

        Assert.NotNull(contract);

        var property = Assert.Single(contract!.GetMembers("TextColor").OfType<IPropertySymbol>());

        return property;
    }

    private static CSharpCompilation Compile(string source) =>
        CSharpCompilation.Create(
            "VariantDiscoveryTests",
            new[] { CSharpSyntaxTree.ParseText(source) },
            new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) },
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
}
