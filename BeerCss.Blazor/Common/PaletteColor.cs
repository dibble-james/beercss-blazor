namespace BeerCss.Blazor.Common;

using System.Text;

/// <summary>
/// BeerCSS's palette: the nineteen hues its stylesheet paints, each in ten shades, from
/// <see cref="Yellow1"/> to <see cref="Yellow10"/>, and the plain hue classes the stylesheet
/// names beside the sixth shade, with <see cref="Black"/> and <see cref="White"/>.
/// <see cref="Default"/> adds no class.
/// </summary>
/// <remarks>
/// One value is one class, the way <see cref="Color"/> works: <see cref="Yellow4"/> is
/// <c>yellow4</c>, <see cref="BlueGrey10"/> is <c>blue-grey10</c> and <see cref="Red"/> is <c>red</c>.
/// The names are the stylesheet's own, and every one of the 211 has a rule, so a palette colour
/// never names a class BeerCSS does not define. The hues are the five theme colours' tonal palette
/// beside the theme, so a page can paint a band the theme does not name.
/// </remarks>
public enum PaletteColor
{
    /// <summary>No palette class, so the element keeps the colours it inherits.</summary>
    Default,

    // Amber
    Amber1,
    Amber2,
    Amber3,
    Amber4,
    Amber5,
    Amber6,
    Amber7,
    Amber8,
    Amber9,
    Amber10,

    // Blue
    Blue1,
    Blue2,
    Blue3,
    Blue4,
    Blue5,
    Blue6,
    Blue7,
    Blue8,
    Blue9,
    Blue10,

    // BlueGrey
    BlueGrey1,
    BlueGrey2,
    BlueGrey3,
    BlueGrey4,
    BlueGrey5,
    BlueGrey6,
    BlueGrey7,
    BlueGrey8,
    BlueGrey9,
    BlueGrey10,

    // Brown
    Brown1,
    Brown2,
    Brown3,
    Brown4,
    Brown5,
    Brown6,
    Brown7,
    Brown8,
    Brown9,
    Brown10,

    // Cyan
    Cyan1,
    Cyan2,
    Cyan3,
    Cyan4,
    Cyan5,
    Cyan6,
    Cyan7,
    Cyan8,
    Cyan9,
    Cyan10,

    // DeepOrange
    DeepOrange1,
    DeepOrange2,
    DeepOrange3,
    DeepOrange4,
    DeepOrange5,
    DeepOrange6,
    DeepOrange7,
    DeepOrange8,
    DeepOrange9,
    DeepOrange10,

    // DeepPurple
    DeepPurple1,
    DeepPurple2,
    DeepPurple3,
    DeepPurple4,
    DeepPurple5,
    DeepPurple6,
    DeepPurple7,
    DeepPurple8,
    DeepPurple9,
    DeepPurple10,

    // Green
    Green1,
    Green2,
    Green3,
    Green4,
    Green5,
    Green6,
    Green7,
    Green8,
    Green9,
    Green10,

    // Grey
    Grey1,
    Grey2,
    Grey3,
    Grey4,
    Grey5,
    Grey6,
    Grey7,
    Grey8,
    Grey9,
    Grey10,

    // Indigo
    Indigo1,
    Indigo2,
    Indigo3,
    Indigo4,
    Indigo5,
    Indigo6,
    Indigo7,
    Indigo8,
    Indigo9,
    Indigo10,

    // LightBlue
    LightBlue1,
    LightBlue2,
    LightBlue3,
    LightBlue4,
    LightBlue5,
    LightBlue6,
    LightBlue7,
    LightBlue8,
    LightBlue9,
    LightBlue10,

    // LightGreen
    LightGreen1,
    LightGreen2,
    LightGreen3,
    LightGreen4,
    LightGreen5,
    LightGreen6,
    LightGreen7,
    LightGreen8,
    LightGreen9,
    LightGreen10,

    // Lime
    Lime1,
    Lime2,
    Lime3,
    Lime4,
    Lime5,
    Lime6,
    Lime7,
    Lime8,
    Lime9,
    Lime10,

    // Orange
    Orange1,
    Orange2,
    Orange3,
    Orange4,
    Orange5,
    Orange6,
    Orange7,
    Orange8,
    Orange9,
    Orange10,

    // Pink
    Pink1,
    Pink2,
    Pink3,
    Pink4,
    Pink5,
    Pink6,
    Pink7,
    Pink8,
    Pink9,
    Pink10,

    // Purple
    Purple1,
    Purple2,
    Purple3,
    Purple4,
    Purple5,
    Purple6,
    Purple7,
    Purple8,
    Purple9,
    Purple10,

    // Red
    Red1,
    Red2,
    Red3,
    Red4,
    Red5,
    Red6,
    Red7,
    Red8,
    Red9,
    Red10,

    // Teal
    Teal1,
    Teal2,
    Teal3,
    Teal4,
    Teal5,
    Teal6,
    Teal7,
    Teal8,
    Teal9,
    Teal10,

    // Yellow
    Yellow1,
    Yellow2,
    Yellow3,
    Yellow4,
    Yellow5,
    Yellow6,
    Yellow7,
    Yellow8,
    Yellow9,
    Yellow10,

    // Plain hues: the stylesheet names the sixth shade after the hue as well.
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

    // The two neutral extremes beside the hues.
    Black,
    White,
}

public static class PaletteColorExtensions
{
    /// <summary>
    /// The palette class for a value, or the empty string for <see cref="PaletteColor.Default"/>
    /// and for a value outside the enum.
    /// </summary>
    public static string ToCssClass(this PaletteColor paletteColor) =>
        paletteColor == PaletteColor.Default || !Enum.IsDefined(paletteColor)
            ? string.Empty
            : KebabCase(paletteColor.ToString());

    // The enum names are the class names in PascalCase, so the class is the name with a hyphen
    // before each capital after the first: `BlueGrey10` is `blue-grey10`. TextColor reuses this for
    // the palette hues' text class, which is the same name with a suffix.
    internal static string KebabCase(string name)
    {
        var css = new StringBuilder(name.Length + 4);

        for (var index = 0; index < name.Length; index++)
        {
            if (index > 0 && char.IsUpper(name[index]))
            {
                css.Append('-');
            }

            css.Append(char.ToLowerInvariant(name[index]));
        }

        return css.ToString();
    }
}
