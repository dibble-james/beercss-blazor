using System;
using System.Linq;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;

namespace BeerCss.Blazor.Generators;

/// <summary>
/// Reads the <c>[Variant]</c> marker from an interface and describes the family it declares, or
/// reports BSC001 when the property it names is missing.
/// </summary>
/// <remarks>
/// This stage sees symbols and writes no source. It knows nothing about components, class lists or
/// the members the writer emits.
/// </remarks>
internal static class VariantDiscovery
{
    // The generator never references the library, so it matches the attribute by name.
    public const string AttributeName = "BeerCss.Blazor.Common.VariantAttribute";

    public static readonly DiagnosticDescriptor MissingVariantProperty = new(
        id: "BSC001",
        title: "[Variant] names a property the interface does not have",
        messageFormat: "'{1}' is not a property of '{0}', so the [Variant] attribute finds no family. Name the property with nameof.",
        category: "BeerCss.Blazor",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A renamed property must be renamed in the [Variant] attribute too, or the generator writes no parameter for the family.");

    /// <summary>
    /// Reports the marker when the property it names is not on the interface. The lookup is the same
    /// one <see cref="ComponentDiscovery.Read"/> uses, so the error and the dropped family agree.
    /// </summary>
    public static Diagnostic? ReportMissingProperty(GeneratorAttributeSyntaxContext context)
    {
        if (context.TargetSymbol is not INamedTypeSymbol contract)
        {
            return null;
        }

        var attribute = AttributeOf(contract);

        if (attribute is null)
        {
            return null;
        }

        var property = attribute.ConstructorArguments.Length == 1
            ? attribute.ConstructorArguments[0].Value as string
            : null;

        if (!string.IsNullOrWhiteSpace(property) && FindProperty(contract, property!) is not null)
        {
            return null;
        }

        var location = attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation()
            ?? context.TargetNode.GetLocation();

        return Diagnostic.Create(MissingVariantProperty, location, contract.Name, property ?? string.Empty);
    }

    /// <summary>
    /// Reads the marker from a contract, or returns <see langword="null"/> when the interface does
    /// not carry it.
    /// </summary>
    public static VariantModel? Variant(INamedTypeSymbol contract)
    {
        var attribute = AttributeOf(contract);

        if (attribute is null || attribute.ConstructorArguments.Length != 1)
        {
            return null;
        }

        if (attribute.ConstructorArguments[0].Value is not string property)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(property))
        {
            return null;
        }

        var precedence = attribute.NamedArguments
            .Where(argument => argument.Key == "Precedence")
            .Select(argument => argument.Value.Value)
            .OfType<int>()
            .DefaultIfEmpty(0)
            .First();

        return new VariantModel(property, precedence);
    }

    /// <summary>
    /// Finds the property a marker names, on the interface or on one it inherits. A marked family may
    /// take its property from a base interface, so declared members alone are not enough.
    /// </summary>
    public static IPropertySymbol? FindProperty(INamedTypeSymbol contract, string name) =>
        contract.GetMembers(name)
            .Concat(contract.AllInterfaces.SelectMany(parent => parent.GetMembers(name)))
            .OfType<IPropertySymbol>()
            .FirstOrDefault(property => !property.IsStatic);

    // Every family's enum sits beside its extensions class: `TextColor` and `TextColorExtensions` in
    // the same namespace. The name is built from the property's type instead of written down twice.
    public static string ExtensionsType(ITypeSymbol type) =>
        type.ContainingNamespace is null || type.ContainingNamespace.IsGlobalNamespace
            ? "global::" + type.Name + "Extensions"
            : "global::" + type.ContainingNamespace.ToDisplayString() + "." + type.Name + "Extensions";

    public static string Documentation(IPropertySymbol property)
    {
        var xml = property.GetDocumentationCommentXml();

        if (string.IsNullOrWhiteSpace(xml))
        {
            return string.Empty;
        }

        var root = XDocument.Parse(xml).Root;

        if (root is null)
        {
            return string.Empty;
        }

        // `GetDocumentationCommentXml` resolves every `cref` to a doc-comment ID, so the copy
        // still binds in the component's namespace, where the interface's usings are absent.
        var lines = root.Nodes()
            .SelectMany(node => node.ToString().Replace("\r\n", "\n").Split('\n'))
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .Select(line => "/// " + line);

        return string.Join("\r\n", lines) + "\r\n";
    }

    private static AttributeData? AttributeOf(INamedTypeSymbol contract) =>
        contract.GetAttributes().FirstOrDefault(candidate =>
            candidate.AttributeClass?.ToDisplayString() == AttributeName);
}

/// <summary>The marker's data, read from an interface's <c>[Variant]</c> attribute.</summary>
internal sealed class VariantModel
{
    public VariantModel(string property, int precedence)
    {
        Property = property;
        Precedence = precedence;
    }

    public string Property { get; }

    public int Precedence { get; }
}

/// <summary>One family found on a component, ready for the writer.</summary>
internal sealed class FamilyModel
{
    public FamilyModel(
        int precedence,
        string property,
        string valueType,
        string extensionsType,
        bool declared,
        string documentation)
    {
        Precedence = precedence;
        Property = property;
        ValueType = valueType;
        ExtensionsType = extensionsType;
        Declared = declared;
        Documentation = documentation;
        Argument = char.ToLowerInvariant(property[0]) + property.Substring(1);
    }

    public int Precedence { get; }

    public string Property { get; }

    public string ValueType { get; }

    public string ExtensionsType { get; }

    public bool Declared { get; }

    public string Documentation { get; }

    /// <summary>The local variable the class list is built in: <c>TextColor</c> to <c>textColor</c>.</summary>
    public string Argument { get; }
}
