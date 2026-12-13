using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BeerCss.Blazor.Generators;

/// <summary>
/// Turns a component class into the model the writer needs: its name, type parameters and the
/// families it lists.
/// </summary>
/// <remarks>
/// This stage sees symbols and writes no source. It asks <see cref="VariantDiscovery"/> what each
/// interface declares.
/// </remarks>
internal static class ComponentDiscovery
{
    // The generator never references the library, so it matches the attribute by name.
    private const string RootClassOnlyAttributeName = "BeerCss.Blazor.Common.RootClassOnlyAttribute";

    // A syntax-only filter cannot see an attribute on an interface, so any class with a base list
    // is a candidate and `Read` resolves the interfaces it lists.
    public static bool IsCandidate(SyntaxNode node, CancellationToken token) =>
        node is ClassDeclarationSyntax { BaseList: not null };

    public static ComponentModel? Read(GeneratorSyntaxContext context, CancellationToken token)
    {
        if (context.Node is not ClassDeclarationSyntax declaration)
        {
            return null;
        }

        if (context.SemanticModel.GetDeclaredSymbol(declaration, token) is not INamedTypeSymbol type)
        {
            return null;
        }

        if (type.ContainingType is not null)
        {
            return null;
        }

        var families = ImmutableArray.CreateBuilder<FamilyModel>();

        foreach (var contract in type.AllInterfaces)
        {
            var variant = VariantDiscovery.Variant(contract);

            if (variant is null)
            {
                continue;
            }

            var declared = VariantDiscovery.FindProperty(contract, variant.Property);

            // Without the property there is no type to write and no doc comment to copy, so a marked
            // interface whose property is missing or renamed contributes no family.
            if (declared is null)
            {
                continue;
            }

            var exists = type.GetMembers(variant.Property)
                .OfType<IPropertySymbol>()
                .Any(property => !property.IsStatic);

            families.Add(new FamilyModel(
                variant.Precedence,
                variant.Property,
                declared.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                VariantDiscovery.ExtensionsType(declared.Type),
                exists,
                VariantDiscovery.Documentation(declared)));
        }

        if (families.Count == 0)
        {
            return null;
        }

        var rootClassOnly = type.GetAttributes().Any(attribute =>
            attribute.AttributeClass?.ToDisplayString() == RootClassOnlyAttributeName);

        // `OrderBy` is stable, so families with the same `Precedence` keep the order the component
        // lists their interfaces.
        return new ComponentModel(
            type.ContainingNamespace.IsGlobalNamespace ? null : type.ContainingNamespace.ToDisplayString(),
            type.Name,
            type.TypeParameters.Select(TypeParameterModel.From).ToImmutableArray(),
            families.OrderBy(family => family.Precedence).ToImmutableArray(),
            rootClassOnly);
    }
}

/// <summary>A component the writer has something to emit for.</summary>
internal sealed class ComponentModel
{
    public ComponentModel(
        string? @namespace,
        string className,
        ImmutableArray<TypeParameterModel> typeParameters,
        ImmutableArray<FamilyModel> families,
        bool rootClassOnly = false)
    {
        Namespace = @namespace;
        ClassName = className;
        TypeParameters = typeParameters;
        Families = families;
        RootClassOnly = rootClassOnly;
    }

    public string? Namespace { get; }

    public string ClassName { get; }

    public ImmutableArray<TypeParameterModel> TypeParameters { get; }

    public ImmutableArray<FamilyModel> Families { get; }

    /// <summary>
    /// Whether the merged class goes to a <c>RootClass</c> property instead of
    /// <c>AdditionalAttributes</c>, so an inner element does not receive it.
    /// </summary>
    public bool RootClassOnly { get; }
}

internal sealed class TypeParameterModel
{
    private TypeParameterModel(string name, ImmutableArray<string> constraints)
    {
        Name = name;
        Constraints = constraints;
    }

    public string Name { get; }

    public ImmutableArray<string> Constraints { get; }

    public static TypeParameterModel From(ITypeParameterSymbol parameter)
    {
        var constraints = ImmutableArray.CreateBuilder<string>();

        if (parameter.HasUnmanagedTypeConstraint)
        {
            constraints.Add("unmanaged");
        }
        else if (parameter.HasValueTypeConstraint)
        {
            constraints.Add("struct");
        }

        if (parameter.HasReferenceTypeConstraint)
        {
            constraints.Add("class");
        }

        if (parameter.HasNotNullConstraint)
        {
            constraints.Add("notnull");
        }

        constraints.AddRange(parameter.ConstraintTypes.Select(
            constraint => constraint.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));

        if (parameter.HasConstructorConstraint
            && !parameter.HasValueTypeConstraint
            && !parameter.HasUnmanagedTypeConstraint)
        {
            constraints.Add("new()");
        }

        return new TypeParameterModel(parameter.Name, constraints.ToImmutable());
    }
}
