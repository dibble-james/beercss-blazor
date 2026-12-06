namespace BeerCss.Blazor.Common;

/// <summary>
/// The text colours BeerCSS's stylesheet defines. <see cref="Default"/> leaves the text the colour it
/// inherits, which is what an element without one of these classes already has.
/// </summary>
public enum TextColor
{
    Default,
    Black,
    White,
    Primary,
    Secondary,
    Tertiary,
    Error,
}

public static class TextColorExtensions
{
    public static string ToCssClass(this TextColor textColor) => textColor switch
    {
        TextColor.Black => "black-text",
        TextColor.White => "white-text",
        TextColor.Primary => "primary-text",
        TextColor.Secondary => "secondary-text",
        TextColor.Tertiary => "tertiary-text",
        TextColor.Error => "error-text",
        _ => string.Empty,
    };
}
