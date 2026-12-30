namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's chip: a <c>button</c> by default, or an <c>a</c> when <see cref="Href"/> is set, with
/// an optional <see cref="Prefix"/> or <see cref="Suffix"/> icon. It takes the colour, elevation,
/// rounding, size and palette helpers, and <see cref="Wave"/> and <see cref="Ripple"/> add
/// BeerCSS's animations with their speed parameters.
/// </summary>
/// <remarks>
/// With <see cref="Ripple"/>, <c>beer.js</c> adds a <c>.ripple-js</c> child element on a pointer press
/// or Space key and removes it when its animation ends. <see cref="Wave"/> is CSS-only. See
/// <see href="https://dibble-james.github.io/beercss-blazor/?path=/custom/beercss-script-and-blazor">BeerCSS script and Blazor</see>
/// for who owns each element.
/// </remarks>
public partial class Chip : IHaveColor, IHaveElevation, IHaveRounding, IHaveSize, IHavePaletteColor
{
}
