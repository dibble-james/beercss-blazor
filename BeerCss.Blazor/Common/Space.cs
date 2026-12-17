namespace BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's spacing helpers. <see cref="Default"/> adds no class and keeps the element's own gap
/// or padding; the others are the <c>*-space</c> classes.
/// </summary>
public enum Space
{
    Small,
    None,
    Medium,
    Large,
    Default,
}

public static class SpaceExtensions
{
    public static string ToCssClass(this Space space) => space switch
    {
        Space.Small => "space",
        Space.None => "no-space",
        Space.Medium => "medium-space",
        Space.Large => "large-space",
        _ => string.Empty,
    };
}
