namespace BeerCss.Blazor.Common;

/// <summary>
/// Marks a helper interface as a variant family, so the source generator writes its parameter.
/// </summary>
/// <remarks>
/// The generator reads the named property for the parameter's type and doc comment, and copies the
/// name for the parameter. Families join their classes in ascending <see cref="Precedence"/> order,
/// so a family that should come first has the lowest number.
/// </remarks>
[AttributeUsage(AttributeTargets.Interface)]
public sealed class VariantAttribute : Attribute
{
    public VariantAttribute(string property)
    {
        Property = property;
    }

    /// <summary>
    /// The interface's property, written as <c>nameof(TextColor)</c> so the compiler checks the name.
    /// </summary>
    public string Property { get; }

    /// <summary>
    /// The position in the class list. The lowest number joins first. Families with the same number
    /// keep the order the component lists their interfaces.
    /// </summary>
    public int Precedence { get; set; }
}
