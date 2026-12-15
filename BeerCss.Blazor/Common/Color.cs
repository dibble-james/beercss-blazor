namespace BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's colour helpers: the four theme colours as a fill, the same four as their tonal
/// container class, and the same four as their border class. <see cref="Default"/> adds no class.
/// </summary>
/// <remarks>
/// A value is one class: <see cref="Primary"/> is <c>primary</c>, <see cref="PrimaryContainer"/>
/// is <c>primary-container</c> and <see cref="PrimaryBorder"/> is <c>primary-border</c>, so the
/// fill markup of an existing caller never changes.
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
    PrimaryBorder,
    SecondaryBorder,
    TertiaryBorder,
    ErrorBorder,
    InverseSurface,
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
        Color.PrimaryBorder => "primary-border",
        Color.SecondaryBorder => "secondary-border",
        Color.TertiaryBorder => "tertiary-border",
        Color.ErrorBorder => "error-border",
        Color.InverseSurface => "inverse-surface",
        _ => string.Empty,
    };
}
