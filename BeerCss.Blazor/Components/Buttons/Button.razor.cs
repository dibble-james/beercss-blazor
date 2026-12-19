namespace BeerCss.Blazor.Components.Buttons;

using BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's button: a <c>button</c> element by default, or an <c>a</c> carrying the button classes
/// when <see cref="Href"/> is set, so a link styled as a button navigates like a link. It takes
/// the text-colour, colour, rounding, elevation, size and palette helpers. <see cref="Wave"/> and
/// <see cref="Ripple"/> add BeerCSS's animations, each with its own speed parameter.
/// </summary>
public partial class Button : IHaveTextColor, IHaveColor, IHaveRounding, IHaveElevation, IHaveSize, IHavePaletteColor
{
}
