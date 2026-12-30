namespace BeerCss.Blazor.Components.Buttons;

using BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's button: a <c>button</c> element by default, or an <c>a</c> carrying the button classes
/// when <see cref="Href"/> is set, so a link styled as a button navigates like a link. It takes
/// the text-colour, colour, rounding, elevation, size and palette helpers. <see cref="Wave"/> and
/// <see cref="Ripple"/> add BeerCSS's animations, each with its own speed parameter.
/// </summary>
/// <remarks>
/// With <see cref="Ripple"/>, <c>beer.js</c> adds a <c>.ripple-js</c> child element on a pointer press
/// or Space key and removes it when its animation ends. <see cref="Wave"/> is CSS-only. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </remarks>
public partial class Button : IHaveTextColor, IHaveColor, IHaveRounding, IHaveElevation, IHaveSize, IHavePaletteColor
{
}
