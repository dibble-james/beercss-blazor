namespace BeerCss.Blazor.Common;

/// <summary>
/// The line heights BeerCSS's typography helpers define. <see cref="Default"/> adds no class and
/// keeps the inherited line height, which is the site's <c>small-line</c> setting.
/// </summary>
public enum LineHeight
{
    Default,
    NoLine,
    Tiny,
    Small,
    Medium,
    Large,
    Extra,
}

public static class LineHeightExtensions
{
    public static string ToCssClass(this LineHeight lineHeight) => lineHeight switch
    {
        LineHeight.NoLine => "no-line",
        LineHeight.Tiny => "tiny-line",
        LineHeight.Small => "small-line",
        LineHeight.Medium => "medium-line",
        LineHeight.Large => "large-line",
        LineHeight.Extra => "extra-line",
        _ => string.Empty,
    };
}
