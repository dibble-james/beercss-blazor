namespace BeerCss.Blazor.Common;

/// <summary>
/// The text sizes BeerCSS's typography helpers define. <see cref="Default"/> adds no class and
/// keeps the element's inherited size.
/// </summary>
public enum TextSize
{
    Default,
    Small,
    Medium,
    Large,
}

public static class TextSizeExtensions
{
    public static string ToCssClass(this TextSize textSize) => textSize switch
    {
        TextSize.Small => "small-text",
        TextSize.Medium => "medium-text",
        TextSize.Large => "large-text",
        _ => string.Empty,
    };
}
