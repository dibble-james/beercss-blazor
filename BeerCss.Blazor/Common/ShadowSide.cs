namespace BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's gradient shadow helpers: a transparent surface that fades from black at one edge, so
/// white text laid over an image stays readable. The class is the side's name with the
/// <c>-shadow</c> suffix: <c>bottom-shadow</c>, <c>top-shadow</c>, <c>left-shadow</c> or
/// <c>right-shadow</c>. <see cref="Default"/> adds no class.
/// </summary>
public enum ShadowSide
{
    Default,
    Top,
    Bottom,
    Left,
    Right,
}

public static class ShadowSideExtensions
{
    public static string ToCssClass(this ShadowSide shadow) => shadow switch
    {
        ShadowSide.Top => "top-shadow",
        ShadowSide.Bottom => "bottom-shadow",
        ShadowSide.Left => "left-shadow",
        ShadowSide.Right => "right-shadow",
        _ => string.Empty,
    };
}
