namespace BeerCss.Blazor.Tests;

using System.Collections.Immutable;
using System.Globalization;
using BeerCss.Blazor.Generators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

/// <summary>
/// Runs the generator over a small compilation, so BSC001 is checked without a broken interface
/// living in this project.
/// </summary>
/// <remarks>
/// The attribute is declared in the test source rather than referenced from the library: the
/// generator matches it by name, and a local declaration keeps the compilation to one reference.
/// </remarks>
public sealed class GeneratorDiagnosticTests
{
    private const string AttributeSource = """
        namespace BeerCss.Blazor.Common
        {
            [System.AttributeUsage(System.AttributeTargets.Interface)]
            public sealed class VariantAttribute : System.Attribute
            {
                public VariantAttribute(string property)
                {
                    Property = property;
                }

                public string Property { get; }

                public int Precedence { get; set; }
            }
        }
        """;

    [Fact]
    public void AMarkerThatNamesAMissingPropertyReportsBSC001()
    {
        var diagnostics = Run("""
            namespace Example
            {
                using BeerCss.Blazor.Common;

                [Variant(nameof(Color), Precedence = 10)]
                public interface IHaveTextColor
                {
                    TextColor TextColor { get; set; }
                }

                public enum Color
                {
                    Default,
                }

                public enum TextColor
                {
                    Default,
                }
            }
            """);

        var diagnostic = Assert.Single(diagnostics, candidate => candidate.Id == "BSC001");

        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(
            "'Color' is not a property of 'IHaveTextColor', so the [Variant] attribute finds no family. Name the property with nameof.",
            diagnostic.GetMessage(CultureInfo.InvariantCulture));
    }

    [Fact]
    public void AMarkerThatNamesAnExistingPropertyReportsNothing()
    {
        var diagnostics = Run("""
            namespace Example
            {
                using BeerCss.Blazor.Common;

                [Variant(nameof(TextColor), Precedence = 10)]
                public interface IHaveTextColor
                {
                    TextColor TextColor { get; set; }
                }

                public enum TextColor
                {
                    Default,
                }
            }
            """);

        Assert.DoesNotContain(diagnostics, candidate => candidate.Id == "BSC001");
    }

    private static ImmutableArray<Diagnostic> Run(string source)
    {
        var compilation = CSharpCompilation.Create(
            "VariantDiagnostic",
            new[] { CSharpSyntaxTree.ParseText(AttributeSource + source) },
            new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) },
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        Assert.DoesNotContain(
            compilation.GetDiagnostics(),
            diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);

        GeneratorDriver driver = CSharpGeneratorDriver.Create(new HelperParameterGenerator().AsSourceGenerator());

        driver.RunGeneratorsAndUpdateCompilation(compilation, out _, out var diagnostics);

        return diagnostics;
    }
}
