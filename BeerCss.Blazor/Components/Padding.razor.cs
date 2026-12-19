namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// A padded panel: a <c>div</c> carrying BeerCSS's <c>padding</c> — or <c>small-padding</c> /
/// <c>large-padding</c> — together with the colour, text-colour, rounding and palette helpers, so a
/// padded, coloured, rounded panel is one component instead of a hand-written <c>div</c>.
/// </summary>
public partial class Padding : IHaveColor, IHaveTextColor, IHaveRounding, IHavePaletteColor
{
}
