namespace BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's colour helpers: the four theme colours as a fill, and the same four as their tonal
/// container class. <see cref="Default"/> adds no class.
/// </summary>
/// <remarks>
/// A value is one class: <see cref="Primary"/> is <c>primary</c> and <see cref="PrimaryContainer"/>
/// is <c>primary-container</c>, so the fill markup of an existing caller never changes.
/// </remarks>
public enum Color
{
    Default,
    Primary,
    Secondary,
    Tertiary,
    Error,
    PrimaryContainer,
    SecondaryContainer,
    TertiaryContainer,
    ErrorContainer,
}

public static class ColorExtensions
{
    public static string ToCssClass(this Color color) => color switch
    {
        Color.Primary => "primary",
        Color.Secondary => "secondary",
        Color.Tertiary => "tertiary",
        Color.Error => "error",
        Color.PrimaryContainer => "primary-container",
        Color.SecondaryContainer => "secondary-container",
        Color.TertiaryContainer => "tertiary-container",
        Color.ErrorContainer => "error-container",
        _ => string.Empty,
    };
}
