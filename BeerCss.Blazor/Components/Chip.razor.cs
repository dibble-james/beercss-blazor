namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's chip: a <c>button</c> by default, or an <c>a</c> when <see cref="Href"/> is set, with
/// an optional <see cref="Prefix"/> or <see cref="Suffix"/> icon. It takes the colour, elevation,
/// rounding, size and palette helpers, and <see cref="Wave"/> and <see cref="Ripple"/> add
/// BeerCSS's animations with their speed parameters.
/// </summary>
public partial class Chip : IHaveColor, IHaveElevation, IHaveRounding, IHaveSize, IHavePaletteColor
{
}
