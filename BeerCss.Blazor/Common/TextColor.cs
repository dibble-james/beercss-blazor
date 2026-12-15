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
    InversePrimary,

    // The nineteen palette hues as text colours: `orange-text` paints text with the orange the
    // stylesheet uses for `.orange`, and so on. The shades (`orange3-text`) are left out; the plain
    // hue is the one BeerCSS's own galleries use.
    Amber,
    Blue,
    BlueGrey,
    Brown,
    Cyan,
    DeepOrange,
    DeepPurple,
    Green,
    Grey,
    Indigo,
    LightBlue,
    LightGreen,
    Lime,
    Orange,
    Pink,
    Purple,
    Red,
    Teal,
    Yellow,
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
        TextColor.InversePrimary => "inverse-primary-text",
        TextColor.Default => string.Empty,
        // A palette hue is its own class name with the text suffix, the way PaletteColor names the
        // background class.
        _ when Enum.IsDefined(textColor) => $"{PaletteColorExtensions.KebabCase(textColor.ToString())}-text",
        _ => string.Empty,
    };
}
