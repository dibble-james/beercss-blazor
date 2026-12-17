namespace BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's colour helpers: the four theme colours as a fill, the same four as their tonal
/// container class, and the same four as their border class, beside the neutral surfaces and the
/// inverse colours. <see cref="Default"/> adds no class.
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
    SurfaceDim,
    SurfaceBright,
    SurfaceVariant,
    Surface,
    Background,
    SurfaceContainerLowest,
    SurfaceContainerLow,
    SurfaceContainer,
    SurfaceContainerHigh,
    SurfaceContainerHighest,
    InversePrimary,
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
        Color.SurfaceDim => "surface-dim",
        Color.SurfaceBright => "surface-bright",
        Color.SurfaceVariant => "surface-variant",
        Color.Surface => "surface",
        Color.Background => "background",
        Color.SurfaceContainerLowest => "surface-container-lowest",
        Color.SurfaceContainerLow => "surface-container-low",
        Color.SurfaceContainer => "surface-container",
        Color.SurfaceContainerHigh => "surface-container-high",
        Color.SurfaceContainerHighest => "surface-container-highest",
        Color.InversePrimary => "inverse-primary",
        _ => string.Empty,
    };
}
