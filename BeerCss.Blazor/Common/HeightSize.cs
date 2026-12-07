namespace BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's three height helpers. There is no <c>medium-height</c>-less default and no fourth size:
/// the stylesheet defines <c>small-height</c> (12rem), <c>medium-height</c> (24rem) and
/// <c>large-height</c> (36rem) only.
/// </summary>
public enum HeightSize
{
    /// <summary>No height class, so the element keeps the height its content gives it.</summary>
    Default,

    /// <summary>12rem.</summary>
    Small,

    /// <summary>24rem.</summary>
    Medium,

    /// <summary>36rem.</summary>
    Large,
}

public static class HeightSizeExtensions
{
    public static string ToCssClass(this HeightSize heightSize) => heightSize switch
    {
        HeightSize.Small => "small-height",
        HeightSize.Medium => "medium-height",
        HeightSize.Large => "large-height",
        _ => string.Empty,
    };
}
