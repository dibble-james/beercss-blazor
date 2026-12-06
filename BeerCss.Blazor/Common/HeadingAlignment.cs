namespace BeerCss.Blazor.Common;

public enum HeadingAlignment
{
    Default,
    Middle,
    Center,
}

public static class HeadingAlignmentExtensions
{
    public static string ToCssClass(this HeadingAlignment alignment) => alignment switch
    {
        HeadingAlignment.Middle => "middle-align",
        HeadingAlignment.Center => "center-align",
        _ => string.Empty,
    };
}
