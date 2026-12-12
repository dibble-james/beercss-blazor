using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BeerCss.Blazor.Generators;

/// <summary>
/// Writes the members a helper interface declares but Blazor cannot inherit: the <c>[Parameter]</c>
/// property, the class list and the merge into <c>AdditionalAttributes</c>.
/// </summary>
/// <remarks>
/// A family is an interface marked <c>[Variant]</c>. The work is split in two stages:
/// <see cref="ComponentDiscovery"/> turns classes and interfaces into a model, and
/// <see cref="ComponentWriter"/> turns the model into source text. This class only wires them.
/// </remarks>
[Generator]
public sealed class HelperParameterGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var components = context.SyntaxProvider
            .CreateSyntaxProvider(ComponentDiscovery.IsCandidate, ComponentDiscovery.Read)
            .Where(static model => model is not null)
            .Select(static (model, _) => model!)
            .Collect();

        context.RegisterSourceOutput(components, ComponentWriter.Emit);

        // A marked interface whose property is missing would be dropped without a word by `Read`,
        // which runs on classes and cannot report on an interface. This pass visits each attribute
        // application instead, so a rename is an error and not a missing parameter.
        var missing = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                VariantDiscovery.AttributeName,
                static (node, _) => node is InterfaceDeclarationSyntax,
                static (attribute, _) => VariantDiscovery.ReportMissingProperty(attribute))
            .Where(static diagnostic => diagnostic is not null)
            .Select(static (diagnostic, _) => diagnostic!);

        context.RegisterSourceOutput(missing, static (context, diagnostic) =>
            context.ReportDiagnostic(diagnostic));
    }
}
