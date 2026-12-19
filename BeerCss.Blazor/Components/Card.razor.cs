namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// BeerCSS's card: an <c>article</c> holding an optional header, title and content in a row, with
/// an optional action <c>nav</c> at its foot. It takes the colour, rounding and palette helpers;
/// <see cref="Fill"/>, <see cref="Border"/>, <see cref="NoPadding"/> and
/// <see cref="HeaderResponsive"/> shape it.
/// </summary>
public partial class Card : IHaveColor, IHaveRounding, IHavePaletteColor
{
}
