namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A BeerCSS <c>nav</c>: links or buttons in any of BeerCSS's forms — grouped, tabbed, a toolbar,
/// a layout rail — chosen by its flag parameters, each adding the matching class. It also takes
/// the colour, rounding, size and spacing helpers; <see cref="Vertical"/> stacks the items in a
/// column.
/// </summary>
public partial class Navigation : IHaveColor, IHaveRounding, IHaveSize, IHaveSpacing
{
    /// <summary>
    /// The gap between the items. <see cref="Space.Default"/> keeps the nav's own 1rem gap;
    /// <see cref="Space.Large"/> is the site's <c>large-space</c> 2rem gap.
    /// </summary>
    [Parameter]
    public Space Spacing { get; set; } = Space.Default;
}
